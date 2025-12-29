using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class CreerTransactionVirementCommandValidatorTests
{
    private CreerTransactionVirementCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreerTransactionVirementCommandValidator();
    }

    private CreerTransactionVirementCommand CreateValidCommand()
    {
        return new CreerTransactionVirementCommand
        {
            Statut = TransactionStatut.Attente,
            Type = TransactionType.Credit,
            Montant = 250f,
            Devise = TransactionDevise.Euro,
            Libelle = "Virement test",
            HokenRibId = Guid.NewGuid(),
            TransactionDate = DateTimeOffset.Now,
            ClientRibId = Guid.NewGuid(),
            TransfertDate = DateTimeOffset.Now.AddDays(1),
            VirementDate = DateTimeOffset.Now.AddDays(3),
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
