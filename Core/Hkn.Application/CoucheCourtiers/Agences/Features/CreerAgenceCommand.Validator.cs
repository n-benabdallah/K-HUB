using FluentValidation;
using Hkn.Application.Common.Validators;
using Hkn.Application.CoucheCourtiers.Agences.Enums;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class CreerAgenceCommandValidator : AbstractValidator<CreerAgenceCommand>
{
    public CreerAgenceCommandValidator()
    {
        RuleFor(command => command.Siren)
            .Must(siren => siren != null ? siren.SirenEstValide() : true)
            .WithMessage("Le siren entré n'est pas valide");

        RuleFor(command => command.Orias)
            .Must(orias => orias != null ? orias.OriasEstValide() : true)
            .WithMessage("L'orias entré n'est pas valide");

        RuleFor(command => command.Type)
            .IsInEnum()
            .WithMessage("Ce type d'agence n'existe pas.");

        RuleFor(command => command.Statut)
            .IsInEnum()
            .WithMessage("Ce type de statut n'existe pas.");

        RuleFor(command => command.CompagnieId)
            .NotNull()
            .When(command => command.Type == AgenceType.Agent)
            .WithMessage("Un agent doit appartenir à une compagnie.");

        RuleFor(command => command.CompagnieId)
            .Null()
            .When(command => command.Type == AgenceType.Courtier)
            .WithMessage("Un courtier ne peut pas appartenir à une compagnie.");
    }
}
