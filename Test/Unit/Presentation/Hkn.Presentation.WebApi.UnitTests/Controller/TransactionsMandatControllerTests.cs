using FluentAssertions;
using Hkn.Application.Modules.Mandats.Features.Mandats;
using Hkn.Application.Modules.Transactions.Features.Mandats;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Presentation.WebApi.Controller;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Hkn.Presentation.WebApi.UnitTests.Controller;

[TestFixture]
public class TransactionsMandatControllerTests
{
    private Mock<IMediator> _mediatorMock = null!;
    private TransactionsController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _mediatorMock = new Mock<IMediator>(MockBehavior.Strict);
        _controller = new TransactionsController(_mediatorMock.Object);
    }

    [TearDown]
    public void TearDown()
    {
        _mediatorMock.VerifyNoOtherCalls();
    }

    private static Mandat CreateMandat()
    {
        return new Mandat
        {
            Id = Guid.NewGuid(),
            ClientRibId = Guid.NewGuid(),
            ICS = "FRICS123456",
            RumId = "RUM-123456",
            DebutDate = DateTimeOffset.UtcNow
        };
    }

    #region AjouterMandat

    [Test]
    public async Task AjouterMandat_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var expected = CreateMandat();

        var command = new CreerMandatCommand
        {
            // required
            DossierId = Guid.NewGuid(),
            HokenRibId = Guid.NewGuid(),
            EstActif = true,

            // autres champs utiles pour le test
            ClientRibId = expected.ClientRibId,
            ICS = expected.ICS,
            RumId = expected.RumId,
            DebutDate = expected.DebutDate
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.AjouterMandat(command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region RecupererMandatId

    [Test]
    public async Task RecupererMandatId_Should_Send_Query_And_Return_Ok()
    {
        // Arrange
        var mandatId = Guid.NewGuid();
        var expected = CreateMandat();

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<RecupererMandatParIdQuery>(q => q.Id == mandatId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.RecupererMandatId(mandatId);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<RecupererMandatParIdQuery>(q => q.Id == mandatId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region ModifierMandat

    [Test]
    public async Task ModifierMandat_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var mandat = CreateMandat();

        var command = new ModifierMandatCommand
        {
            Mandat = mandat
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mandat);

        // Act
        var result = await _controller.ModifierMandat(mandat.Id, command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(mandat);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void ModifierMandat_Should_Throw_When_MandatId_Does_Not_Match_Command()
    {
        // Arrange
        var mandat = CreateMandat();
        var otherId = Guid.NewGuid();

        var command = new ModifierMandatCommand
        {
            Mandat = mandat
        };

        // Act
        var act = () => _controller.ModifierMandat(otherId, command);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        ex.Should().NotBeNull();
        ex!.Message.Should().Be("Vous devez renseigner un seul identifiant d'un mandat");
    }

    #endregion

    #region SupprimerMandat

    [Test]
    public async Task SupprimerMandat_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var id = Guid.NewGuid();
        var expected = CreateMandat();

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<SupprimerMandatCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.SupprimerMandat(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<SupprimerMandatCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region FiltrerMandats

    [Test]
    public async Task FiltrerMandats_Should_Send_Query_With_Filtre_And_Return_List()
    {
        // Arrange
        var filtre = new MandatFiltre();

        var expected = new List<Mandat>
        {
            CreateMandat()
        };

        FiltrerMandatsQuery? sentQuery = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<FiltrerMandatsQuery>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<List<Mandat>>, CancellationToken>((req, _) =>
            {
                sentQuery = (FiltrerMandatsQuery)req;
            })
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerMandats(filtre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        sentQuery.Should().NotBeNull();
        sentQuery!.Filtre.Should().BeSameAs(filtre);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<FiltrerMandatsQuery>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region DesactiverMandat

    [Test]
    public async Task DesactiverMandat_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var mandatId = Guid.NewGuid();
        var expected = CreateMandat();

        DesactiverMandatCommand? sentCommand = null;

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<DesactiverMandatCommand>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Mandat>, CancellationToken>((req, _) =>
            {
                sentCommand = (DesactiverMandatCommand)req;
            })
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.DesactiverMandat(mandatId);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        sentCommand.Should().NotBeNull();
        sentCommand!.MandatId.Should().Be(mandatId);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<DesactiverMandatCommand>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion
}
