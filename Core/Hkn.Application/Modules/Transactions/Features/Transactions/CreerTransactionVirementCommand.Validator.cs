using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerTransactionVirementCommandValidator : AbstractValidator<CreerTransactionVirementCommand>
{
    public CreerTransactionVirementCommandValidator()
    {
        RuleFor(command => command.Montant)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Le montant doit être supérieur à 1 euro.");
    }
}

