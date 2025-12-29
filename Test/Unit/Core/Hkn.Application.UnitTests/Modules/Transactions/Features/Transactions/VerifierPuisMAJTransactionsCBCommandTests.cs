using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Moq;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class VerifierPuisMAJTransactionsCBCommandTests
{
    private Mock<IMediator> _mediatorMock = null!;
    private VerifierPuisMAJTransactionsCBCommand.Handler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _mediatorMock = new Mock<IMediator>();
        // Handler est public dans VerifierPuisMAJTransactionsCBCommand, on peut l'instancier directement
        _handler = new VerifierPuisMAJTransactionsCBCommand.Handler(_mediatorMock.Object);
    }

    private static TransactionCB CreateTransaction(Guid moduleId)
    {
        return new TransactionCB
        {
            Id = Guid.NewGuid(),
            ModuleId = moduleId,
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,
            Libelle = "Transaction CB de test"
        };
    }

    [Test]
    public async Task Handle_Should_Verify_CB_Links_Update_Transactions_And_Return_Refreshed_List()
    {
        // Arrange
        var moduleId1 = Guid.NewGuid();
        var moduleId2 = Guid.NewGuid();

        var t1 = CreateTransaction(moduleId1);
        var t2 = CreateTransaction(moduleId2);
        var firstList = new List<Transaction> { t1, t2 };

        var t3 = CreateTransaction(Guid.NewGuid());
        var secondList = new List<Transaction> { t3 };

        var cancellationToken = new CancellationTokenSource().Token;

        // 1ère et 2ème appels à VerifierLiensCBActifsQuery
        _mediatorMock
            .SetupSequence(m => m.Send(
                It.IsAny<VerifierLiensCBActifsQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(firstList)   // avant la MAJ
            .ReturnsAsync(secondList); // après la MAJ

        MettreAJourTransactionsCommand? capturedMajCommand = null;

        // Appel à MettreAJourTransactionsCommand
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<MettreAJourTransactionsCommand>(),
                It.IsAny<CancellationToken>()))
            .Callback<IRequest<bool>, CancellationToken>((req, ct) =>
            {
                capturedMajCommand = (MettreAJourTransactionsCommand)req;
            })
            .ReturnsAsync(true);

        var command = new VerifierPuisMAJTransactionsCBCommand();

        // Act
        var result = await _handler.Handle(command, cancellationToken);

        // Assert
        // Le résultat est la liste retournée par le 2ème appel à VerifierLiensCBActifsQuery
        Assert.That(result, Is.SameAs(secondList));

        // On a bien extrait les bons ModuleId pour la commande de MAJ
        Assert.That(capturedMajCommand, Is.Not.Null);
        Assert.That(
            capturedMajCommand!.Ids,
            Is.EquivalentTo(new[] { moduleId1, moduleId2 })
        );

        // Vérification des appels au mediator
        _mediatorMock.Verify(m =>
                m.Send(
                    It.IsAny<VerifierLiensCBActifsQuery>(),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Exactly(2));

        _mediatorMock.Verify(m =>
                m.Send(
                    It.IsAny<MettreAJourTransactionsCommand>(),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
