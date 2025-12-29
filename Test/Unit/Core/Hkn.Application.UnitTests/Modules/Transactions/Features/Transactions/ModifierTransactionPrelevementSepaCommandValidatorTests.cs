using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class ModifierTransactionPrelevementSepaCommandValidatorTests
{
    private ModifierTransactionPrelevementSepaCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new ModifierTransactionPrelevementSepaCommandValidator();
    }

    private static TransactionPrelevementSepa CreateBaseTransaction(float montant)
    {
        return new TransactionPrelevementSepa
        {
            Id = Guid.NewGuid(),
            // propriétés required héritées de Transaction
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,
            Libelle = "Transaction prélèvement SEPA de test",

            // propriétés pertinentes pour ce validator
            Mode = TransactionMode.Prelevement,
            Montant = montant
        };
    }

    [Test]
    public void Should_Have_Error_When_Mode_Is_Not_Prelevement()
    {
        // Arrange
        var transaction = CreateBaseTransaction(10f);
        transaction.Mode = TransactionMode.CB; // mauvais mode

        var command = new ModifierTransactionPrelevementSepaCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Transaction.Mode)
              .WithErrorMessage("Le mode de la transaction doit être prelevement SEPA.");
    }

    [Test]
    public void Should_Have_Error_When_Montant_Is_Less_Than_One()
    {
        // Arrange
        var transaction = CreateBaseTransaction(0.5f); // < 1

        var command = new ModifierTransactionPrelevementSepaCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Transaction.Montant);
    }

    [Test]
    public void Should_Not_Have_Error_When_Command_Is_Valid()
    {
        // Arrange
        var transaction = CreateBaseTransaction(10f); // >= 1, mode déjà Prelevement

        var command = new ModifierTransactionPrelevementSepaCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
