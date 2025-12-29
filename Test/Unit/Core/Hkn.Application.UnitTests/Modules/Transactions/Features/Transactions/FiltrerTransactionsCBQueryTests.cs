using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class FiltrerTransactionsCBQueryTests
{
    private Mock<ITransactionsService> _transactionsServiceMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionsServiceMock = new Mock<ITransactionsService>();

        var services = new ServiceCollection();

        // Logging pour MediatR (nécessaire dans ta solution)
        services.AddLogging();

        services.AddSingleton(_transactionsServiceMock.Object);

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<FiltrerTransactionsCBQuery>());

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_Service_With_Filtre_And_Return_List()
    {
        // Arrange
        var cancellationToken = new CancellationTokenSource().Token;

        var filtre = new TransactionCBFiltre
        {
            // Renseigne ici les propriétés si ton filtre a des required
            // ex : Statut = TransactionStatut.Attente, etc.
        };

        var expectedList = new List<TransactionCB>
        {
            new TransactionCB
            {
                // minimum pour respecter les required habituels de Transaction/TransactionCB
                Id = Guid.NewGuid(),
                Libelle = "Transaction CB 1",
                CreationDate = DateTimeOffset.Now,
                ModificationDate = DateTimeOffset.Now,
                EstSupprime = false
                // si le compilateur te signale d'autres required, ajoute-les ici
            },
            new TransactionCB
            {
                Id = Guid.NewGuid(),
                Libelle = "Transaction CB 2",
                CreationDate = DateTimeOffset.Now,
                ModificationDate = DateTimeOffset.Now,
                EstSupprime = false
            }
        };

        _transactionsServiceMock
            .Setup(s => s.FilterTransactionsAsync<TransactionCB, TransactionCBFiltre>(
                filtre,
                cancellationToken))
            .ReturnsAsync(expectedList);

        var query = new FiltrerTransactionsCBQuery
        {
            Filtre = filtre
        };

        // Act
        var result = await _mediator.Send(query, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(expectedList));

        _transactionsServiceMock.Verify(
            s => s.FilterTransactionsAsync<TransactionCB, TransactionCBFiltre>(
                filtre,
                cancellationToken),
            Times.Once);
    }
}
