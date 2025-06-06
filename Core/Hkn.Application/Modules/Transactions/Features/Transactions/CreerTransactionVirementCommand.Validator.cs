using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerTransactionVirementCommandValidator : AbstractValidator<CreerTransactionVirementCommand>
{
    public CreerTransactionVirementCommandValidator()
    {
        RuleFor(command => command.Mode)
            .Equal(Enums.TransactionMode.Virement)
            .WithMessage("Le mode de la transaction doit être virement.");

        RuleFor(command => command.Montant)
            .GreaterThanOrEqualTo(100)
            .WithMessage("Le montant doit être supérieur à 1 euro.");
    }
}

