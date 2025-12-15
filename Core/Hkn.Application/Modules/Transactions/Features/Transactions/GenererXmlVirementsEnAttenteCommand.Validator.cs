using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class GenererXmlVirementsEnAttenteCommandValidator : AbstractValidator<GenererXmlVirementsEnAttenteCommand>
{
    public GenererXmlVirementsEnAttenteCommandValidator()
    {
        // Si une nouvelle date est fournie, elle ne doit pas être passée
        RuleFor(command => command.NewVirementDate)
            .GreaterThanOrEqualTo(DateTimeOffset.Now)
            .When(command => command.NewVirementDate != null)
            .WithMessage("La date de virement ne peut pas être passée.");

        // Si aucune nouvelle date n'est fournie, la date de début ne doit pas être passée
        RuleFor(command => command.DebutVirementDate)
            .GreaterThanOrEqualTo(DateTimeOffset.Now)
            .When(command => command.NewVirementDate == null)
            .WithMessage("Il faut fixer une nouvelle date de virement pour les transactions en attente dont la date de virement est obsolète");
    }
}
