using FluentValidation;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class CreerAgenceCommandValidator : AbstractValidator<CreerAgenceCommand>
{
    public CreerAgenceCommandValidator()
    {
        /* TODO : décommenter après avoir fini de debug
        RuleFor(command => command.Siren)
            .Must(siren => siren != null ? siren.SirenEstValide() : true)
            .WithMessage("Le siren entré n'est pas valide");

        RuleFor(command => command.Orias)
            .Must(orias => orias != null ? orias.OriasEstValide() : true)
            .WithMessage("L'orias entré n'est pas valide");
        */
    }
}
