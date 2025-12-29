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
public class RenseignerAbonnementCBInfosCommandTests
{
    private IMediator _mediator = null!;
    private Mock<IAbonnementsService> _abonnementsServiceMock = null!;
    private Mock<ICBInfosService> _cbInfosServiceMock = null!;
    private Mock<ITransactionsService> _transactionsServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<IMapper> _mapperMock = null!;

    [SetUp]
    public void SetUp()
    {
        _abonnementsServiceMock = new Mock<IAbonnementsService>();
        _cbInfosServiceMock = new Mock<ICBInfosService>();
        _transactionsServiceMock = new Mock<ITransactionsService>();
        _contextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();

        var services = new ServiceCollection();

        // Nécessaire pour MediatR.Licensing (ILoggerFactory)
        services.AddLogging();

        // MediatR configuré sur l'assembly contenant la feature
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<RenseignerAbonnementCBInfosCommand>());

        // Injections des mocks
        services.AddScoped(_ => _abonnementsServiceMock.Object);
        services.AddScoped(_ => _cbInfosServiceMock.Object);
        services.AddScoped(_ => _transactionsServiceMock.Object);
        services.AddScoped(_ => _contextMock.Object);
        services.AddScoped(_ => _mapperMock.Object);

        var provider = services.BuildServiceProvider();
        _mediator = provider.GetRequiredService<IMediator>();
    }

    [Test]
    public async Task Handle_Should_Create_CBInfos_Associate_To_Abonnement_And_SaveChanges()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var abonnementId = Guid.NewGuid();

        var cbInfosDto = new CBInfos
        {
            Id = Guid.NewGuid(),
            Alias = "ALIAS_TEST",
            Pan = "411111XXXXXX1111"
        };

        var createdCbInfos = new CBInfos
        {
            Id = Guid.NewGuid(),
            Alias = "ALIAS_TEST",
            Pan = "411111XXXXXX1111"
        };

        var transaction = new TransactionPrelevementCB
        {
            Id = transactionId,
            ModuleId = transactionId,
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,
            Libelle = "Transaction prélèvement CB",
            AbonnementId = abonnementId
        };

        var existingAbonnement = new Abonnement
        {
            Id = abonnementId
        };

        var updatedAbonnement = new Abonnement
        {
            Id = abonnementId,
            CBInfosId = createdCbInfos.Id
        };

        var cancellationToken = new CancellationTokenSource().Token;

        _cbInfosServiceMock
            .Setup(s => s.GetCBInfosByTransactionIdAsync(
                transactionId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(cbInfosDto);

        _cbInfosServiceMock
            .Setup(s => s.CreateCBInfosAsync(
                cbInfosDto,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdCbInfos);

        _transactionsServiceMock
            .Setup(s => s.GetTransactionPrelevementCBByIdAsync(
                transactionId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        _abonnementsServiceMock
            .Setup(s => s.GetAbonnementByIdAsync(
                abonnementId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingAbonnement);

        _abonnementsServiceMock
            .Setup(s => s.UpdateAbonnementAsync(
                It.Is<Abonnement>(a =>
                    a == existingAbonnement &&
                    a.CBInfosId == createdCbInfos.Id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedAbonnement);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var command = new RenseignerAbonnementCBInfosCommand
        {
            TransactionId = transactionId
        };

        // Act
        var result = await _mediator.Send(command, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(updatedAbonnement));

        _cbInfosServiceMock.Verify(s =>
                s.GetCBInfosByTransactionIdAsync(
                    transactionId,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _cbInfosServiceMock.Verify(s =>
                s.CreateCBInfosAsync(
                    cbInfosDto,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _transactionsServiceMock.Verify(s =>
                s.GetTransactionPrelevementCBByIdAsync(
                    transactionId,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _abonnementsServiceMock.Verify(s =>
                s.GetAbonnementByIdAsync(
                    abonnementId,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _abonnementsServiceMock.Verify(s =>
                s.UpdateAbonnementAsync(
                    It.Is<Abonnement>(a =>
                        a == existingAbonnement &&
                        a.CBInfosId == createdCbInfos.Id),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }

    [Test]
    public void Handle_Should_Throw_ArgumentNullException_When_AbonnementId_Is_Null()
    {
        // Arrange
        var transactionId = Guid.NewGuid();

        var cbInfosDto = new CBInfos
        {
            Id = Guid.NewGuid(),
            Alias = "ALIAS_TEST",
            Pan = "411111XXXXXX1111"
        };

        var createdCbInfos = new CBInfos
        {
            Id = Guid.NewGuid(),
            Alias = "ALIAS_TEST",
            Pan = "411111XXXXXX1111"
        };

        var transactionWithoutAbonnement = new TransactionPrelevementCB
        {
            Id = transactionId,
            ModuleId = transactionId,
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,
            Libelle = "Transaction sans abonnement",
            AbonnementId = null
        };

        var cancellationToken = new CancellationTokenSource().Token;

        _cbInfosServiceMock
            .Setup(s => s.GetCBInfosByTransactionIdAsync(
                transactionId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(cbInfosDto);

        _cbInfosServiceMock
            .Setup(s => s.CreateCBInfosAsync(
                cbInfosDto,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdCbInfos);

        _transactionsServiceMock
            .Setup(s => s.GetTransactionPrelevementCBByIdAsync(
                transactionId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactionWithoutAbonnement);

        var command = new RenseignerAbonnementCBInfosCommand
        {
            TransactionId = transactionId
        };

        // Act & Assert
        Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await _mediator.Send(command, cancellationToken));
    }
}
