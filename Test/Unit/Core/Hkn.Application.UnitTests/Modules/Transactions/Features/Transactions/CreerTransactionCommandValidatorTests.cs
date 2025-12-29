using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class CreerTransactionCommandValidatorTests
{
    private CreerTransactionCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreerTransactionCommandValidator();
    }

    private CreerTransactionCommand CreateValidCommand()
    {
        return new CreerTransactionCommand
        {
            Statut = TransactionStatut.Attente,
            Type = TransactionType.Credit,
            Mode = TransactionMode.CB,
            Montant = 100f,
            Devise = TransactionDevise.Euro,
            Libelle = "Création de transaction test",
            HokenRibId = Guid.NewGuid(),
            TransactionDate = DateTimeOffset.Now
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
}
