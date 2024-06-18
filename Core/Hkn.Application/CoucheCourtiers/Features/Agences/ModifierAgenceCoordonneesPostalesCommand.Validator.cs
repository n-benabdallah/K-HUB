using FluentValidation;

namespace Hkn.Application.CoucheCourtiers.Features.Agences;
public class ModifierAgenceCoordonneesPostalesCommandValidator : AbstractValidator<ModifierAgenceCoordonneesPostalesCommand>
{
    public ModifierAgenceCoordonneesPostalesCommandValidator()
    {
        RuleFor(command => command.CoordonneesPostales.Type)
            .IsInEnum()
            .WithMessage("Ce type de coordonnées bancaires n'existe pas.");
    }
}