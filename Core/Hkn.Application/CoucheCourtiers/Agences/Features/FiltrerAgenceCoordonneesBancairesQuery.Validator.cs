using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class FiltrerAgenceCoordonneesBancairesQueryValidator : AbstractValidator<FiltrerAgenceCoordonneesBancairesQuery>
{
    public FiltrerAgenceCoordonneesBancairesQueryValidator()
    {
        RuleFor(command => command.Filtre.Bic)
            .Must(bic => bic != null ? bic.BicEstValide() : true)
            .WithMessage("Le bic entré n'est pas valide");

        RuleFor(command => command.Filtre.Iban)
            .Must(iban => iban != null ? iban.IbanEstValide() : true)
            .WithMessage("L'iban entré n'est pas valide");

        RuleFor(command => command.Filtre.Type)
            .IsInEnum()
            .WithMessage("Ce type de coordonnées bancaires n'existe pas.");

        RuleFor(command => command.Filtre.DebutDate)
            .LessThan(command => command.Filtre.FinDate)
            .WithMessage("La date de début de l'intervalle doit être inférieure à la date de fin.");
    }
}
