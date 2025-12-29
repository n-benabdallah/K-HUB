using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Features.Rib;
using Hkn.Application.Modules.Transactions.Models;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Rib;

[TestFixture]
public class ModifierTransactionRibCommandValidatorTests
{
    private ModifierTransactionRibCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new ModifierTransactionRibCommandValidator();
    }

    private static TransactionRib CreateTransactionRib(string bic, string iban)
    {
        return new TransactionRib
        {
            Id = Guid.NewGuid(),
            // propriétés required héritées de Transaction (pattern vu sur TransactionCB, etc.)
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,

            // propriétés RIB
            Titulaire = "John Doe",
            Domiciliation = "BANQUE DE TEST",
            Bic = bic,
            Iban = iban,

            // On ne teste pas Type ici, valeur par défaut suffisante
            Type = default
        };
    }

    private static ModifierTransactionRibCommand CreateCommand(string bic, string iban)
    {
        return new ModifierTransactionRibCommand
        {
            TransactionRib = CreateTransactionRib(bic, iban)
        };
    }

    [Test]
    public void Should_Have_Error_When_Bic_Is_Empty()
    {
        // Arrange
        var command = CreateCommand(bic: string.Empty, iban: "FR7630006000011234567890189");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.TransactionRib.Bic)
              .WithErrorMessage("Le bic entré n'est pas renseigné");
    }

    [Test]
    public void Should_Have_Error_When_Bic_Is_Invalid()
    {
        // Arrange
        var command = CreateCommand(bic: "INVALID", iban: "FR7630006000011234567890189");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.TransactionRib.Bic)
              .WithErrorMessage("Le bic entré n'est pas valide");
    }

    [Test]
    public void Should_Have_Error_When_Iban_Is_Empty()
    {
        // Arrange
        var command = CreateCommand(bic: "BNPAFRPPXXX", iban: string.Empty);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.TransactionRib.Iban)
              .WithErrorMessage("L'iban entré n'est pas renseigné");
    }

    [Test]
    public void Should_Have_Error_When_Iban_Is_Invalid()
    {
        // Arrange
        var command = CreateCommand(bic: "BNPAFRPPXXX", iban: "123456");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.TransactionRib.Iban)
              .WithErrorMessage("L'iban entré n'est pas valide");
    }

    [Test]
    public void Should_Not_Have_Error_For_Bic_And_Iban_When_Values_Are_Valid()
    {
        // Arrange
        var command = CreateCommand(
            bic: "BNPAFRPPXXX",                    // BIC réaliste
            iban: "FR7630006000011234567890189"   // IBAN FR réaliste
        );

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        // On vérifie uniquement BIC / IBAN pour éviter d'être lié à la valeur exacte de Type
        result.ShouldNotHaveValidationErrorFor(x => x.TransactionRib.Bic);
        result.ShouldNotHaveValidationErrorFor(x => x.TransactionRib.Iban);
    }
}
