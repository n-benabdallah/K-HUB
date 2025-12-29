using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class FiltrerTransactionsVirementQueryValidatorTests
{
    private FiltrerTransactionsVirementQueryValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new FiltrerTransactionsVirementQueryValidator();
    }

    [Test]
    public void Should_Have_Error_When_Filtre_Is_Null()
    {
        // Arrange
        var query = new FiltrerTransactionsVirementQuery
        {
            Filtre = null!
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Filtre);
    }

    [Test]
    public void Should_Have_Error_When_Mode_Is_Not_Virement()
    {
        // Arrange
        var filtre = new TransactionVirementFiltre
        {
            // Mode différent de Virement
            Mode = TransactionMode.CB
        };

        var query = new FiltrerTransactionsVirementQuery
        {
            Filtre = filtre
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Filtre.Mode)
              .WithErrorMessage("Le mode de la transaction doit être Virement.");
    }

    [Test]
    public void Should_Have_Error_When_DebutTransactionDate_Is_Greater_Than_FinTransactionDate()
    {
        // Arrange
        var filtre = new TransactionVirementFiltre
        {
            Mode = TransactionMode.Virement,
            Statut = TransactionStatut.Effectue,
            Type = TransactionType.Debit,
            Devise = TransactionDevise.Euro,
            DebutTransactionDate = new DateTime(2024, 2, 2),
            FinTransactionDate = new DateTime(2024, 2, 1)
        };

        var query = new FiltrerTransactionsVirementQuery
        {
            Filtre = filtre
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Filtre.DebutTransactionDate);
    }

    [Test]
    public void Should_Have_Error_When_DebutTransfertDate_Is_Greater_Than_FinTransfertDate()
    {
        // Arrange
        var filtre = new TransactionVirementFiltre
        {
            Mode = TransactionMode.Virement,
            Statut = TransactionStatut.Effectue,
            Type = TransactionType.Debit,
            Devise = TransactionDevise.Euro,
            DebutTransfertDate = new DateTime(2024, 3, 2),
            FinTransfertDate = new DateTime(2024, 3, 1)
        };

        var query = new FiltrerTransactionsVirementQuery
        {
            Filtre = filtre
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Filtre.DebutTransfertDate);
    }

    [Test]
    public void Should_Have_Error_When_DebutVirementDate_Is_Greater_Than_FinVirementDate()
    {
        // Arrange
        var filtre = new TransactionVirementFiltre
        {
            Mode = TransactionMode.Virement,
            Statut = TransactionStatut.Effectue,
            Type = TransactionType.Debit,
            Devise = TransactionDevise.Euro,
            DebutVirementDate = new DateTime(2024, 4, 2),
            FinVirementDate = new DateTime(2024, 4, 1)
        };

        var query = new FiltrerTransactionsVirementQuery
        {
            Filtre = filtre
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Filtre.DebutVirementDate);
    }

    [Test]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        // Arrange
        var filtre = new TransactionVirementFiltre
        {
            Mode = TransactionMode.Virement,
            Statut = TransactionStatut.Effectue,
            Type = TransactionType.Credit,
            Devise = TransactionDevise.Euro,
            DebutTransactionDate = new DateTime(2024, 1, 1),
            FinTransactionDate = new DateTime(2024, 1, 31),
            DebutTransfertDate = new DateTime(2024, 2, 1),
            FinTransfertDate = new DateTime(2024, 2, 28),
            DebutVirementDate = new DateTime(2024, 3, 1),
            FinVirementDate = new DateTime(2024, 3, 31)
        };

        var query = new FiltrerTransactionsVirementQuery
        {
            Filtre = filtre
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
