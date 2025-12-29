using FluentAssertions;
using Hkn.Application.Modules.Siren.Features;
using Hkn.Application.Modules.Siren.Validators;

namespace Hkn.Application.UnitTests.Modules.Siren.Validators;

[TestFixture]
public class ObtenirEtablissementsValidatorTests
{
    private ObtenirEtablissementsValidator _validator = null!;

    [SetUp]
    public void Setup()
    {
        _validator = new ObtenirEtablissementsValidator();
    }

    // ----------------
    // Cas valides
    // ----------------

    [Test]
    public void Valid_siren_should_pass_validation()
    {
        // SIREN valide (Luhn) : 100000009
        var query = new ObtenirEtablissementsQuery("100000009");

        var result = _validator.Validate(query);

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Test]
    public void Valid_siren_with_spaces_should_pass_validation()
    {
        var query = new ObtenirEtablissementsQuery("100 000 009");

        var result = _validator.Validate(query);

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    // ----------------
    // Cas invalides
    // ----------------

    [Test]
    public void Invalid_siren_should_fail_with_expected_message()
    {
        var query = new ObtenirEtablissementsQuery("123");

        var result = _validator.Validate(query);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Siren" &&
            e.ErrorMessage == "Le siren entré n'est pas valide");
    }
}
