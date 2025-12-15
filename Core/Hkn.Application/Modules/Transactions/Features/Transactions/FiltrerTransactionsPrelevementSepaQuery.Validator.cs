using FluentValidation;
using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class FiltrerTransactionsPrelevementSepaQueryValidator : AbstractValidator<FiltrerTransactionsPrelevementSepaQuery>
{
    public FiltrerTransactionsPrelevementSepaQueryValidator()
    {
        // 1. Le filtre doit être renseigné et du bon type
        RuleFor(command => command.Filtre)
            .NotNull()
            .WithMessage("Le filtre est obligatoire.")
            .Must(filtre => filtre is TransactionPrelevementSepaFiltre)
            .WithMessage("Le filtre doit être de type TransactionPrelevementSepaFiltre.");

        // 2. Les règles suivantes ne s'appliquent que si le filtre est présent
        When(command => command.Filtre != null, () =>
        {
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

            RuleFor(command => command.Filtre.DebutPrelevementDate)
                .LessThan(command => command.Filtre.FinPrelevementDate)
                .When(command =>
                    command.Filtre?.DebutPrelevementDate != null &&
                    command.Filtre?.FinPrelevementDate != null)
                .WithMessage("L'intervalle de début de la date de prelevement doit être inférieur à celui de fin.");
        });
    }
}
