using FluentValidation;

namespace Hkn.Application.CoucheCourtiers.Features.Groupements;
public class ModifierGroupementCommandValidator : AbstractValidator<ModifierGroupementCommand>
{
    public ModifierGroupementCommandValidator()
    {
        RuleFor(command => command.Groupement.Libelle)
            .NotEmpty()
            .WithMessage("Un groupement doit avoir un libellé.");

        RuleFor(command => command.Groupement.Libelle)
            .MinimumLength(3)
            .When(e => e != null)
            .WithMessage("Un email doit avoir un libellé d'au moins 3 caractères.");
    }
}
