using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerTransactionPrelevementCBCommandValidator : AbstractValidator<CreerTransactionPrelevementCBCommand>
{
    public CreerTransactionPrelevementCBCommandValidator()
    {
        RuleFor(command => command.Mode)
            .Equal(Enums.TransactionMode.PrelevementCB)
            .WithMessage("Le mode de la transaction doit être prelevement CB.");

        RuleFor(command => command.Montant)
            .GreaterThanOrEqualTo(100)
            .WithMessage("Le montant doit être supérieur à 1 euro.");
    }
}