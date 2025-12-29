using System;
using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions
{
    [TestFixture]
    public class CreerAbonnementCommandValidatorTests
    {
        private CreerAbonnementCommandValidator _validator = null!;

        [SetUp]
        public void SetUp()
        {
            _validator = new CreerAbonnementCommandValidator();
        }

        private CreerAbonnementCommand CreateValidCommand()
        {
            return new CreerAbonnementCommand
            {
                MontantInitial = 100f,
                MontantRecurrent = 50f,
                DebutDate = DateTimeOffset.Now,
                FinDate = DateTimeOffset.Now.AddDays(10),
                Frequence = AbonnementFrequence.Mensuel, // adapte si besoin
                PrelevementJour = 15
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
        public void Should_Have_Error_When_MontantInitial_Is_Less_Than_1()
        {
            // Arrange
            var command = CreateValidCommand();
            command.MontantInitial = 0.5f;

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.MontantInitial);
        }

        [Test]
        public void Should_Have_Error_When_MontantRecurrent_Is_Less_Than_1()
        {
            // Arrange
            var command = CreateValidCommand();
            command.MontantRecurrent = 0.5f;

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.MontantRecurrent);
        }

        [Test]
        public void Should_Have_Error_When_FinDate_Is_Not_In_The_Future()
        {
            // Arrange
            var command = CreateValidCommand();
            command.FinDate = DateTimeOffset.Now.AddMinutes(-1); // clairement dans le passé

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.FinDate);
        }

        [Test]
        public void Should_Have_Error_When_PrelevementJour_Is_Less_Than_1()
        {
            // Arrange
            var command = CreateValidCommand();
            command.PrelevementJour = 0;

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.PrelevementJour);
        }

        [Test]
        public void Should_Have_Error_When_PrelevementJour_Is_Greater_Than_31()
        {
            // Arrange
            var command = CreateValidCommand();
            command.PrelevementJour = 32;

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(c => c.PrelevementJour);
        }
    }
}
