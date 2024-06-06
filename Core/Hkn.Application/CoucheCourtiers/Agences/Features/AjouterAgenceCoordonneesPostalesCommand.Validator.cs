using FluentValidation;

namespace Hkn.Application.CoucheCourtiers.Agences.Features;
public class AjouterAgenceCoordonneesPostalesCommandValidator : AbstractValidator<AjouterAgenceCoordonneesPostalesCommand>
{
    public AjouterAgenceCoordonneesPostalesCommandValidator()
    {
        RuleFor(command => command.Type)
            .IsInEnum()
            .WithMessage("Ce type de coordonnées bancaires n'existe pas.");
    }
}
