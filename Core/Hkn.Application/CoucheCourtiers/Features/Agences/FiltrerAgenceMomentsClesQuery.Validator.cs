using FluentValidation;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class FiltrerAgenceMomentsClesQueryValidator : AbstractValidator<FiltrerAgenceMomentsClesQuery>
{
    public FiltrerAgenceMomentsClesQueryValidator()
    {
        RuleFor(command => command.Filtre.Moment)
            .IsInEnum()
            .WithMessage("Ce type de moments clés n'existe pas.");

        RuleFor(command => command.Filtre.DebutDate)
            .LessThan(command => command.Filtre.FinDate)
            .WithMessage("La date de début de l'intervalle doit être inférieure à la date de fin.");
    }
}
