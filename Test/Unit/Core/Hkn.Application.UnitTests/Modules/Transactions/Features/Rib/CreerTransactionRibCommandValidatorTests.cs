using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Features.Rib;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Rib;

[TestFixture]
public class CreerTransactionRibCommandValidatorTests
{
    private CreerTransactionRibCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreerTransactionRibCommandValidator();
    }

    private static CreerTransactionRibCommand CreateBaseCommand(
        string bic = "BNPAFRPPXXX",
        string iban = "FR7630006000011234567890189")
    {
        return new CreerTransactionRibCommand
        {
            // On ne dépend pas d'une valeur précise de l'enum ici
            Type = default, // value 0 de l'enum, peu importe pour ces tests
            Titulaire = "John Doe",
            Domiciliation = "BANQUE DE TEST",
            Bic = bic,
            Iban = iban
        };
    }

    [Test]
    public void Should_Have_Error_When_Bic_Is_Empty()
    {
        // Arrange
        var command = CreateBaseCommand(bic: string.Empty);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Bic)
              .WithErrorMessage("Le bic entré n'est pas renseigné");
    }

    [Test]
    public void Should_Have_Error_When_Bic_Is_Invalid()
    {
        // Arrange
        var command = CreateBaseCommand(bic: "INVALID");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Bic)
              .WithErrorMessage("Le bic entré n'est pas valide");
    }

    [Test]
    public void Should_Have_Error_When_Iban_Is_Empty()
    {
        // Arrange
        var command = CreateBaseCommand(iban: string.Empty);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Iban)
              .WithErrorMessage("L'iban entré n'est pas renseigné");
    }

    [Test]
    public void Should_Have_Error_When_Iban_Is_Invalid()
    {
        // Arrange
        var command = CreateBaseCommand(iban: "123456");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Iban)
              .WithErrorMessage("L'iban entré n'est pas valide");
    }

    [Test]
    public void Should_Not_Have_Error_For_Bic_And_Iban_When_Values_Are_Valid()
    {
        // Arrange
        var command = CreateBaseCommand(
            bic: "BNPAFRPPXXX",                       // BIC réaliste
            iban: "FR7630006000011234567890189"       // IBAN FR réaliste
        );

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        // On vérifie seulement BIC / IBAN : on ne s'occupe pas de Type ici
        result.ShouldNotHaveValidationErrorFor(x => x.Bic);
        result.ShouldNotHaveValidationErrorFor(x => x.Iban);
    }
}
