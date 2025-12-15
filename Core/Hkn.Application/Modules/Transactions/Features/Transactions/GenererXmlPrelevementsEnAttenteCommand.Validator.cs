using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class GenererXmlPrelevementsEnAttenteCommandValidator : AbstractValidator<GenererXmlPrelevementsEnAttenteCommand>
{
    public GenererXmlPrelevementsEnAttenteCommandValidator()
    {
        // Si une nouvelle date est fournie, elle ne doit pas être passée
        RuleFor(command => command.NewPrelevementDate)
            .GreaterThanOrEqualTo(DateTimeOffset.Now)
            .When(command => command.NewPrelevementDate != null)
            .WithMessage("La date de prélèvement ne peut pas être passée.");

        // Si aucune nouvelle date n'est fournie, la date de début ne doit pas être passée
        RuleFor(command => command.DebutPrelevementDate)
            .GreaterThanOrEqualTo(DateTimeOffset.Now)
            .When(command => command.NewPrelevementDate == null)
            .WithMessage("Il faut fixer une nouvelle date de prélèvement pour les transactions en attente dont la date de prélèvement est obsolète");
    }
}
