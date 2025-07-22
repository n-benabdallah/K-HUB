using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class ModifierTransactionPrelevementSepaCommandValidator : AbstractValidator<ModifierTransactionPrelevementSepaCommand>
{
    public ModifierTransactionPrelevementSepaCommandValidator()
    {
        RuleFor(command => command.Transaction.Mode)
            .Equal(Enums.TransactionMode.Prelevement)
            .WithMessage("Le mode de la transaction doit être prelevement SEPA.");

        RuleFor(command => command.Transaction.Montant)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Le montant doit être supérieur à 1 euro.");
    }
}
