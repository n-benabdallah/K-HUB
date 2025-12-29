using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class CreerTransactionPrelevementSepaCommandValidatorTests
{
    private CreerTransactionPrelevementSepaCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreerTransactionPrelevementSepaCommandValidator();
    }

    private CreerTransactionPrelevementSepaCommand CreateValidCommand()
    {
        return new CreerTransactionPrelevementSepaCommand
        {
            Statut = TransactionStatut.Attente,
            Type = TransactionType.Credit,
            Montant = 200f,
            Devise = TransactionDevise.Euro,
            Libelle = "Prélèvement SEPA test",
            HokenRibId = Guid.NewGuid(),
            TransactionDate = DateTimeOffset.Now,
            MandatId = Guid.NewGuid(),
            TransfertDate = DateTimeOffset.Now.AddDays(1),
            PrelevementDate = DateTimeOffset.Now.AddDays(7),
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
}
