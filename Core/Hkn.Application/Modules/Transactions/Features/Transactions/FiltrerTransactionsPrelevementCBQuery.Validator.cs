using FluentValidation;
using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class FiltrerTransactionsPrelevementCBQueryValidator : AbstractValidator<FiltrerTransactionsPrelevementCBQuery>
{
    public FiltrerTransactionsPrelevementCBQueryValidator()
    {
        // 1. Le filtre doit être renseigné et être du bon type
        RuleFor(command => command.Filtre)
            .NotNull()
            .WithMessage("Le filtre est obligatoire.")
            .Must(filtre => filtre is TransactionPrelevementCBFiltre)
            .WithMessage("Le filtre doit être de type TransactionPrelevementCBFiltre.");

        // 2. Les règles suivantes ne s'appliquent que si le filtre est présent
        When(command => command.Filtre != null, () =>
        {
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
                .When(command =>
                    command.Filtre?.DebutTransactionDate != null &&
                    command.Filtre?.FinTransactionDate != null)
                .WithMessage("L'intervalle de début de la date de transaction doit être inférieur à celui de fin.");

            RuleFor(command => command.Filtre.DebutPrelevementDate)
                .LessThan(command => command.Filtre.FinPrelevementDate)
                .When(command =>
                    command.Filtre?.DebutPrelevementDate != null &&
                    command.Filtre?.FinPrelevementDate != null)
                .WithMessage("L'intervalle de début de la date de prelevement doit être inférieur à celui de fin.");
        });
    }
}
