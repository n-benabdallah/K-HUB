using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerTransactionCBCommandValidator : AbstractValidator<CreerTransactionCBCommand>
{
    public CreerTransactionCBCommandValidator()
    {
        RuleFor(command => command.Montant)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Le montant doit être supérieur à 1 euro.");

        RuleFor(command => command.ExpirationLienDate)
            .GreaterThan(DateTime.Now)
            .WithMessage("La date d'expiration doit être postérieure à " + DateTime.Now);
    }
}