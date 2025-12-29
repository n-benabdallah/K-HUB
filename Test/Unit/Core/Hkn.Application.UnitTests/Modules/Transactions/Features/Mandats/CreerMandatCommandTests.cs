using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Features.Mandats;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Moq;
using System.Reflection;
using System.Runtime.Serialization;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Mandats;

[TestFixture]
public class CreerMandatCommandTests
{
    private Mock<IMandatsService> _mandatsServiceMock = null!;
    private Mock<ITransactionsRibService> _transactionsRibServiceMock = null!;
    private Mock<IHokenDbContext> _contextMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private IRequestHandler<CreerMandatCommand, Mandat> _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _mandatsServiceMock = new Mock<IMandatsService>();
        _transactionsRibServiceMock = new Mock<ITransactionsRibService>();
        _contextMock = new Mock<IHokenDbContext>();
        _mapperMock = new Mock<IMapper>();

        var handlerType = typeof(CreerMandatCommand)
            .GetNestedType("Handler", BindingFlags.NonPublic);

        _handler = (IRequestHandler<CreerMandatCommand, Mandat>)Activator.CreateInstance(
                       handlerType!,
                       _mandatsServiceMock.Object,
                       _transactionsRibServiceMock.Object,
                       _contextMock.Object,
                       _mapperMock.Object)!;
    }

    private static Mandat CreateMandatFromCommand(CreerMandatCommand command)
    {
        // On évite les problèmes de "required" en créant l'objet sans appeler son ctor
        var mandat = (Mandat)FormatterServices.GetUninitializedObject(typeof(Mandat));

        mandat.RumId = command.RumId;
        mandat.ICS = command.ICS;
        mandat.DossierId = command.DossierId;
        mandat.HokenRibId = command.HokenRibId;
        mandat.ClientRibId = command.ClientRibId;
        mandat.DernierPrelevementDate = command.DernierPrelevementDate;
        mandat.EstActif = command.EstActif;
        mandat.DebutDate = command.DebutDate;
        mandat.FinDate = command.FinDate;

        return mandat;
    }

    [Test]
    public async Task Handle_Should_Create_Mandat_When_No_Overlapping_Active_Mandat()
    {
        // Arrange
        var cmd = new CreerMandatCommand
        {
            RumId = "RUM001",
            ICS = "ICS123",
            DossierId = Guid.NewGuid(),
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            DernierPrelevementDate = null,
            EstActif = true,
            DebutDate = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero),
            FinDate = null
        };

        var dtoMandat = CreateMandatFromCommand(cmd);

        var createdMandat = (Mandat)FormatterServices.GetUninitializedObject(typeof(Mandat));

        var cancellationToken = new CancellationTokenSource().Token;

        _mapperMock
            .Setup(m => m.Map<Mandat>(It.Is<CreerMandatCommand>(c => c == cmd)))
            .Returns(dtoMandat);

        // Vérification de l'existence des deux RIB (le résultat ne nous intéresse pas ici)
        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(
                dtoMandat.HokenRibId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((TransactionRib)null!);

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(
                dtoMandat.ClientRibId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((TransactionRib)null!);

        // Aucun mandat actif conflictuel → FilterMandatsAsync renvoie une liste vide
        _mandatsServiceMock
            .Setup(s => s.FilterMandatsAsync(
                It.Is<MandatFiltre>(f =>
                    f.ClientRibId == dtoMandat.ClientRibId &&
                    f.HokenRibId == dtoMandat.HokenRibId &&
                    f.InclureNonActif == false),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Mandat>());

        _mandatsServiceMock
            .Setup(s => s.CreateMandatAsync(
                dtoMandat,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdMandat);

        _contextMock
            .Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(cmd, cancellationToken);

        // Assert
        Assert.That(result, Is.SameAs(createdMandat));

        _mapperMock.Verify(m =>
                m.Map<Mandat>(It.Is<CreerMandatCommand>(c => c == cmd)),
            Times.Once);

        _transactionsRibServiceMock.Verify(s =>
                s.GetTransactionRibByIdAsync(
                    dtoMandat.HokenRibId,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _transactionsRibServiceMock.Verify(s =>
                s.GetTransactionRibByIdAsync(
                    dtoMandat.ClientRibId,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _mandatsServiceMock.Verify(s =>
                s.FilterMandatsAsync(
                    It.Is<MandatFiltre>(f =>
                        f.ClientRibId == dtoMandat.ClientRibId &&
                        f.HokenRibId == dtoMandat.HokenRibId &&
                        f.InclureNonActif == false),
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _mandatsServiceMock.Verify(s =>
                s.CreateMandatAsync(
                    dtoMandat,
                    It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.Is<CancellationToken>(ct => ct == cancellationToken)),
            Times.Once);
    }

    [Test]
    public void Handle_Should_Throw_When_Overlapping_Active_Mandat_Exists()
    {
        // Arrange
        var cmd = new CreerMandatCommand
        {
            RumId = "RUM002",
            ICS = "ICS456",
            DossierId = Guid.NewGuid(),
            HokenRibId = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            DernierPrelevementDate = null,
            EstActif = true,
            DebutDate = new DateTimeOffset(2024, 5, 1, 0, 0, 0, TimeSpan.Zero),
            FinDate = null
        };

        var dtoMandat = CreateMandatFromCommand(cmd);

        var cancellationToken = new CancellationTokenSource().Token;

        _mapperMock
            .Setup(m => m.Map<Mandat>(It.Is<CreerMandatCommand>(c => c == cmd)))
            .Returns(dtoMandat);

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(
                dtoMandat.HokenRibId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((TransactionRib)null!);

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(
                dtoMandat.ClientRibId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((TransactionRib)null!);

        // On crée un mandat "actif" qui recouvre les dates (FinDate = null → condition du Where == true)
        var existingMandat = (Mandat)FormatterServices.GetUninitializedObject(typeof(Mandat));
        existingMandat.ClientRibId = dtoMandat.ClientRibId;
        existingMandat.HokenRibId = dtoMandat.HokenRibId;
        existingMandat.DebutDate = dtoMandat.DebutDate.AddMonths(-1);
        existingMandat.FinDate = null; // => FinDate == null ⇒ considéré comme actif après filtrage

        _mandatsServiceMock
            .Setup(s => s.FilterMandatsAsync(
                It.Is<MandatFiltre>(f =>
                    f.ClientRibId == dtoMandat.ClientRibId &&
                    f.HokenRibId == dtoMandat.HokenRibId &&
                    f.InclureNonActif == false),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Mandat> { existingMandat });

        var command = cmd;

        // Act
        var ex = Assert.ThrowsAsync<Exception>(async () =>
            await _handler.Handle(command, cancellationToken));

        // Assert
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Il existe déjà un mandat actif pour ces deux parties sur ces dates."));

        // Dans ce scénario, on ne doit pas créer de mandat ni sauver
        _mandatsServiceMock.Verify(s =>
                s.CreateMandatAsync(It.IsAny<Mandat>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _contextMock.Verify(c =>
                c.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
