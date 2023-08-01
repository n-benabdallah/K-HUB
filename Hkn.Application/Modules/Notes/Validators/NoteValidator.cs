using FluentValidation;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.Modules.Notes.Validators;

public class NoteValidator : AbstractValidator<Note>
{
    public NoteValidator()
    {
        _ = RuleFor(x => x.Statut)
            .IsInEnum();

        _ = RuleFor(x => x.Severity)
            .IsInEnum();

        _ = RuleFor(x => x.AccessLevel)
            .IsInEnum();

        _ = RuleFor(x => x.Related)
            .NotEmpty();

        _ = RuleFor(x => x.Category)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(20);

        _ = RuleFor(x => x.Text)
            .NotEmpty();

        _ = RuleFor(x => x.CreatedById)
            .NotEmpty();

        _ = RuleFor(x => x.CreatedAt)
            .NotEmpty()
            .GreaterThan(DateTimeOffset.UtcNow.AddMinutes(-10))
            .LessThan(DateTimeOffset.UtcNow.AddHours(10));
    }
}
