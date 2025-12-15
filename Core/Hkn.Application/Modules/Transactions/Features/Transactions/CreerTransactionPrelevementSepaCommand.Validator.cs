using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerTransactionPrelevementSepaCommandValidator : AbstractValidator<CreerTransactionPrelevementSepaCommand>
{
    public CreerTransactionPrelevementSepaCommandValidator()
    {
        RuleFor(command => command.Montant)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Le montant doit être supérieur à 1 euro.");
    }
}