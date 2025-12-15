using FluentValidation;
using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Features.Transactions;

public class FiltrerTransactionsCBQueryValidator : AbstractValidator<FiltrerTransactionsCBQuery>
{
    public FiltrerTransactionsCBQueryValidator()
    {
        // 1. Le filtre doit être renseigné et être du bon type
        RuleFor(command => command.Filtre)
            .NotNull()
            .WithMessage("Le filtre est obligatoire.")
            .Must(filtre => filtre is TransactionCBFiltre)
            .WithMessage("Le filtre doit être de type TransactionCBFiltre.");

        // 2. Les règles suivantes ne s'appliquent que si le filtre est présent
        When(command => command.Filtre != null, () =>
        {
            RuleFor(command => command.Filtre.Mode)
                .NotEmpty()
                .Equal(Enums.TransactionMode.CB)
                .WithMessage("Le mode de la transaction doit être CB.");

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

            RuleFor(command => command.Filtre.DebutExpirationDate)
                .LessThan(command => command.Filtre.FinExpirationDate)
                .When(command =>
                    command.Filtre?.DebutExpirationDate != null &&
                    command.Filtre?.FinExpirationDate != null)
                .WithMessage("L'intervalle de début de la date d'expiration doit être inférieur à celui de fin.");
        });
    }
}
