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
public class CreerTransactionPrelevementCBCommandTests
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

        var loggerFactory = LoggerFactory.Create(builder => { });

        var services = new ServiceCollection();

        services.AddSingleton(loggerFactory);
        services.AddSingleton(_transactionsServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);
        services.AddSingleton(_mapperMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(CreerTransactionPrelevementCBCommand).Assembly));

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    private CreerTransactionPrelevementCBCommand CreateValidCommand()
    {
        return new CreerTransactionPrelevementCBCommand
        {
            Statut = TransactionStatut.Attente,
            Montant = 150f,
            Devise = TransactionDevise.Euro,
            Libelle = "Prélèvement CB test",
            HokenRibId = Guid.NewGuid(),
            TransactionDate = DateTimeOffset.Now,
            PrelevementDate = DateTimeOffset.Now.AddDays(5),
            ClientEmail = "client@test.local",
            AbonnementId = Guid.NewGuid(),
            DossierId = Guid.NewGuid()
        };
    }

    [Test]
    public async Task Handle_Should_Map_Request_Set_Id_Mode_And_Type_Create_TransactionPrelevementCB_And_Save()
    {
        // Arrange
        var cancellationToken = new CancellationTokenSource().Token;
        var command = CreateValidCommand();

        var mapped = new TransactionPrelevementCB
        {
            // valeurs minimales + required typiques
            Id = Guid.NewGuid(), // sera écrasé par le handler
            Libelle = command.Libelle,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false,

            Statut = command.Statut,
            Devise = command.Devise,
            Montant = command.Montant,
            HokenRibId = command.HokenRibId,
            TransactionDate = command.TransactionDate ?? DateTimeOffset.Now,
            PrelevementDate = command.PrelevementDate ?? DateTimeOffset.Now.AddDays(5),
            AbonnementId = command.AbonnementId,
            DossierId = command.DossierId
            // si le compilateur te signale d'autres required,
            // ajoute-les ici avec des valeurs simples
        };

        var created = new TransactionPrelevementCB
        {
            Id = Guid.NewGuid(),
            Libelle = command.Libelle,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false,

            Statut = command.Statut,
            Devise = command.Devise,
            Montant = command.Montant,
            HokenRibId = command.HokenRibId,
            TransactionDate = command.TransactionDate ?? DateTimeOffset.Now,
            PrelevementDate = command.PrelevementDate ?? DateTimeOffset.Now.AddDays(5),
            AbonnementId = command.AbonnementId,
            DossierId = command.DossierId
        };

        _mapperMock
            .Setup(m => m.Map<TransactionPrelevementCB>(command))
            .Returns(mapped);

        _transactionsServiceMock
            .Setup(s => s.CreateTransactionPrelevementCBAsync(
                mapped,
                command.ClientEmail,
                cancellationToken))
            .ReturnsAsync(created);

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        result.Should().BeSameAs(created);

        _mapperMock.Verify(
            m => m.Map<TransactionPrelevementCB>(command),
            Times.Once);

        _transactionsServiceMock.Verify(
            s => s.CreateTransactionPrelevementCBAsync(
                It.Is<TransactionPrelevementCB>(t =>
                    t == mapped &&
                    t.Mode == TransactionMode.PrelevementCB &&  // imposé par le handler
                    t.Type == TransactionType.Credit &&         // imposé par le handler
                    t.Id != Guid.Empty),                        // Id généré
                command.ClientEmail,
                cancellationToken),
            Times.Once);

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(cancellationToken),
            Times.Once);
    }

    [Test]
    public async Task Handle_When_Service_Fails_Should_Throw_Wrapped_Exception_And_Not_Save()
    {
        // Arrange
        var cancellationToken = new CancellationTokenSource().Token;
        var command = CreateValidCommand();

        var mapped = new TransactionPrelevementCB
        {
            Id = Guid.NewGuid(),
            Libelle = command.Libelle,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false,

            Statut = command.Statut,
            Devise = command.Devise,
            Montant = command.Montant,
            HokenRibId = command.HokenRibId,
            TransactionDate = command.TransactionDate ?? DateTimeOffset.Now,
            PrelevementDate = command.PrelevementDate ?? DateTimeOffset.Now.AddDays(5),
            AbonnementId = command.AbonnementId,
            DossierId = command.DossierId
        };

        _mapperMock
            .Setup(m => m.Map<TransactionPrelevementCB>(command))
            .Returns(mapped);

        var inner = new InvalidOperationException("boom");

        _transactionsServiceMock
            .Setup(s => s.CreateTransactionPrelevementCBAsync(
                mapped,
                command.ClientEmail,
                cancellationToken))
            .ThrowsAsync(inner);

        // Act
        Func<Task> act = async () => await _mediator.Send(command, cancellationToken);

        // Assert
        var ex = await act.Should().ThrowAsync<Exception>();
        ex.Which.Message.Should().Be("boom");

        _dbContextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
