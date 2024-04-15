using FluentValidation;
using Hkn.Application.Common.Validators;
using Hkn.Application.Modules.Siren.Features;

namespace Hkn.Application.Modules.Siren.Validators;
public class ObtenirChiffreAffairesValidator : AbstractValidator<ObtenirDernierChiffreAffairesQuery>
{
    public ObtenirChiffreAffairesValidator()
    {
        RuleFor(command => command.Siren)
            .Must(siren => siren.SirenEstValide())
            .WithMessage("Le siren entré n'est pas valide");
    }
}
