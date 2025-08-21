using FluentValidation;
using Hkn.Application.CoucheCompta.Enums;

namespace Hkn.Application.CoucheCompta.Features;

public class CreerQuittanceAssuranceCommandValidator : AbstractValidator<CreerQuittanceAssuranceCommand>
{
    public CreerQuittanceAssuranceCommandValidator()
    {
        //RuleFor(command => command.Type)
        //    .Must(type => type == QuittanceType.Assurance)
        //    .WithMessage("La quittance est de type Assurance.");
    }
}
