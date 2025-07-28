using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class ModifierTransactionPrelevementCBCommandValidator : AbstractValidator<ModifierTransactionPrelevementCBCommand>
{
    public ModifierTransactionPrelevementCBCommandValidator()
    {
        RuleFor(command => command.Transaction.Mode)
            .Equal(Enums.TransactionMode.PrelevementCB)
            .WithMessage("Le mode de la transaction doit être prelevement CB.");

        RuleFor(command => command.Transaction.Montant)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Le montant doit être supérieur à 1 euro.");
    }
}
