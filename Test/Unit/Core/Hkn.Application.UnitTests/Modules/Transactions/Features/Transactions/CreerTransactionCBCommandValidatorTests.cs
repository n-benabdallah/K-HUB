using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class CreerTransactionCBCommandValidatorTests
{
    private CreerTransactionCBCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreerTransactionCBCommandValidator();
    }

    private CreerTransactionCBCommand CreateValidCommand()
    {
        return new CreerTransactionCBCommand
        {
            Statut = TransactionStatut.Attente,
            Type = TransactionType.Credit,
            Montant = 100f,
            Devise = TransactionDevise.Euro,
            Libelle = "Paiement CB dossier X",
            HokenRibId = Guid.NewGuid(),
            TransactionDate = DateTimeOffset.Now,
            ExpirationLienDate = DateTimeOffset.Now.AddDays(1),
            DossierId = Guid.NewGuid()
        };
    }

    [Test]
    public void Should_Pass_Validation_When_Command_Is_Valid()
    {
        // Arrange
        var command = CreateValidCommand();

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Test]
    public void Should_Have_Error_When_Montant_Is_Less_Than_1()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Montant = 0.5f;

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Montant);
    }

    [Test]
    public void Should_Have_Error_When_ExpirationLienDate_Is_Not_In_The_Future()
    {
        // Arrange
        var command = CreateValidCommand();
        command.ExpirationLienDate = DateTimeOffset.Now.AddMinutes(-1); // clairement ≤ now

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.ExpirationLienDate);
    }
}
