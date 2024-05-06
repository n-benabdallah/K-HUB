using FluentValidation;
using Hkn.Application.CoucheCourtiers.Agences.Features;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.CoucheCourtiers.Agences.Validators;
public class CreerAgenceValidator : AbstractValidator<CreerAgenceCommand>
{
    public CreerAgenceValidator()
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
