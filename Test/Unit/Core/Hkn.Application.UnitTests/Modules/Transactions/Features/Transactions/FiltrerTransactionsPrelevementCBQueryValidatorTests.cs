using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class FiltrerTransactionsPrelevementCBQueryValidatorTests
{
    private FiltrerTransactionsPrelevementCBQueryValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new FiltrerTransactionsPrelevementCBQueryValidator();
    }

    [Test]
    public void Should_Have_Error_When_Filtre_Is_Null()
    {
        // Arrange
        var query = new FiltrerTransactionsPrelevementCBQuery
        {
            Filtre = null! // on force le cas pathologique
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Filtre);
    }

    [Test]
    public void Should_Have_Error_When_Mode_Is_Not_PrelevementCB()
    {
        // Arrange
        var filtre = new TransactionPrelevementCBFiltre
        {
            // Mode différent de PrelevementCB
            Mode = TransactionMode.CB
        };

        var query = new FiltrerTransactionsPrelevementCBQuery
        {
            Filtre = filtre
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Filtre.Mode)
              .WithErrorMessage("Le mode de la transaction doit être PrelevementCB.");
    }

    [Test]
    public void Should_Have_Error_When_DebutTransactionDate_Is_Greater_Than_FinTransactionDate()
    {
        // Arrange
        var filtre = new TransactionPrelevementCBFiltre
        {
            Mode = TransactionMode.PrelevementCB,
            DebutTransactionDate = new DateTime(2024, 2, 2),
            FinTransactionDate = new DateTime(2024, 2, 1)
        };

        var query = new FiltrerTransactionsPrelevementCBQuery
        {
            Filtre = filtre
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Filtre.DebutTransactionDate);
    }

    [Test]
    public void Should_Have_Error_When_DebutPrelevementDate_Is_Greater_Than_FinPrelevementDate()
    {
        // Arrange
        var filtre = new TransactionPrelevementCBFiltre
        {
            Mode = TransactionMode.PrelevementCB,
            DebutPrelevementDate = new DateTime(2024, 3, 2),
            FinPrelevementDate = new DateTime(2024, 3, 1)
        };

        var query = new FiltrerTransactionsPrelevementCBQuery
        {
            Filtre = filtre
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Filtre.DebutPrelevementDate);
    }

    [Test]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        // Arrange
        var filtre = new TransactionPrelevementCBFiltre
        {
            Mode = TransactionMode.PrelevementCB,
            Statut = TransactionStatut.Effectue,   
            Type = TransactionType.Credit,  
            Devise = TransactionDevise.Euro,       
            DebutTransactionDate = new DateTime(2024, 1, 1),
            FinTransactionDate = new DateTime(2024, 1, 31),
            DebutPrelevementDate = new DateTime(2024, 2, 1),
            FinPrelevementDate = new DateTime(2024, 2, 28)
        };

        var query = new FiltrerTransactionsPrelevementCBQuery
        {
            Filtre = filtre
        };

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
