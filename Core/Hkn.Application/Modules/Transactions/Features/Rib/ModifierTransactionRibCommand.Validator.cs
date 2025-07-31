using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.Modules.Transactions.Features.Rib;

public class ModifierTransactionRibCommandValidator : AbstractValidator<ModifierTransactionRibCommand>
{
    public ModifierTransactionRibCommandValidator()
    {
        RuleFor(command => command.TransactionRib.Bic)
            .NotEmpty()
            .WithMessage("Le bic entré n'est pas renseigné");

        RuleFor(command => command.TransactionRib.Bic)
            .Must(bic => bic.BicEstValide())
            .When(command => !string.IsNullOrEmpty(command.TransactionRib.Bic))
            .WithMessage("Le bic entré n'est pas valide");

        RuleFor(command => command.TransactionRib.Iban)
            .NotEmpty()
            .WithMessage("L'iban entré n'est pas renseigné");

        RuleFor(command => command.TransactionRib.Iban)
            .Must(iban => iban.IbanEstValide())
            .When(command => !string.IsNullOrEmpty(command.TransactionRib.Iban))
            .WithMessage("L'iban entré n'est pas valide");

        RuleFor(command => command.TransactionRib.Type)
            .IsInEnum()
            .WithMessage("Ce type de coordonnées bancaires n'existe pas.");
    }
}
