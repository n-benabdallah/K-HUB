using FluentValidation;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Modules.Notes.Validators;

public class NoteValidator : AbstractValidator<Note>
{
    public NoteValidator()
    {
        _ = RuleFor(x => x.Statut)
            .IsInEnum();

        _ = RuleFor(x => x.Criticite)
            .IsInEnum();

        _ = RuleFor(x => x.Visibilite)
            .IsInEnum();

        _ = RuleFor(x => x.Related)
            .NotEmpty();

        _ = RuleFor(x => x.Commentaire)
            .NotEmpty();

        _ = RuleFor(x => x.CreationDate)
            .NotEmpty()
            .GreaterThan(DateTimeOffset.UtcNow.AddMinutes(-10))
            .LessThan(DateTimeOffset.UtcNow.AddHours(10));
    }
}
