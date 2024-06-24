using FluentValidation;

namespace Hkn.Application.CoucheCourtiers.Features.Interlocuteurs;
public class AjouterInterlocuteurCoordonneesPostalesCommandValidator : AbstractValidator<AjouterInterlocuteurCoordonneesPostalesCommand>
{
    public AjouterInterlocuteurCoordonneesPostalesCommandValidator()
    {
        RuleFor(command => command.Type)
            .IsInEnum()
            .WithMessage("Ce type de coordonnées bancaires n'existe pas.");
    }
}
