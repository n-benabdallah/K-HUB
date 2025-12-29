using FluentAssertions;
using Hkn.Application.Modules.Siren.Features;
using Hkn.Application.Modules.Siren.Validators;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Siren.Validators;

[TestFixture]
public class ObtenirDernierChiffreAffairesValidatorTests
{
    private ObtenirDernierChiffreAffairesValidator _validator = null!;

    [SetUp]
    public void Setup()
    {
        _validator = new ObtenirDernierChiffreAffairesValidator();
    }

    // ---------------
    // Cas OK
    // ---------------

    [Test]
    public void Valid_siren_should_pass_validation()
    {
        // SIREN valide (comme dans l’autre validator)
        var query = new ObtenirChiffreAffairesQuery("100000009", "dernier");

        var result = _validator.Validate(query);

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Test]
    public void Valid_siren_with_spaces_should_pass_validation()
    {
        var query = new ObtenirChiffreAffairesQuery("100 000 009", "2021");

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
        var query = new ObtenirChiffreAffairesQuery("123", "dernier");

        var result = _validator.Validate(query);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Siren" &&
            e.ErrorMessage == "Le siren entré n'est pas valide");
    }
}
