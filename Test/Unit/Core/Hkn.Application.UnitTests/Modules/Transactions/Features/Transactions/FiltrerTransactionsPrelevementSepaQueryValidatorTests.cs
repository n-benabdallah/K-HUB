using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions
{
    [TestFixture]
    public class FiltrerTransactionsPrelevementSepaQueryValidatorTests
    {
        private FiltrerTransactionsPrelevementSepaQueryValidator _validator = null!;

        [SetUp]
        public void SetUp()
        {
            _validator = new FiltrerTransactionsPrelevementSepaQueryValidator();
        }

        [Test]
        public void Should_Have_Error_When_Filtre_Is_Null()
        {
            // Arrange
            var query = new FiltrerTransactionsPrelevementSepaQuery
            {
                Filtre = null!
            };

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Filtre);
        }

        [Test]
        public void Should_Have_Error_When_Mode_Is_Not_Prelevement()
        {
            // Arrange
            var filtre = new TransactionPrelevementSepaFiltre
            {
                // Mode différent de Prelevement
                Mode = TransactionMode.CB
            };

            var query = new FiltrerTransactionsPrelevementSepaQuery
            {
                Filtre = filtre
            };

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Filtre.Mode)
                  .WithErrorMessage("Le mode de la transaction doit être PrelevementSepa.");
        }

        [Test]
        public void Should_Have_Error_When_DebutTransactionDate_Is_Greater_Than_FinTransactionDate()
        {
            // Arrange
            var filtre = new TransactionPrelevementSepaFiltre
            {
                Mode = TransactionMode.Prelevement,
                DebutTransactionDate = new DateTime(2024, 2, 2),
                FinTransactionDate = new DateTime(2024, 2, 1)
            };

            var query = new FiltrerTransactionsPrelevementSepaQuery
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
            var filtre = new TransactionPrelevementSepaFiltre
            {
                Mode = TransactionMode.Prelevement,
                DebutTransfertDate = new DateTime(2024, 3, 2),
                FinTransfertDate = new DateTime(2024, 3, 1)
            };

            var query = new FiltrerTransactionsPrelevementSepaQuery
            {
                Filtre = filtre
            };

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Filtre.DebutTransfertDate);
        }

        [Test]
        public void Should_Have_Error_When_DebutPrelevementDate_Is_Greater_Than_FinPrelevementDate()
        {
            // Arrange
            var filtre = new TransactionPrelevementSepaFiltre
            {
                Mode = TransactionMode.Prelevement,
                DebutPrelevementDate = new DateTime(2024, 4, 2),
                FinPrelevementDate = new DateTime(2024, 4, 1)
            };

            var query = new FiltrerTransactionsPrelevementSepaQuery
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
            var filtre = new TransactionPrelevementSepaFiltre
            {
                Mode = TransactionMode.Prelevement,
                Statut = TransactionStatut.Effectue,
                Type = TransactionType.Debit,
                Devise = TransactionDevise.Euro,
                DebutTransactionDate = new DateTime(2024, 1, 1),
                FinTransactionDate = new DateTime(2024, 1, 31),
                DebutTransfertDate = new DateTime(2024, 2, 1),
                FinTransfertDate = new DateTime(2024, 2, 28),
                DebutPrelevementDate = new DateTime(2024, 3, 1),
                FinPrelevementDate = new DateTime(2024, 3, 31)
            };

            var query = new FiltrerTransactionsPrelevementSepaQuery
            {
                Filtre = filtre
            };

            // Act
            var result = _validator.TestValidate(query);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
