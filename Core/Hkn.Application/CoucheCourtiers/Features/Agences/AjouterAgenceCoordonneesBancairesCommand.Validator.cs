using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;

public class AjouterAgenceCoordonneesBancairesCommandValidator : AbstractValidator<AjouterAgenceCoordonneesBancairesCommand>
{
    public AjouterAgenceCoordonneesBancairesCommandValidator()
    {
        RuleFor(command => command.Bic)
            .NotEmpty()
            .WithMessage("Le bic entré n'est pas renseigné");

        RuleFor(command => command.Bic)
            .Must(bic => bic.BicEstValide())
            .When(command => !string.IsNullOrEmpty(command.Bic))
            .WithMessage("Le bic entré n'est pas valide");

        RuleFor(command => command.Iban)
            .NotEmpty()
            .WithMessage("L'iban entré n'est pas renseigné");

        RuleFor(command => command.Iban)
            .Must(iban => iban.IbanEstValide())
            .When(command => !string.IsNullOrEmpty(command.Iban))
            .WithMessage("L'iban entré n'est pas valide");

        RuleFor(command => command.Type)
            .IsInEnum()
            .WithMessage("Ce type de coordonnées bancaires n'existe pas.");
    }
}