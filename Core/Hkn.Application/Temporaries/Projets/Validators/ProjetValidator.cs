using FluentValidation;
using Hkn.Application.Temporaries.Projets.Models;

namespace Hkn.Application.Temporaries.Projets.Validators;

public class ProjetValidator : AbstractValidator<Projet>
{
    public ProjetValidator()
    {
        _ = RuleFor(x => x.Nom)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(250);

        _ = RuleFor(x => x.CreationDate)
            .NotEmpty()
            .GreaterThan(DateTimeOffset.UtcNow.AddMinutes(-10))
            .LessThan(DateTimeOffset.UtcNow.AddHours(10));
    }
}
