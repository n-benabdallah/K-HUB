using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class ModifierTransactionCommandValidator : AbstractValidator<ModifierTransactionCommand>
{
    public ModifierTransactionCommandValidator()
    {
        RuleFor(command => command.Transaction.Montant)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Le montant doit être supérieur à 1 euro.");
    }
}