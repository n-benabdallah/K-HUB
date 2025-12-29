using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class ModifierTransactionVirementCommandValidatorTests
{
    private ModifierTransactionVirementCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new ModifierTransactionVirementCommandValidator();
    }

    private static TransactionVirement CreateBaseTransaction(float montant)
    {
        return new TransactionVirement
        {
            Id = Guid.NewGuid(),
            // propriétés required héritées de Transaction
            Libelle = "Transaction virement de test",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,

            // propriétés pertinentes pour ce validator
            Mode = TransactionMode.Virement,
            Montant = montant
        };
    }

    [Test]
    public void Should_Have_Error_When_Mode_Is_Not_Virement()
    {
        // Arrange
        var transaction = CreateBaseTransaction(10f);
        transaction.Mode = TransactionMode.CB; // mauvais mode

        var command = new ModifierTransactionVirementCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Transaction.Mode)
              .WithErrorMessage("Le mode de la transaction doit être virement.");
    }

    [Test]
    public void Should_Have_Error_When_Montant_Is_Less_Than_One()
    {
        // Arrange
        var transaction = CreateBaseTransaction(0.5f); // < 1

        var command = new ModifierTransactionVirementCommand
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
        var transaction = CreateBaseTransaction(10f); // >= 1, mode déjà Virement

        var command = new ModifierTransactionVirementCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
