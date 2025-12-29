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
public class GenererXmlVirementsEnAttenteCommandTests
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
            cfg.RegisterServicesFromAssemblyContaining<GenererXmlVirementsEnAttenteCommand>());

        // Injections des mocks
        services.AddScoped(_ => _transactionsServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Call_GenerateXmlVirementsFile_And_SaveChanges_And_Return_True()
    {
        // Arrange
        var now = DateTimeOffset.Now;
        var debutVirement = now.AddDays(-5);
        var finVirement = now.AddDays(5);
        var newVirementDate = now.AddDays(10);

        var cancellationToken = new CancellationTokenSource().Token;

        _transactionsServiceMock
            .Setup(s => s.GenerateXmlVirementsFileAsync(
                debutVirement,
                finVirement,
                newVirementDate,
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var command = new GenererXmlVirementsEnAttenteCommand
        {
            DebutVirementDate = debutVirement,
            FinVirementDate = finVirement,
            NewVirementDate = newVirementDate
        };

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.True);

        _transactionsServiceMock.Verify(s =>
                s.GenerateXmlVirementsFileAsync(
                    debutVirement,
                    finVirement,
                    newVirementDate,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }
}
