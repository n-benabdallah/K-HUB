using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class CreerAbonnementCommandValidator : AbstractValidator<CreerAbonnementCommand>
{
    public CreerAbonnementCommandValidator()
    {
        RuleFor(command => command.MontantInitial)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Le montant doit être supérieur à 1 euro.");

        RuleFor(command => command.MontantRecurrent)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Le montant doit être supérieur à 1 euro.");

        RuleFor(command => command.FinDate)
            .GreaterThan(DateTime.Now)
            .WithMessage("La date de fin doit être postérieure à " + DateTime.Now);

        RuleFor(command => command.PrelevementJour)
            .InclusiveBetween(1, 31)
            .WithMessage("Le jour du prélèvement doit être entre 1 et 31.");
    }
}