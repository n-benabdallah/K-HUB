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

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions
{
    [TestFixture]
    public class FiltrerTransactionsQueryTests
    {
        private IMediator _mediator = null!;
        private Mock<ITransactionsService> _transactionsServiceMock = null!;

        [SetUp]
        public void SetUp()
        {
            _transactionsServiceMock = new Mock<ITransactionsService>();

            var services = new ServiceCollection();

            // Nécessaire pour MediatR.Licensing (ILoggerFactory)
            services.AddLogging();

            // MediatR configuré sur l'assembly contenant la feature
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssemblyContaining<FiltrerTransactionsQuery>());

            // Injection du mock
            services.AddScoped(_ => _transactionsServiceMock.Object);

            var provider = services.BuildServiceProvider();
            _mediator = provider.GetRequiredService<IMediator>();
        }

        [Test]
        public async Task Handle_Should_Call_FilterTransactionsAsync_And_Return_Result()
        {
            // Arrange
            var filtre = new TransactionFiltre
            {
                // Propriétés éventuelles si tu veux en définir pour d'autres tests,
                // ici on n'en a pas besoin pour vérifier le câblage.
            };

            // On se contente d'une liste vide pour éviter de gérer les "required" de Transaction.
            var expectedList = new List<Transaction>();

            var cancellationToken = new CancellationTokenSource().Token;

            _transactionsServiceMock
                .Setup(s => s.FilterTransactionsAsync<Transaction, TransactionFiltre>(
                    It.Is<TransactionFiltre>(f => ReferenceEquals(f, filtre)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedList);

            var query = new FiltrerTransactionsQuery
            {
                Filtre = filtre
            };

            // Act
            var result = await _mediator.Send(query, cancellationToken);

            // Assert
            Assert.That(result, Is.SameAs(expectedList));

            _transactionsServiceMock.Verify(s =>
                    s.FilterTransactionsAsync<Transaction, TransactionFiltre>(
                        It.Is<TransactionFiltre>(f => ReferenceEquals(f, filtre)),
                        It.Is<CancellationToken>(ct => ct == cancellationToken)),
                Times.Once);
        }
    }
}
