using FluentValidation;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class FiltrerTransactionsQueryValidator : AbstractValidator<FiltrerTransactionsQuery>
{
    public FiltrerTransactionsQueryValidator()
    {
        // 1. Le filtre doit être présent
        RuleFor(command => command.Filtre)
            .NotNull()
            .WithMessage("Le filtre est obligatoire.");

        // 2. Les règles internes ne s'appliquent que si le filtre est non null
        When(command => command.Filtre != null, () =>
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

            RuleFor(command => command.Filtre.DebutTransactionDate)
                .LessThan(command => command.Filtre.FinTransactionDate)
                .When(command =>
                    command.Filtre?.DebutTransactionDate != null &&
                    command.Filtre?.FinTransactionDate != null)
                .WithMessage("L'intervalle de début de la date de transaction doit être inférieur à celui de fin.");
        });
    }
}
