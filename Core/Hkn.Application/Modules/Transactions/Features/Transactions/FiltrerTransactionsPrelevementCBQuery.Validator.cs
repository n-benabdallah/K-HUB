using FluentValidation;
using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class FiltrerTransactionsPrelevementCBQueryValidator : AbstractValidator<FiltrerTransactionsPrelevementCBQuery>
{
    public FiltrerTransactionsPrelevementCBQueryValidator()
    {
        RuleFor(command => command.Filtre)
            .Must(e => e is TransactionPrelevementCBFiltre);

        RuleFor(command => command.Filtre.Mode)
            .NotEmpty()
            .Equal(Enums.TransactionMode.PrelevementCB)
            .WithMessage("Le mode de la transaction doit être PrelevementCB.");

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

        RuleFor(command => command.Filtre.DebutTransactionDate)
            .LessThan(command => command.Filtre.FinTransactionDate)
            .When(command => command.Filtre.DebutTransactionDate != null && command.Filtre.FinTransactionDate != null)
            .WithMessage("L'intervalle de début de la date de transaction doit être inférieur à celui de fin.");

        RuleFor(command => command.Filtre.DebutPrelevementDate)
            .LessThan(command => command.Filtre.FinPrelevementDate)
            .When(command => command.Filtre.DebutPrelevementDate != null && command.Filtre.FinPrelevementDate != null)
            .WithMessage("L'intervalle de début de la date de prelevement doit être inférieur à celui de fin.");
    }
}
