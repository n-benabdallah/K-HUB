using FluentValidation;
using Hkn.Module.Notes.Models;

namespace Hkn.Module.Notes.Validators
{
    public class NoteValidator : AbstractValidator<Note>
    {
        public NoteValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.Statut)
                .IsInEnum();

            RuleFor(x => x.Severity)
                .IsInEnum();

            RuleFor(x => x.AccessLevel)
                .IsInEnum();

            RuleFor(x => x.Related)
                .NotEmpty();

            RuleFor(x => x.Category)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(20);

            RuleFor(x => x.Text)
                .NotEmpty();

            RuleFor(x => x.CreatedById)
                .NotEmpty();

            RuleFor(x => x.CreatedAt)
                .NotEmpty()
                .GreaterThan(DateTimeOffset.UtcNow.AddMinutes(-10))
                .LessThan(DateTimeOffset.UtcNow.AddHours(10));
        }
    }
}
