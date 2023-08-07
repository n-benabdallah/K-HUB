using FluentValidation;
using Hkn.Application.Temporaries.Projets.Models;

namespace Hkn.Application.Temporaries.Users.Validators;

public class UserValidator : AbstractValidator<User>
{
    public UserValidator()
    {
        _ = RuleFor(x => x.Id)
            .NotEmpty();

        _ = RuleFor(x => x.Email)
            .NotEmpty()
            .MinimumLength(5)
            .MaximumLength(320)
            .EmailAddress();

        _ = RuleFor(x => x.Prenom)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(255);

        _ = RuleFor(x => x.Nom)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(255);
    }
}
