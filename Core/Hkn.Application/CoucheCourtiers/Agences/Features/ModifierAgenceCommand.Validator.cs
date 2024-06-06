using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class ModifierAgenceCommandValidator : AbstractValidator<ModifierAgenceCommand>
{
    public ModifierAgenceCommandValidator()
    {
        RuleFor(command => command.Agence.Siren)
            .Must(siren => siren != null ? siren.SirenEstValide() : true)
            .WithMessage("Le siren entré n'est pas valide");

        RuleFor(command => command.Agence.Orias)
            .Must(orias => orias != null ? orias.OriasEstValide() : true)
            .WithMessage("L'orias entré n'est pas valide");

        RuleFor(command => command.Agence.Type)
            .IsInEnum()
            .WithMessage("Ce type d'agence 'n'existe pas.");

        RuleFor(command => command.Agence.Statut)
            .IsInEnum()
            .WithMessage("Ce type de statut 'n'existe pas.");
    }
}
