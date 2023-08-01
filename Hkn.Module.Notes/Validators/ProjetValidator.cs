using FluentValidation;
using Hkn.Application.Temporaries.Projets.Models;

namespace Hkn.Module.Notes.Validators
{
    public class ProjetValidator : AbstractValidator<Projet>
    {
        public ProjetValidator()
        {
            RuleFor(x => x.Nom)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(250);

            RuleFor(x => x.CreatedAt)
                .NotEmpty()
                .GreaterThan(DateTimeOffset.UtcNow.AddMinutes(-10))
                .LessThan(DateTimeOffset.UtcNow.AddHours(10));
        }
    }
}
