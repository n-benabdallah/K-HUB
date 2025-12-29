using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class FiltrerTransactionsCBQueryValidatorTests
{
    private FiltrerTransactionsCBQueryValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new FiltrerTransactionsCBQueryValidator();
    }

    private FiltrerTransactionsCBQuery CreateValidQuery()
    {
        return new FiltrerTransactionsCBQuery
        {
            Filtre = new TransactionCBFiltre
            {
                // valeurs "propres" pour toutes les règles
                Mode = TransactionMode.CB,
                Statut = TransactionStatut.Attente,
                Type = TransactionType.Credit,
                Devise = TransactionDevise.Euro,
                DebutTransactionDate = null,
                FinTransactionDate = null,
                DebutExpirationDate = null,
                FinExpirationDate = null
                // si TransactionCBFiltre a d'autres required,
                // ajoute-les ici avec des valeurs simples
            }
        };
    }

    [Test]
    public void Should_Pass_Validation_When_Query_Is_Valid()
    {
        // Arrange
        var query = CreateValidQuery();

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Test]
    public void Should_Have_Error_When_Filtre_Is_Null()
    {
        // Arrange
        var query = CreateValidQuery();
        query.Filtre = null!;

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(q => q.Filtre);
    }

    [Test]
    public void Should_Have_Error_When_Mode_Is_Not_CB()
    {
        // Arrange
        var query = CreateValidQuery();
        query.Filtre.Mode = TransactionMode.Virement;

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(q => q.Filtre.Mode);
    }

    [Test]
    public void Should_Have_Error_When_Statut_Is_Invalid_Enum()
    {
        // Arrange
        var query = CreateValidQuery();
        query.Filtre.Statut = (TransactionStatut)999; // valeur hors enum

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(q => q.Filtre.Statut);
    }

    [Test]
    public void Should_Have_Error_When_DebutTransactionDate_Is_Greater_Than_Fin()
    {
        // Arrange
        var query = CreateValidQuery();
        query.Filtre.DebutTransactionDate = DateTimeOffset.Now.AddDays(1);
        query.Filtre.FinTransactionDate = DateTimeOffset.Now;

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(q => q.Filtre.DebutTransactionDate);
    }

    [Test]
    public void Should_Have_Error_When_DebutExpirationDate_Is_Greater_Than_Fin()
    {
        // Arrange
        var query = CreateValidQuery();
        query.Filtre.DebutExpirationDate = DateTimeOffset.Now.AddDays(1);
        query.Filtre.FinExpirationDate = DateTimeOffset.Now;

        // Act
        var result = _validator.TestValidate(query);

        // Assert
        result.ShouldHaveValidationErrorFor(q => q.Filtre.DebutExpirationDate);
    }
}
