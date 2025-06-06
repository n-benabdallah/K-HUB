using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerTransactionCBCommandValidator : AbstractValidator<CreerTransactionCBCommand>
{
    public CreerTransactionCBCommandValidator()
    {
        RuleFor(command => command.Mode)
            .Equal(Enums.TransactionMode.CB)
            .WithMessage("Le mode de la transaction doit être CB.");

        RuleFor(command => command.Montant)
            .GreaterThanOrEqualTo(100)
            .WithMessage("Le montant doit être supérieur à 1 euro.");

        RuleFor(command => command.ExpirationLienDate)
            .GreaterThan(DateTime.Now)
            .WithMessage("La date d'expiration doit être postérieure à " + DateTime.Now);
    }
}
