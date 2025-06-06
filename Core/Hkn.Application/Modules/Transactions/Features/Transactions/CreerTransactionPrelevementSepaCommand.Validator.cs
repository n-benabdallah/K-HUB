using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

class CreerTransactionPrelevementSepaCommandValidator : AbstractValidator<CreerTransactionPrelevementSepaCommand>
{
    public CreerTransactionPrelevementSepaCommandValidator()
    {
        RuleFor(command => command.Mode)
            .Equal(Enums.TransactionMode.Prelevement)
            .WithMessage("Le mode de la transaction doit être prelevement SEPA.");

        RuleFor(command => command.Montant)
            .GreaterThanOrEqualTo(100)
            .WithMessage("Le montant doit être supérieur à 1 euro.");
    }
}