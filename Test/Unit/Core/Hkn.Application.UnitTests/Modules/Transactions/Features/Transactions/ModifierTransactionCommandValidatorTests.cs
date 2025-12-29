using FluentValidation.TestHelper;
using Hkn.Application.Modules.Transactions.Features.Transactions;
using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.UnitTests.Modules.Transactions.Features.Transactions;

[TestFixture]
public class ModifierTransactionCommandValidatorTests
{
    private ModifierTransactionCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new ModifierTransactionCommandValidator();
    }

    private static TransactionCB CreateBaseTransaction(float montant)
    {
        return new TransactionCB
        {
            Id = Guid.NewGuid(),
            // propriétés required héritées de Transaction
            CreationDate = DateTime.UtcNow,
            ModificationDate = DateTime.UtcNow,
            EstSupprime = false,
            Libelle = "Transaction de test",
            // propriété testée
            Montant = montant
        };
    }

    [Test]
    public void Should_Have_Error_When_Montant_Is_Less_Than_One()
    {
        // Arrange
        var transaction = CreateBaseTransaction(0.5f); // < 1

        var command = new ModifierTransactionCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Transaction.Montant);
    }

    [Test]
    public void Should_Not_Have_Error_When_Montant_Is_Greater_Or_Equal_To_One()
    {
        // Arrange
        var transaction = CreateBaseTransaction(1f); // = 1, donc valide

        var command = new ModifierTransactionCommand
        {
            Transaction = transaction
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
