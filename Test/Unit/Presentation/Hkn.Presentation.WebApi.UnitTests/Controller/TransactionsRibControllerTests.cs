using FluentAssertions;
using Hkn.Application.Common.Enums;
using Hkn.Application.Modules.Transactions.Features.Rib;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Presentation.WebApi.Controller;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Hkn.Presentation.WebApi.UnitTests.Controller;

[TestFixture]
public class TransactionsRibControllerTests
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

    [Test]
    public async Task AjouterTransactionRib_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var command = new CreerTransactionRibCommand
        {
            Type = CoordonneesBancairesType.Defaut,
            Titulaire = "TITULAIRE TEST",
            Domiciliation = "BANQUE TEST",
            Iban = "FR7612345678901234567890185",
            Bic = "ABCDEFGHXXX"
        };

        var created = new TransactionRib
        {
            Id = Guid.NewGuid(),
            Type = CoordonneesBancairesType.Defaut,
            Titulaire = "TITULAIRE TEST",
            Domiciliation = "BANQUE TEST",
            Iban = "FR7612345678901234567890185",
            Bic = "ABCDEFGHXXX",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        // Act
        var result = await _controller.AjouterTransactionRib(command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(created);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RecupererTransactionRibId_Should_Send_Query_And_Return_Ok()
    {
        // Arrange
        var ribId = Guid.NewGuid();

        var expected = new TransactionRib
        {
            Id = ribId,
            Type = CoordonneesBancairesType.Defaut,
            Titulaire = "TITULAIRE TEST",
            Domiciliation = "BANQUE TEST",
            Iban = "FR7612345678901234567890185",
            Bic = "ABCDEFGHXXX",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<RecupererTransactionRibParIdQuery>(q => q.Id == ribId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.RecupererTransactionRibId(ribId);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<RecupererTransactionRibParIdQuery>(q => q.Id == ribId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ModifierTransactionRib_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var ribId = Guid.NewGuid();

        var rib = new TransactionRib
        {
            Id = ribId,
            Type = CoordonneesBancairesType.Defaut,
            Titulaire = "TITULAIRE MODIFIÉ",
            Domiciliation = "BANQUE MODIFIÉE",
            Iban = "FR7612345678901234567890185",
            Bic = "ABCDEFGHXXX",
            CreationDate = DateTimeOffset.UtcNow.AddDays(-1),
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        var command = new ModifierTransactionRibCommand
        {
            TransactionRib = rib
        };

        _mediatorMock
            .Setup(m => m.Send(command, It.IsAny<CancellationToken>()))
            .ReturnsAsync(rib);

        // Act
        var result = await _controller.ModifierTransactionRib(ribId, command);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(rib);

        _mediatorMock.Verify(
            m => m.Send(command, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task SupprimerTransactionRib_Should_Send_Command_And_Return_Ok()
    {
        // Arrange
        var id = Guid.NewGuid();

        var expected = new TransactionRib
        {
            Id = id,
            Type = CoordonneesBancairesType.Defaut,
            Titulaire = "TITULAIRE TEST",
            Domiciliation = "BANQUE TEST",
            Iban = "FR7612345678901234567890185",
            Bic = "ABCDEFGHXXX",
            CreationDate = DateTimeOffset.UtcNow.AddDays(-10),
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = true,
            SuppressionDate = DateTimeOffset.UtcNow,
            SuppressionToken = Guid.NewGuid()
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<SupprimerTransactionRibCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.SupprimerTransactionRib(id);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<SupprimerTransactionRibCommand>(c => c.Id == id),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task FiltrerTransactionsRib_Should_Send_Query_With_Filtre_And_Return_List()
    {
        // Arrange
        var filtre = new TransactionRibFiltre();

        var expected = new List<TransactionRib>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Type = CoordonneesBancairesType.Defaut,
                Titulaire = "TITULAIRE 1",
                Domiciliation = "BANQUE 1",
                Iban = "FR7612345678901234567890185",
                Bic = "ABCDEFGHXXX",
                CreationDate = DateTimeOffset.UtcNow.AddDays(-2),
                ModificationDate = DateTimeOffset.UtcNow,
                EstSupprime = false
            },
            new()
            {
                Id = Guid.NewGuid(),
                Type = CoordonneesBancairesType.Defaut,
                Titulaire = "TITULAIRE 2",
                Domiciliation = "BANQUE 2",
                Iban = "FR7612345678901234567890185",
                Bic = "ABCDEFGHYYZ",
                CreationDate = DateTimeOffset.UtcNow.AddDays(-5),
                ModificationDate = DateTimeOffset.UtcNow.AddDays(-1),
                EstSupprime = false
            }
        };

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<FiltrerTransactionsRibQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        // Act
        var result = await _controller.FiltrerTransactionsRib(filtre);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeSameAs(expected);

        _mediatorMock.Verify(
            m => m.Send(
                It.Is<FiltrerTransactionsRibQuery>(q => q.Filtre == filtre),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
