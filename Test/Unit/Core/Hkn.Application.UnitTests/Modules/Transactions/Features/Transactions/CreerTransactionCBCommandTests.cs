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
public class CreerTransactionCBCommandTests
{
    private IMediator _mediator = null!;
    private Mock<ITransactionsService> _transactionsServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<IMapper> _mapperMock = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionsServiceMock = new Mock<ITransactionsService>();
        _contextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();

        var services = new ServiceCollection();

        // MediatR (comme dans les features Tâches / Relances)
        services.AddLogging(); // pour MediatR.Licensing
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<CreerTransactionCBCommand>());

        // Mocks injectés via DI
        services.AddScoped(_ => _transactionsServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);
        services.AddScoped(_ => _mapperMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
    }

    private CreerTransactionCBCommand CreateValidCommand()
    {
        return new CreerTransactionCBCommand
        {
            Statut = TransactionStatut.Attente,
            Type = TransactionType.Credit,
            Montant = 123.45f,
            Devise = TransactionDevise.Euro,
            Libelle = "Paiement CB dossier X",
            HokenRibId = Guid.NewGuid(),
            TransactionDate = DateTimeOffset.Now,
            ExpirationLienDate = DateTimeOffset.Now.AddDays(2),
            DossierId = Guid.NewGuid()
        };
    }

    [Test]
    public async Task Handle_Should_Map_Request_Set_Id_And_Mode_Create_TransactionCB_And_Save()
    {
        // Arrange
        var cancellationToken = new CancellationTokenSource().Token;
        var command = CreateValidCommand();

        var mappedTransactionCB = new TransactionCB
        {
            // champs required typiques de tes models Transactions
            Id = Guid.NewGuid(),                // sera réécrasé par le handler
            Libelle = command.Libelle,
            CreationDate = DateTimeOffset.Now,
            ModificationDate = DateTimeOffset.Now,
            EstSupprime = false,

            Statut = command.Statut,
            Devise = command.Devise,
            Montant = command.Montant,
            HokenRibId = command.HokenRibId,
            TransactionDate = command.TransactionDate ?? DateTimeOffset.Now,
            DossierId = command.DossierId
            // si le compilateur remonte d'autres "required",
            // ajoute-les ici avec une valeur quelconque
        };

        var createdTransactionCB = new TransactionCB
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
            DossierId = command.DossierId
        };

        _mapperMock
            .Setup(m => m.Map<TransactionCB>(command))
            .Returns(mappedTransactionCB);

        _transactionsServiceMock
            .Setup(s => s.CreateTransactionCBAsync(mappedTransactionCB, cancellationToken))
            .ReturnsAsync(createdTransactionCB);

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        result.Should().BeSameAs(createdTransactionCB);

        _mapperMock.Verify(m =>
                m.Map<TransactionCB>(command),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.CreateTransactionCBAsync(
                    It.Is<TransactionCB>(t =>
                        t == mappedTransactionCB &&
                        t.Mode == TransactionMode.CB &&        // le handler doit imposer CB
                        t.Id != Guid.Empty),                   // et générer un Id
                    cancellationToken),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(cancellationToken),
            Times.Once);
    }

    [Test]
    public void Handle_When_Service_Fails_Should_Throw_Wrapped_Exception_And_Not_Save()
    {
        // Arrange
        var cancellationToken = new CancellationTokenSource().Token;
        var command = CreateValidCommand();

        var mappedTransactionCB = new TransactionCB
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
            DossierId = command.DossierId
        };

        _mapperMock
            .Setup(m => m.Map<TransactionCB>(command))
            .Returns(mappedTransactionCB);

        var innerException = new InvalidOperationException("boom");

        _transactionsServiceMock
            .Setup(s => s.CreateTransactionCBAsync(mappedTransactionCB, cancellationToken))
            .ThrowsAsync(innerException);

        // Act
        var ex = Assert.ThrowsAsync<Exception>(async () =>
            await _mediator.Send(command, cancellationToken));

        // Assert
        ex.Should().NotBeNull();
        ex!.Message.Should().Be("boom"); // le handler wrappe l'exception en Exception(ex.Message)

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
