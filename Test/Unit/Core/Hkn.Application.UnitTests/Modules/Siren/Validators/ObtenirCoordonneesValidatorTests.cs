using FluentAssertions;
using FluentValidation;
using Hkn.Application.Modules.Siren.Features;
using Hkn.Application.Modules.Siren.Validators;

namespace Hkn.Application.UnitTests.Modules.Siren.Validators;

[TestFixture]
public class ObtenirCoordonneesValidatorTests
{
    private ObtenirCoordonneesValidator _validator = null!;

    [SetUp]
    public void Setup()
    {
        _validator = new ObtenirCoordonneesValidator();
    }

    // ---------------
    // Cas OK
    // ---------------

    [Test]
    public void Valid_siren_should_pass_validation()
    {
        // SIREN valide (formule de Luhn) : 100000009
        var query = new ObtenirCoordonneesPostalesQuery("100000009");

        var result = _validator.Validate(query);

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Test]
    public void Valid_siren_with_spaces_should_pass_validation()
    {
        // Même SIREN que ci-dessus, mais avec espaces
        var query = new ObtenirCoordonneesPostalesQuery("100 000 009");

        var result = _validator.Validate(query);

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    // ---------------
    // Cas KO
    // ---------------

    [Test]
    public void Invalid_siren_should_fail_with_expected_message()
    {
        // Trop court, ne respecte pas la longueur ni la formule de Luhn
        var query = new ObtenirCoordonneesPostalesQuery("123");

        var result = _validator.Validate(query);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Siren" &&
            e.ErrorMessage == "Le siren entré n'est pas valide");
    }
}
