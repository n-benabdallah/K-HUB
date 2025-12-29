using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Interfaces;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class SupprimerTransactionCommandTests
{
    private Mock<ITransactionsService> _transactionsServiceMock = null!;
    private Mock<IComptaService> _comptaServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<IMediator> _mediatorMock = null!;
    private IRequestHandler<SupprimerTransactionCommand, Transaction> _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionsServiceMock = new Mock<ITransactionsService>();
        _comptaServiceMock = new Mock<IComptaService>();
        _contextMock = new Mock<IHokenDbContext>();
        _mediatorMock = new Mock<IMediator>();

        var handlerType = typeof(SupprimerTransactionCommand)
            .GetNestedType("Handler", BindingFlags.NonPublic);

        _handler = (IRequestHandler<SupprimerTransactionCommand, Transaction>)Activator.CreateInstance(
                       handlerType!,
                       _transactionsServiceMock.Object,
                       _comptaServiceMock.Object,
                       _contextMock.Object,
                       _mediatorMock.Object)!;
    }

    private static TransactionCB CreateTransaction(TransactionStatut statut, TransactionMode mode)
    {
        return new TransactionCB
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,
            Libelle = "Transaction de test",
            Statut = statut,
            Mode = mode
        };
    }

    [TestCase(TransactionStatut.Transfere)]
    [TestCase(TransactionStatut.Effectue)]
    public void Handle_Should_Throw_When_Statut_Is_Transfere_Or_Effectue(TransactionStatut statut)
    {
        // Arrange
        var transaction = CreateTransaction(statut, TransactionMode.CB);
        var command = new SupprimerTransactionCommand { Id = transaction.Id };

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.GetTransactionByIdAsync(
                transaction.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Act & Assert
        Assert.ThrowsAsync<Exception>(async () =>
            await _handler.Handle(command, cancellationToken));

        _transactionsServiceMock.Verify(s =>
                s.SoftDeleteTransactionAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);

        _mediatorMock.Verify(m =>
                m.Send(It.IsAny<FiltrerQuittances_TransactionsQuery>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task Handle_Should_SoftDelete_And_Cancel_CB_And_SaveChanges_When_Statut_Is_Deletable_And_Mode_Is_CB()
    {
        // Arrange
        var transaction = CreateTransaction(TransactionStatut.Attente, TransactionMode.CB);
        var command = new SupprimerTransactionCommand { Id = transaction.Id };

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.GetTransactionByIdAsync(
                transaction.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // Pas de quittances associées pour simplifier, la liste est vide
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<IRequest<List<Quittance_Transaction>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Quittance_Transaction>());

        // Soft delete renvoie la transaction
        _transactionsServiceMock
            .Setup(s => s.SoftDeleteTransactionAsync(
                transaction.ModuleId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        // ✅ CancelTransactionCBAsync doit renvoyer un TransactionCB (Task<TransactionCB>)
        _transactionsServiceMock
            .Setup(s => s.CancelTransactionCBAsync(
                transaction.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(transaction));

        _transactionsServiceMock.Verify(s =>
                s.GetTransactionByIdAsync(
                    transaction.Id,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _mediatorMock.Verify(m =>
                m.Send(
                    It.IsAny<FiltrerQuittances_TransactionsQuery>(),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.SoftDeleteTransactionAsync(
                    transaction.ModuleId,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.CancelTransactionCBAsync(
                    transaction.Id,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }

    [Test]
    public async Task Handle_Should_SoftDelete_And_Not_Cancel_CB_When_Mode_Is_Not_CB()
    {
        // Arrange
        var transaction = CreateTransaction(TransactionStatut.Attente, TransactionMode.Virement);
        var command = new SupprimerTransactionCommand { Id = transaction.Id };

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.GetTransactionByIdAsync(
                transaction.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<IRequest<List<Quittance_Transaction>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Quittance_Transaction>());

        _transactionsServiceMock
            .Setup(s => s.SoftDeleteTransactionAsync(
                transaction.ModuleId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(transaction));

        _transactionsServiceMock.Verify(s =>
                s.SoftDeleteTransactionAsync(
                    transaction.ModuleId,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.CancelTransactionCBAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()),
            Times.Never);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
