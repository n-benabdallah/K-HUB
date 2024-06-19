using FluentValidation;
using Hkn.Application.Common.Validators;
using Hkn.Application.CoucheCourtiers.Enums;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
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

        RuleFor(command => command.Agence.CompagnieId)
            .NotNull()
            .When(command => command.Agence.Type == AgenceType.Agent)
            .WithMessage("Un agent doit appartenir à une compagnie.");

        RuleFor(command => command.Agence.CompagnieId)
            .Null()
            .When(command => command.Agence.Type == AgenceType.Courtier)
            .WithMessage("Un courtier ne peut pas appartenir à une compagnie.");

        RuleFor(command => command.Agence.CreationDate)
            .NotNull()
            .WithMessage("Une agence doit avoir une date de création.");
    }
}
