using FluentValidation;
using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Features;

public class FiltrerTransactionsPrelevementSepaQueryValidator : AbstractValidator<FiltrerTransactionsPrelevementSepaQuery>
{
    public FiltrerTransactionsPrelevementSepaQueryValidator()
    {
        RuleFor(command => command.Filtre)
            .Must(e => e is TransactionPrelevementSepaFiltre);

        RuleFor(command => command.Filtre.Mode)
            .NotEmpty()
            .Equal(Enums.TransactionMode.Prelevement)
            .WithMessage("Le mode de la transaction doit être PrelevementSepa.");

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

        RuleFor(command => command.Filtre.DateTransfertDebut)
            .LessThan(command => command.Filtre.DateTransfertFin)
            .When(command => command.Filtre.DateTransfertDebut != null && command.Filtre.DateTransfertFin != null)
            .WithMessage("L'intervalle de début de la date de transfert doit être inférieur à celui de fin.");

        RuleFor(command => command.Filtre.DatePrelevementDebut)
            .LessThan(command => command.Filtre.DatePrelevementFin)
            .When(command => command.Filtre.DatePrelevementDebut != null && command.Filtre.DatePrelevementFin != null)
            .WithMessage("L'intervalle de début de la date de prelevement doit être inférieur à celui de fin.");
    }
}
