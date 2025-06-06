
using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class GenererXmlPrelevementsEnAttenteCommandValidator : AbstractValidator<GenererXmlPrelevementsEnAttenteCommand>
{
    public GenererXmlPrelevementsEnAttenteCommandValidator()
    {
        RuleFor(command => command.NewPrelevementDate)
            .GreaterThanOrEqualTo(DateTimeOffset.Now)
            .WithMessage("La date de prélèvement ne peut pas être passée.");

        RuleFor(command => command.DebutPrelevementDate)
            .GreaterThanOrEqualTo(DateTimeOffset.Now)
            .When(e => e.NewPrelevementDate == null)
            .WithMessage("Il faut fixer une nouvelle date de prélèvement pour les transactions en attente dont la date de prélèvement est obsolète");
    }
}
