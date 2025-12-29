using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class ModifierTransactionPrelevementCBCommandValidatorTests
{
    private ModifierTransactionPrelevementCBCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new ModifierTransactionPrelevementCBCommandValidator();
    }

    private static TransactionPrelevementCB CreateBaseTransaction(float montant)
    {
        return new TransactionPrelevementCB
        {
            Id = Guid.NewGuid(),
            // propriétés required héritées de Transaction
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,
            Libelle = "Transaction prélèvement CB de test",

            // propriétés pertinentes pour ce validator
            Mode = TransactionMode.PrelevementCB,
            Montant = montant
        };
    }

    [Test]
    public void Should_Have_Error_When_Mode_Is_Not_PrelevementCB()
    {
        // Arrange
        var transaction = CreateBaseTransaction(10f);
        transaction.Mode = TransactionMode.CB; // mauvais mode

        var command = new ModifierTransactionPrelevementCBCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Transaction.Mode)
              .WithErrorMessage("Le mode de la transaction doit être prelevement CB.");
    }

    [Test]
    public void Should_Have_Error_When_Montant_Is_Less_Than_One()
    {
        // Arrange
        var transaction = CreateBaseTransaction(0.5f); // < 1

        var command = new ModifierTransactionPrelevementCBCommand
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
        var transaction = CreateBaseTransaction(10f); // >= 1, mode déjà PrelevementCB

        var command = new ModifierTransactionPrelevementCBCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
