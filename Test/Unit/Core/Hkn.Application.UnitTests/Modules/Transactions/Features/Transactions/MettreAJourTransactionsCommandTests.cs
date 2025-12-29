using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.CoucheCompta.Features;
using Hkn.Application.CoucheCompta.Models;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Moq;
using System.Reflection;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class MettreAJourTransactionsCommandTests
{
    private Mock<ITransactionsService> _transactionsServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<IMediator> _mediatorMock = null!;
    private IRequestHandler<MettreAJourTransactionsCommand, bool> _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionsServiceMock = new Mock<ITransactionsService>();
        _contextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();
        _mediatorMock = new Mock<IMediator>();

        var handlerType = typeof(MettreAJourTransactionsCommand)
            .GetNestedType("Handler", BindingFlags.NonPublic);

        _handler = (IRequestHandler<MettreAJourTransactionsCommand, bool>)Activator.CreateInstance(
                       handlerType!,
                       _transactionsServiceMock.Object,
                       _contextMock.Object,
                       _mapperMock.Object,
                       _mediatorMock.Object)!;
    }

    private static TransactionCB CreateTransactionCB(TransactionStatut statut, TransactionMode mode)
    {
        return new TransactionCB
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,
            Libelle = "Transaction CB de test",
            Statut = statut,
            Mode = mode
        };
    }

    [Test]
    public async Task Handle_Should_Validate_Transaction_When_ExistInSystempay_And_Statut_Effectue()
    {
        // Arrange
        var transaction = CreateTransactionCB(TransactionStatut.Attente, TransactionMode.CB);
        var id = transaction.Id;
        var command = new MettreAJourTransactionsCommand
        {
            Ids = new List<Guid> { id }
        };

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.GetTransactionCBByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        _transactionsServiceMock
            .Setup(s => s.CheckIfExistInSystempayAsync(
                transaction.ModuleId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _transactionsServiceMock
            .Setup(s => s.GetSystempayStatutAsync(
                transaction,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(TransactionStatut.Effectue);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, cancellationToken);

        // Assert
        Assert.That(result, Is.True);

        _transactionsServiceMock.Verify(s =>
                s.GetTransactionCBByIdAsync(
                    id,
                    It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.CheckIfExistInSystempayAsync(
                    transaction.ModuleId,
                    It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.GetSystempayStatutAsync(
                    transaction,
                    It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.UpdateTransactionAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _mediatorMock.Verify(m =>
                m.Send(
                    It.IsAny<ValiderTransactionDansQuittanceCommand>(),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _mediatorMock.Verify(m =>
                m.Send(
                    It.IsAny<FiltrerQuittances_TransactionsQuery>(),
                    It.IsAny<CancellationToken>()),
            Times.Never);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }

    [Test]
    public async Task Handle_Should_Update_Transaction_And_Clean_Quittances_When_ExistInSystempay_And_Statut_Expire()
    {
        // Arrange
        var transaction = CreateTransactionCB(TransactionStatut.Attente, TransactionMode.CB);
        var id = transaction.Id;
        var moduleId = transaction.ModuleId;

        var command = new MettreAJourTransactionsCommand
        {
            Ids = new List<Guid> { id }
        };

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.GetTransactionCBByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        _transactionsServiceMock
            .Setup(s => s.CheckIfExistInSystempayAsync(
                moduleId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _transactionsServiceMock
            .Setup(s => s.GetSystempayStatutAsync(
                transaction,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(TransactionStatut.Expire);

        _transactionsServiceMock
            .Setup(s => s.UpdateTransactionAsync(
                It.Is<TransactionCB>(t =>
                    ReferenceEquals(t, transaction) &&
                    t.Statut == TransactionStatut.Expire),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        var quittanceId = Guid.NewGuid();

        var qtByTransIdWithQuittance = new Quittance_Transaction
        {
            Id = Guid.NewGuid(),
            TransactionId = moduleId,
            QuittanceId = quittanceId,
            AffectationDate = DateTime.UtcNow
        };

        var qtByTransIdWithoutQuittance = new Quittance_Transaction
        {
            Id = Guid.NewGuid(),
            TransactionId = moduleId,
            QuittanceId = null,
            AffectationDate = DateTime.UtcNow
        };

        var qtByQuittId = new Quittance_Transaction
        {
            Id = Guid.NewGuid(),
            TransactionId = moduleId,
            QuittanceId = quittanceId,
            AffectationDate = DateTime.UtcNow
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerQuittances_TransactionsQuery>(q =>
                    q.Filtre.TransactionId == moduleId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Quittance_Transaction>
            {
                qtByTransIdWithQuittance,
                qtByTransIdWithoutQuittance
            });

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerQuittances_TransactionsQuery>(q =>
                    q.Filtre.QuittanceId == quittanceId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Quittance_Transaction>
            {
                qtByQuittId
            });

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, cancellationToken);

        // Assert
        Assert.That(result, Is.True);

        Assert.That(transaction.Statut, Is.EqualTo(TransactionStatut.Expire));

        _transactionsServiceMock.Verify(s =>
                s.GetTransactionCBByIdAsync(
                    id,
                    It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.CheckIfExistInSystempayAsync(
                    moduleId,
                    It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.GetSystempayStatutAsync(
                    transaction,
                    It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.UpdateTransactionAsync(
                    It.Is<TransactionCB>(t =>
                        ReferenceEquals(t, transaction) &&
                        t.Statut == TransactionStatut.Expire),
                    It.IsAny<CancellationToken>()),
            Times.Once);

        _mediatorMock.Verify(m =>
                m.Send(
                    It.Is<FiltrerQuittances_TransactionsQuery>(q =>
                        q.Filtre.TransactionId == moduleId),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _mediatorMock.Verify(m =>
                m.Send(
                    It.Is<FiltrerQuittances_TransactionsQuery>(q =>
                        q.Filtre.QuittanceId == quittanceId),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _mediatorMock.Verify(m =>
                m.Send(
                    It.IsAny<ModifierQuittance_TransactionCommand>(),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.AtLeastOnce);

        _mediatorMock.Verify(m =>
                m.Send(
                    It.IsAny<SupprimerQuittance_TransactionCommand>(),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Exactly(2));

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
