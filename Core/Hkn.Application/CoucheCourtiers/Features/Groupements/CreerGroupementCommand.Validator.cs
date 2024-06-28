using FluentValidation;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class CreerGroupementCommandValidator : AbstractValidator<CreerGroupementCommand>
{
    public CreerGroupementCommandValidator()
    {
        RuleFor(command => command.Libelle)
            .NotEmpty()
            .WithMessage("Un groupement doit avoir un libellé.");

        RuleFor(command => command.Libelle)
            .MinimumLength(3)
            .When(e => e != null)
            .WithMessage("Un email doit avoir un libellé d'au moins 3 caractères.");
    }
}
