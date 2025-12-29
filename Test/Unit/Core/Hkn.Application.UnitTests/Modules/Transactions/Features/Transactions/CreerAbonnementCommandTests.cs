using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Moq;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions
{
    [TestFixture]
    public class CreerAbonnementCommandTests
    {
        private Mock<IAbonnementsService> _abonnementsServiceMock = null!;
        private Mock<IHokenDbContext> _contextMock = null!;
        private Mock<IMapper> _mapperMock = null!;
        private IRequestHandler<CreerAbonnementCommand, Abonnement> _handler = null!;

        [SetUp]
        public void SetUp()
        {
            _abonnementsServiceMock = new Mock<IAbonnementsService>();
            _contextMock = new Mock<IHokenDbContext>();
            _mapperMock = new Mock<IMapper>();

            // Récupération du Handler privé imbriqué dans la commande
            Type handlerType = typeof(CreerAbonnementCommand)
                .GetNestedType("Handler", BindingFlags.NonPublic)!;

            _handler = (IRequestHandler<CreerAbonnementCommand, Abonnement>)Activator.CreateInstance(
                handlerType,
                _abonnementsServiceMock.Object,
                _contextMock.Object,
                _mapperMock.Object
            )!;
        }

        [Test]
        public async Task Handle_Should_Map_Command_Create_Abonnement_SaveChanges_And_Return_Result()
        {
            // Arrange
            var cancellationToken = new CancellationTokenSource().Token;

            var command = new CreerAbonnementCommand
            {
                MontantInitial = 100f,
                MontantRecurrent = 50f,
                DebutDate = DateTimeOffset.UtcNow,
                FinDate = DateTimeOffset.UtcNow.AddMonths(6),
                Frequence = AbonnementFrequence.Mensuel, // adapte si le nom diffère
                PrelevementJour = 5
            };

            // Abonnement issu du mapping
            var mappedAbonnement = new Abonnement
            {
                // complète ici les "required" si ton modèle en a
                Id = Guid.NewGuid()
            };

            // Abonnement tel que "persisté" par le service
            var createdAbonnement = new Abonnement
            {
                // idem, complète les required si besoin
                Id = Guid.NewGuid()
            };

            _mapperMock
                .Setup(m => m.Map<Abonnement>(command))
                .Returns(mappedAbonnement);

            _abonnementsServiceMock
                .Setup(s => s.CreateAbonnementAsync(mappedAbonnement, cancellationToken))
                .ReturnsAsync(createdAbonnement);

            _contextMock
                .Setup(c => c.SaveChangesAsync(cancellationToken))
                .ReturnsAsync(1);

            // Act
            Abonnement result = await _handler.Handle(command, cancellationToken);

            // Assert
            Assert.That(result, Is.SameAs(createdAbonnement));

            _mapperMock.Verify(m =>
                    m.Map<Abonnement>(command),
                Times.Once);

            _abonnementsServiceMock.Verify(s =>
                    s.CreateAbonnementAsync(
                        It.Is<Abonnement>(a => a == mappedAbonnement),
                        cancellationToken),
                Times.Once);

            _contextMock.Verify(c =>
                    c.SaveChangesAsync(cancellationToken),
                Times.Once);
        }
    }
}
