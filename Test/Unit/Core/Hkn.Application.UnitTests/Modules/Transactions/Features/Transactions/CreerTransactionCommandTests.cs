using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using FluentAssertions;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class CreerTransactionCommandTests
{
    private Mock<ITransactionsService> _transactionsServiceMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionsServiceMock = new Mock<ITransactionsService>();
        _dbContextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();

        _dbContextMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // LoggerFactory comme dans les tests Tâches/Relances
        var loggerFactory = LoggerFactory.Create(builder => { });

        var services = new ServiceCollection();

        services.AddSingleton(loggerFactory);
        services.AddSingleton(_transactionsServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);
        services.AddSingleton(_mapperMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(CreerTransactionCommand).Assembly));

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    private CreerTransactionCommand CreateValidCommand()
    {
        return new CreerTransactionCommand
        {
            Statut = TransactionStatut.Attente,
            Type = TransactionType.Credit,
            Mode = TransactionMode.CB,
            Montant = 123.45f,
            Devise = TransactionDevise.Euro,
            Libelle = "Création de transaction test",
            HokenRibId = Guid.NewGuid(),
            TransactionDate = DateTimeOffset.Now
        };
    }

    [Test]
    public async Task Handle_Should_Map_Create_Then_Update_Transaction_And_Save()
    {
        // Arrange
        var cancellationToken = new CancellationTokenSource().Token;
        var command = CreateValidCommand();

        var mappedTransaction = new Transaction
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(), // valeur quelconque, c’est le Create qui fera foi
            Statut = command.Statut,
            Type = command.Type,
            Mode = command.Mode,
            Montant = command.Montant,
            Devise = command.Devise,
            Libelle = command.Libelle,
            HokenRibId = command.HokenRibId,
            TransactionDate = command.TransactionDate ?? DateTimeOffset.Now,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false
        };

        var moduleId = Guid.NewGuid();

        var createdTransaction = new Transaction
        {
            Id = Guid.NewGuid(),          // sera écrasé par le handler
            ModuleId = moduleId,          // valeur utilisée pour forcer Id = ModuleId
            Statut = command.Statut,
            Type = command.Type,
            Mode = command.Mode,
            Montant = command.Montant,
            Devise = command.Devise,
            Libelle = command.Libelle,
            HokenRibId = command.HokenRibId,
            TransactionDate = command.TransactionDate ?? DateTimeOffset.Now,
            DossierId = Guid.NewGuid(),
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false
        };

        _mapperMock
            .Setup(m => m.Map<Transaction>(command))
            .Returns(mappedTransaction);

        _transactionsServiceMock
            .Setup(s => s.CreateTransactionAsync(mappedTransaction, cancellationToken))
            .ReturnsAsync(createdTransaction);

        Transaction? updatedArgument = null;

        _transactionsServiceMock
            .Setup(s => s.UpdateTransactionAsync(
                It.IsAny<Transaction>(),
                cancellationToken))
            .Callback<Transaction, CancellationToken>((t, _) =>
            {
                updatedArgument = t;
            })
            .ReturnsAsync((Transaction t, CancellationToken _) => t);

        // Act
        Transaction result = await _mediator.Send(command, cancellationToken);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeSameAs(updatedArgument);
        result.Should().BeSameAs(createdTransaction);

        // Le handler doit avoir forcé Id = ModuleId avant l'update
        createdTransaction.Id.Should().Be(moduleId);
        updatedArgument!.Id.Should().Be(moduleId);
        updatedArgument.ModuleId.Should().Be(moduleId);

        _mapperMock.Verify(
            m => m.Map<Transaction>(command),
            Times.Once);

        _transactionsServiceMock.Verify(
            s => s.CreateTransactionAsync(mappedTransaction, cancellationToken),
            Times.Once);

        _transactionsServiceMock.Verify(
            s => s.UpdateTransactionAsync(
                It.Is<Transaction>(t => t == createdTransaction && t.Id == t.ModuleId),
                cancellationToken),
            Times.Once);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(cancellationToken),
            Times.Once);
    }

    [Test]
    public async Task Handle_When_CreateTransaction_Fails_Should_Throw_And_Not_Save_Or_Update()
    {
        // Arrange
        var cancellationToken = new CancellationTokenSource().Token;
        var command = CreateValidCommand();

        var mappedTransaction = new Transaction
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Statut = command.Statut,
            Type = command.Type,
            Mode = command.Mode,
            Montant = command.Montant,
            Devise = command.Devise,
            Libelle = command.Libelle,
            HokenRibId = command.HokenRibId,
            TransactionDate = command.TransactionDate ?? DateTimeOffset.Now,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false
        };

        _mapperMock
            .Setup(m => m.Map<Transaction>(command))
            .Returns(mappedTransaction);

        var inner = new InvalidOperationException("boom");

        _transactionsServiceMock
            .Setup(s => s.CreateTransactionAsync(mappedTransaction, cancellationToken))
            .ThrowsAsync(inner);

        Func<Task> act = async () => await _mediator.Send(command, cancellationToken);

        // Act + Assert
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("boom"); // le handler wrappe Exception(ex.Message)

        _transactionsServiceMock.Verify(
            s => s.UpdateTransactionAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
