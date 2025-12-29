using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class GenererXmlVirementsEnAttenteCommandValidatorTests
{
    private GenererXmlVirementsEnAttenteCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new GenererXmlVirementsEnAttenteCommandValidator();
    }

    [Test]
    public void Should_Have_Error_When_NewVirementDate_Is_In_The_Past()
    {
        // Arrange
        var now = DateTimeOffset.Now;
        var command = new GenererXmlVirementsEnAttenteCommand
        {
            DebutVirementDate = now.AddDays(1),
            FinVirementDate = now.AddDays(10),
            NewVirementDate = now.AddDays(-1)
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.NewVirementDate)
              .WithErrorMessage("La date de virement ne peut pas être passée.");
    }

    [Test]
    public void Should_Have_Error_When_No_NewVirementDate_And_DebutVirementDate_Is_In_The_Past()
    {
        // Arrange
        var now = DateTimeOffset.Now;
        var command = new GenererXmlVirementsEnAttenteCommand
        {
            DebutVirementDate = now.AddDays(-1),
            FinVirementDate = now.AddDays(10),
            NewVirementDate = null
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DebutVirementDate)
              .WithErrorMessage("Il faut fixer une nouvelle date de virement pour les transactions en attente dont la date de virement est obsolète");
    }

    [Test]
    public void Should_Not_Have_Error_When_No_NewVirementDate_And_DebutVirementDate_Is_In_The_Future()
    {
        // Arrange
        var now = DateTimeOffset.Now;
        var command = new GenererXmlVirementsEnAttenteCommand
        {
            DebutVirementDate = now.AddDays(1),
            FinVirementDate = now.AddDays(10),
            NewVirementDate = null
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Test]
    public void Should_Not_Have_Error_When_NewVirementDate_Is_In_The_Future_Even_If_DebutVirementDate_Is_In_The_Past()
    {
        // Arrange
        var now = DateTimeOffset.Now;
        var command = new GenererXmlVirementsEnAttenteCommand
        {
            DebutVirementDate = now.AddDays(-10),
            FinVirementDate = now.AddDays(-1),
            NewVirementDate = now.AddDays(1)
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        // La règle sur DebutVirementDate ne s'applique pas car NewVirementDate != null
        result.ShouldNotHaveAnyValidationErrors();
    }
}
