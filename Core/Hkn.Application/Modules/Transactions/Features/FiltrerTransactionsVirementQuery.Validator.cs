using FluentValidation;
using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Features;

public class FiltrerTransactionsVirementQueryValidator : AbstractValidator<FiltrerTransactionsVirementQuery>
{
    public FiltrerTransactionsVirementQueryValidator()
    {
        RuleFor(command => command.Filtre)
            .Must(e => e is TransactionVirementFiltre);

        RuleFor(command => command.Filtre.Mode)
            .NotEmpty()
            .Equal(Enums.TransactionMode.Virement)
            .WithMessage("Le mode de la transaction doit être Virement.");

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

        RuleFor(command => command.Filtre.DateVirementDebut)
            .LessThan(command => command.Filtre.DateVirementFin)
            .When(command => command.Filtre.DateVirementDebut != null && command.Filtre.DateVirementFin != null)
            .WithMessage("L'intervalle de début de la date de virement doit être inférieur à celui de fin.");
    }
}