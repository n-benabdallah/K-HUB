using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class ModifierTransactionVirementCommandValidator : AbstractValidator<ModifierTransactionVirementCommand>
{
    public ModifierTransactionVirementCommandValidator()
    {
        RuleFor(command => command.Transaction.Mode)
            .Equal(Enums.TransactionMode.Virement)
            .WithMessage("Le mode de la transaction doit être virement.");

        RuleFor(command => command.Transaction.Montant)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Le montant doit être supérieur à 1 euro.");
    }
}
