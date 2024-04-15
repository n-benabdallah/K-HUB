using FluentValidation;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;
using Hkn.Application.Modules.Siren.Features;
using Hkn.Application.Common.Validators;

namespace Hkn.Application.Modules.Siren.Validators;
public class EntrepriseFermeeValidator : AbstractValidator<EntrepriseFermeeQuery>
{
    public EntrepriseFermeeValidator()
    {
        RuleFor(command => command.Siren)
            .Must(siren => siren.SirenEstValide())
            .WithMessage("Le siren entré n'est pas valide");
    }
}
