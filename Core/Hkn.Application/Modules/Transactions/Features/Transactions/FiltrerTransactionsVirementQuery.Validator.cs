using FluentValidation;
using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class FiltrerTransactionsVirementQueryValidator : AbstractValidator<FiltrerTransactionsVirementQuery>
{
    public FiltrerTransactionsVirementQueryValidator()
    {
        // 1. Le filtre doit être présent et du bon type
        RuleFor(command => command.Filtre)
            .NotNull()
            .WithMessage("Le filtre est obligatoire.")
            .Must(filtre => filtre is TransactionVirementFiltre)
            .WithMessage("Le filtre doit être de type TransactionVirementFiltre.");

        // 2. Règles internes uniquement si le filtre est non null
        When(command => command.Filtre != null, () =>
        {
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

            RuleFor(command => command.Filtre.DebutTransactionDate)
                .LessThan(command => command.Filtre.FinTransactionDate)
                .When(command =>
                    command.Filtre?.DebutTransactionDate != null &&
                    command.Filtre?.FinTransactionDate != null)
                .WithMessage("L'intervalle de début de la date de transaction doit être inférieur à celui de fin.");

            RuleFor(command => command.Filtre.DebutTransfertDate)
                .LessThan(command => command.Filtre.FinTransfertDate)
                .When(command =>
                    command.Filtre?.DebutTransfertDate != null &&
                    command.Filtre?.FinTransfertDate != null)
                .WithMessage("L'intervalle de début de la date de transfert doit être inférieur à celui de fin.");

            RuleFor(command => command.Filtre.DebutVirementDate)
                .LessThan(command => command.Filtre.FinVirementDate)
                .When(command =>
                    command.Filtre?.DebutVirementDate != null &&
                    command.Filtre?.FinVirementDate != null)
                .WithMessage("L'intervalle de début de la date de virement doit être inférieur à celui de fin.");
        });
    }
}
