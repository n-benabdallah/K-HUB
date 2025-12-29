using System;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class DemarrerAbonnementCommandTests
{
    private Mock<IAbonnementsService> _abonnementsServiceMock = null!;
    private Mock<IHokenDbContext> _dbContextMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private IMediator _mediator = null!;

    [SetUp]
    public void SetUp()
    {
        _abonnementsServiceMock = new Mock<IAbonnementsService>();
        _dbContextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>(); // requis par le ctor du Handler, même s'il n'est pas utilisé

        _dbContextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var services = new ServiceCollection();

        // Logging pour MediatR (ILoggerFactory requis en interne)
        services.AddLogging();

        // Enregistrement des mocks
        services.AddSingleton(_abonnementsServiceMock.Object);
        services.AddSingleton(_dbContextMock.Object);
        services.AddSingleton(_mapperMock.Object);

        // MediatR : on scanne l'assembly qui contient DemarrerAbonnementCommand
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<DemarrerAbonnementCommand>());

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Get_Abonnement_Start_It_SaveChanges_And_Return_Result()
    {
        // Arrange
        var cancellationToken = new CancellationTokenSource().Token;
        var abonnementId = Guid.NewGuid();

        var abonnementDto = new Abonnement
        {
            Id = abonnementId
            // si ton modèle Abonnement a des required en plus,
            // complète-les ici avec des valeurs simples
        };

        var abonnementStarted = new Abonnement
        {
            Id = abonnementId
        };

        _abonnementsServiceMock
            .Setup(s => s.GetAbonnementByIdAsync(abonnementId, cancellationToken))
            .ReturnsAsync(abonnementDto);

        _abonnementsServiceMock
            .Setup(s => s.StartAbonnementAsync(abonnementDto, cancellationToken))
            .ReturnsAsync(abonnementStarted);

        var command = new DemarrerAbonnementCommand
        {
            Id = abonnementId
        };

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(abonnementStarted));

        _abonnementsServiceMock.Verify(
            s => s.GetAbonnementByIdAsync(
                abonnementId,
                cancellationToken),
            Times.Once);

        _abonnementsServiceMock.Verify(
            s => s.StartAbonnementAsync(
                abonnementDto,
                cancellationToken),
            Times.Once);

        _dbContextMock.Verify(
            c => c.SaveChangesAsync(cancellationToken),
            Times.Once);
    }
}
