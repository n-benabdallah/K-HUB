using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class FiltrerTransactionsQueryValidatorTests
{
    private FiltrerTransactionsQueryValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new FiltrerTransactionsQueryValidator();
    }

    [Test]
    public void Should_Have_Error_When_Filtre_Is_Null()
    {
        // Arrange
        var query = new FiltrerTransactionsQuery
        {
            Filtre = null!
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Filtre);
    }

    [Test]
    public void Should_Have_Error_When_DebutTransactionDate_Is_Greater_Than_FinTransactionDate()
    {
        // Arrange
        var filtre = new TransactionFiltre
        {
            Statut = TransactionStatut.Effectue,
            Type = TransactionType.Debit,
            Mode = TransactionMode.CB,
            Devise = TransactionDevise.Euro,
            DebutTransactionDate = new DateTime(2024, 2, 2),
            FinTransactionDate = new DateTime(2024, 2, 1)
        };

        var query = new FiltrerTransactionsQuery
        {
            Filtre = filtre
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Filtre.DebutTransactionDate);
    }

    [Test]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        // Arrange
        var filtre = new TransactionFiltre
        {
            Statut = TransactionStatut.Effectue,
            Type = TransactionType.Credit,
            Mode = TransactionMode.CB,
            Devise = TransactionDevise.Euro,
            DebutTransactionDate = new DateTime(2024, 1, 1),
            FinTransactionDate = new DateTime(2024, 1, 31)
        };

        var query = new FiltrerTransactionsQuery
        {
            Filtre = filtre
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
