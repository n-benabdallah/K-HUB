using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class GenererXmlPrelevementsEnAttenteCommandValidatorTests
{
    private GenererXmlPrelevementsEnAttenteCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new GenererXmlPrelevementsEnAttenteCommandValidator();
    }

    [Test]
    public void Should_Have_Error_When_NewPrelevementDate_Is_In_The_Past()
    {
        // Arrange
        var now = DateTimeOffset.Now;
        var command = new GenererXmlPrelevementsEnAttenteCommand
        {
            ICS = "FRICS123456",
            HokenIban = "FR7612345678900000000000000",
            DebutPrelevementDate = now.AddDays(1),
            FinPrelevementDate = now.AddDays(10),
            NewPrelevementDate = now.AddDays(-1)
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NewPrelevementDate)
              .WithErrorMessage("La date de prélèvement ne peut pas être passée.");
    }

    [Test]
    public void Should_Have_Error_When_No_NewPrelevementDate_And_DebutPrelevementDate_Is_In_The_Past()
    {
        // Arrange
        var now = DateTimeOffset.Now;
        var command = new GenererXmlPrelevementsEnAttenteCommand
        {
            ICS = "FRICS123456",
            HokenIban = "FR7612345678900000000000000",
            DebutPrelevementDate = now.AddDays(-1),
            FinPrelevementDate = now.AddDays(10),
            NewPrelevementDate = null
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DebutPrelevementDate)
              .WithErrorMessage("Il faut fixer une nouvelle date de prélèvement pour les transactions en attente dont la date de prélèvement est obsolète");
    }

    [Test]
    public void Should_Not_Have_Error_When_No_NewPrelevementDate_And_DebutPrelevementDate_Is_In_The_Future()
    {
        // Arrange
        var now = DateTimeOffset.Now;
        var command = new GenererXmlPrelevementsEnAttenteCommand
        {
            ICS = "FRICS123456",
            HokenIban = "FR7612345678900000000000000",
            DebutPrelevementDate = now.AddDays(1),
            FinPrelevementDate = now.AddDays(10),
            NewPrelevementDate = null
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Test]
    public void Should_Not_Have_Error_When_NewPrelevementDate_Is_In_The_Future_Even_If_DebutPrelevementDate_Is_In_The_Past()
    {
        // Arrange
        var now = DateTimeOffset.Now;
        var command = new GenererXmlPrelevementsEnAttenteCommand
        {
            ICS = "FRICS123456",
            HokenIban = "FR7612345678900000000000000",
            DebutPrelevementDate = now.AddDays(-10),
            FinPrelevementDate = now.AddDays(-1),
            NewPrelevementDate = now.AddDays(1)
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        // La règle sur DebutPrelevementDate ne s'applique pas car NewPrelevementDate != null
        result.ShouldNotHaveAnyValidationErrors();
    }
}
