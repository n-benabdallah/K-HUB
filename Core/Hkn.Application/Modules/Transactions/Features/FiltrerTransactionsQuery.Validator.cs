using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features;

public class FiltrerTransactionsQueryValidator : AbstractValidator<FiltrerTransactionsQuery>
{
    public FiltrerTransactionsQueryValidator()
    {
        RuleFor(command => command.Filtre.Statut)
            .IsInEnum()
            .WithMessage("Ce statut n'existe pas.");

        RuleFor(command => command.Filtre.Type)
            .IsInEnum()
            .WithMessage("Ce type n'existe pas.");

        RuleFor(command => command.Filtre.Mode)
            .IsInEnum()
            .WithMessage("Ce mode n'existe pas.");

        RuleFor(command => command.Filtre.Devise)
            .IsInEnum()
            .WithMessage("Cette devise n'existe pas.");

        RuleFor(command => command.Filtre.DateTransactionDebut)
            .LessThan(command => command.Filtre.DateTransactionFin)
            .When(command => command.Filtre.DateTransactionDebut != null && command.Filtre.DateTransactionFin != null)
            .WithMessage("L'intervalle de début de la date de transaction doit être inférieur à celui de fin.");
    }
}
