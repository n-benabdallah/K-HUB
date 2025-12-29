using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class ModifierTransactionCBCommandValidatorTests
{
    private ModifierTransactionCBCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new ModifierTransactionCBCommandValidator();
    }

    private static TransactionCB CreateBaseTransaction()
    {
        return new TransactionCB
        {
            Id = Guid.NewGuid(),
            // propriétés required héritées de Transaction
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,
            Libelle = "Transaction CB de test",

            // valeurs par défaut valides pour ce validator
            Mode = TransactionMode.CB,
            Montant = 10f, // ✅ float, pas decimal
            ExpirationLienDate = DateTime.Now.AddDays(1)
        };
    }

    [Test]
    public void Should_Have_Error_When_Mode_Is_Not_CB()
    {
        // Arrange
        var transaction = CreateBaseTransaction();
        transaction.Mode = TransactionMode.Virement; // pas CB

        var command = new ModifierTransactionCBCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Transaction.Mode)
              .WithErrorMessage("Le mode de la transaction doit être CB.");
    }

    [Test]
    public void Should_Have_Error_When_Montant_Is_Less_Than_One()
    {
        // Arrange
        var transaction = CreateBaseTransaction();
        transaction.Montant = 0.5f; // ✅ float < 1

        var command = new ModifierTransactionCBCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Transaction.Montant);
    }

    [Test]
    public void Should_Have_Error_When_ExpirationLienDate_Is_In_The_Past()
    {
        // Arrange
        var transaction = CreateBaseTransaction();
        transaction.ExpirationLienDate = DateTime.Now.AddDays(-1); // passée

        var command = new ModifierTransactionCBCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Transaction.ExpirationLienDate);
    }

    [Test]
    public void Should_Not_Have_Error_When_Command_Is_Valid()
    {
        // Arrange
        var transaction = CreateBaseTransaction();
        // Mode = CB, Montant >= 1f, ExpirationLienDate future déjà mis dans CreateBaseTransaction()

        var command = new ModifierTransactionCBCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
