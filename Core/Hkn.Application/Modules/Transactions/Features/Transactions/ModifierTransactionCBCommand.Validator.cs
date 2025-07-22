using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class ModifierTransactionCBCommandValidator : AbstractValidator<ModifierTransactionCBCommand>
{
    public ModifierTransactionCBCommandValidator()
    {
        RuleFor(command => command.Transaction.Mode)
            .Equal(Enums.TransactionMode.CB)
            .WithMessage("Le mode de la transaction doit être CB.");

        RuleFor(command => command.Transaction.Montant)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Le montant doit être supérieur à 1 euro.");

        RuleFor(command => command.Transaction.ExpirationLienDate)
            .GreaterThan(DateTime.Now)
            .WithMessage("La date d'expiration doit être postérieure à " + DateTime.Now);
    }
}