using FluentValidation;
using Hkn.Application.Temporaries.Projets.Models;

namespace Hkn.Module.Notes.Validators
{
    public class UserValidator : AbstractValidator<User>
    {
        public UserValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.Email)
                .NotEmpty()
                .MinimumLength(5)
                .MaximumLength(320)
                .EmailAddress();

            RuleFor(x => x.Prenom)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(255);

            RuleFor(x => x.Nom)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(255);
        }
    }
}
