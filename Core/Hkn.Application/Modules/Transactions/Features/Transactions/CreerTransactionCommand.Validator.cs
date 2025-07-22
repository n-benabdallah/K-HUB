using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerTransactionCommandValidator : AbstractValidator<CreerTransactionCommand>
{
    public CreerTransactionCommandValidator()
    {
        RuleFor(command => command.Montant)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Le montant doit être supérieur à 1 euro.");
    }
}