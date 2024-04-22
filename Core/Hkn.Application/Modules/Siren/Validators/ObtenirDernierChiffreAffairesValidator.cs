using FluentValidation;
using Hkn.Application.Common.Validators;
using Hkn.Application.Modules.Siren.Features;

namespace Hkn.Application.Modules.Siren.Validators;
public class ObtenirDernierChiffreAffairesValidator : AbstractValidator<ObtenirDernierChiffreAffairesQuery>
{
    public ObtenirDernierChiffreAffairesValidator()
    {
        RuleFor(command => command.Siren)
            .Must(siren => siren.SirenEstValide())
            .WithMessage("Le siren entré n'est pas valide");
    }
}
