using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class GenererXmlVirementsEnAttenteCommandValidator : AbstractValidator<GenererXmlVirementsEnAttenteCommand>
{
    public GenererXmlVirementsEnAttenteCommandValidator()
    {
        RuleFor(command => command.NewVirementDate)
            .GreaterThanOrEqualTo(DateTimeOffset.Now)
            .WithMessage("La date de virement ne peut pas être passée.");

        RuleFor(command => command.DebutVirementDate)
            .GreaterThanOrEqualTo(DateTimeOffset.Now)
            .When(e => e.NewVirementDate == null)
            .WithMessage("Il faut fixer une nouvelle date de virement pour les transactions en attente dont la date de virement est obsolète");
    }
}
