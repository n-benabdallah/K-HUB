using System;
using System.Threading;
using System.Threading.Tasks;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class GenererXmlPrelevementsEnAttenteCommandTests
{
    private IMediator _mediator = null!;
    private Mock<ITransactionsService> _transactionsServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;

    [SetUp]
    public void SetUp()
    {
        _transactionsServiceMock = new Mock<ITransactionsService>();
        _contextMock = new Mock<IHokenDbContext>();

        var services = new ServiceCollection();

        // Nécessaire pour MediatR.Licensing (ILoggerFactory)
        services.AddLogging();

        // MediatR configuré sur l'assembly contenant la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<GenererXmlPrelevementsEnAttenteCommand>());

        // Injections des mocks
        services.AddScoped(_ => _transactionsServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_GenerateXmlPrelevementsFile_And_SaveChanges_And_Return_True()
    {
        // Arrange
        var ics = "FRICS123456";
        var hokenIban = "FR7612345678900000000000000";
        var debutPrelevement = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var finPrelevement = new DateTimeOffset(2024, 1, 31, 0, 0, 0, TimeSpan.Zero);
        var newPrelevementDate = new DateTimeOffset(2024, 2, 15, 0, 0, 0, TimeSpan.Zero);

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.GenerateXmlPrelevementsFileAsync(
                ics,
                hokenIban,
                debutPrelevement,
                finPrelevement,
                newPrelevementDate,
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var command = new GenererXmlPrelevementsEnAttenteCommand
        {
            ICS = ics,
            HokenIban = hokenIban,
            DebutPrelevementDate = debutPrelevement,
            FinPrelevementDate = finPrelevement,
            NewPrelevementDate = newPrelevementDate
        };

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.True);

        _transactionsServiceMock.Verify(s =>
                s.GenerateXmlPrelevementsFileAsync(
                    ics,
                    hokenIban,
                    debutPrelevement,
                    finPrelevement,
                    newPrelevementDate,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
