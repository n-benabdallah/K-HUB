using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class FiltrerAgenceCoordonneesPostalesQueryValidator : AbstractValidator<FiltrerAgenceCoordonneesPostalesQuery>
{
    public FiltrerAgenceCoordonneesPostalesQueryValidator()
    {
        RuleFor(command => command.Filtre.Type)
            .IsInEnum()
            .WithMessage("Ce type de coordonnées postales n'existe pas.");

        RuleFor(command => command.Filtre.DebutDate)
            .LessThan(command => command.Filtre.FinDate)
            .WithMessage("La date de début de l'intervalle doit être inférieure à la date de fin.");
    }
}
