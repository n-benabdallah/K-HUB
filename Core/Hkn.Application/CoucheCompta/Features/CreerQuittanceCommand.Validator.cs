using FluentValidation;
using Hkn.Application.CoucheCompta.Enums;

namespace Hkn.Application.CoucheCompta.Features;

public class CreerQuittanceCommandValidator : AbstractValidator<CreerQuittanceCommand>
{
    public CreerQuittanceCommandValidator()
    {
        RuleFor(command => command.Type)
            .Must(type => type != QuittanceType.Assurance)
            .WithMessage("Une quittance simple ne peut pas être de type Assurance.");
    }
}