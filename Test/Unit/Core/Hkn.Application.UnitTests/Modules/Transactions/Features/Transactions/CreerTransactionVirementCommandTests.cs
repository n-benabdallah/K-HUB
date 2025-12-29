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
using Moq;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class CreerTransactionVirementCommandTests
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

        var services = new ServiceCollection();

        // Logging pour MediatR (ILoggerFactory requis par MediatR.Licensing)
        services.AddLogging();

        services.AddSingleton(_transactionsServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);
        services.AddSingleton(_mapperMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<CreerTransactionVirementCommand>());

        _mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();
    }

    private CreerTransactionVirementCommand CreateValidCommand()
    {
        return new CreerTransactionVirementCommand
        {
            Statut = TransactionStatut.Attente,
            Type = TransactionType.Credit,
            Montant = 250f,
            Devise = TransactionDevise.Euro,
            Libelle = "Virement test",
            HokenRibId = Guid.NewGuid(),
            TransactionDate = DateTimeOffset.Now,
            ClientRibId = Guid.NewGuid(),
            TransfertDate = DateTimeOffset.Now.AddDays(1),
            VirementDate = DateTimeOffset.Now.AddDays(3),
            DossierId = Guid.NewGuid()
        };
    }

    [Test]
    public async Task Handle_Should_Map_Request_Set_Id_And_Mode_Create_Virement_And_Save()
    {
        // Arrange
        var cancellationToken = new CancellationTokenSource().Token;
        var command = CreateValidCommand();

        var mapped = new TransactionVirement
        {
            // Champs de base / required
            Id = Guid.NewGuid(), // sera écrasé par le handler
            Libelle = command.Libelle,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false,

            // Champs fonctionnels
            Statut = command.Statut,
            Type = command.Type,
            Devise = command.Devise,
            Montant = command.Montant,
            HokenRibId = command.HokenRibId,
            TransactionDate = command.TransactionDate ?? DateTimeOffset.Now,
            ClientRibId = command.ClientRibId,
            TransfertDate = command.TransfertDate ?? DateTimeOffset.Now.AddDays(1),
            VirementDate = command.VirementDate ?? DateTimeOffset.Now.AddDays(3),
            DossierId = command.DossierId
            // si le compilateur remonte d'autres required, ajoute-les ici
        };

        var created = new TransactionVirement
        {
            Id = Guid.NewGuid(),
            Libelle = command.Libelle,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false,

            Statut = command.Statut,
            Type = command.Type,
            Devise = command.Devise,
            Montant = command.Montant,
            HokenRibId = command.HokenRibId,
            TransactionDate = command.TransactionDate ?? DateTimeOffset.Now,
            ClientRibId = command.ClientRibId,
            TransfertDate = command.TransfertDate ?? DateTimeOffset.Now.AddDays(1),
            VirementDate = command.VirementDate ?? DateTimeOffset.Now.AddDays(3),
            DossierId = command.DossierId
        };

        _mapperMock
            .Setup(m => m.Map<TransactionVirement>(command))
            .Returns(mapped);

        _transactionsServiceMock
            .Setup(s => s.CreateTransactionVirementAsync(mapped, cancellationToken))
            .ReturnsAsync(created);

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        result.Should().BeSameAs(created);

        _mapperMock.Verify(
            m => m.Map<TransactionVirement>(command),
            Times.Once);

        _transactionsServiceMock.Verify(
            s => s.CreateTransactionVirementAsync(
                It.Is<TransactionVirement>(t =>
                    t == mapped &&
                    t.Mode == TransactionMode.Virement &&   // imposé par le handler
                    t.Id != Guid.Empty),                    // Id généré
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

        var mapped = new TransactionVirement
        {
            Id = Guid.NewGuid(),
            Libelle = command.Libelle,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false,

            Statut = command.Statut,
            Type = command.Type,
            Devise = command.Devise,
            Montant = command.Montant,
            HokenRibId = command.HokenRibId,
            TransactionDate = command.TransactionDate ?? DateTimeOffset.Now,
            ClientRibId = command.ClientRibId,
            TransfertDate = command.TransfertDate ?? DateTimeOffset.Now.AddDays(1),
            VirementDate = command.VirementDate ?? DateTimeOffset.Now.AddDays(3),
            DossierId = command.DossierId
        };

        _mapperMock
            .Setup(m => m.Map<TransactionVirement>(command))
            .Returns(mapped);

        var inner = new InvalidOperationException("boom");

        _transactionsServiceMock
            .Setup(s => s.CreateTransactionVirementAsync(mapped, cancellationToken))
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
