using FluentAssertions;
using Hkn.Application.Modules.Relances.Enums;
using Hkn.Application.Modules.Relances.Features;

namespace Hkn.Application.UnitTests.Modules.Relances.Features;

[TestFixture]
public class CreerRelanceCommandValidatorTests
{
    private CreerRelanceCommandValidator _validator = null!;

    [SetUp]
    public void Setup()
    {
        _validator = new CreerRelanceCommandValidator();
    }

    private static CreerRelanceCommand CreateValidCommand()
    {
        var now = DateTimeOffset.UtcNow;

        return new CreerRelanceCommand
        {
            Statut = RelanceStatut.Cree,
            Type = RelanceType.DemandeRIB,                 // adapte si besoin
            Frequence = RelanceFrequence.UniqueImmediat,
            Methode = RelanceMethode.Mail,                 // idem
            DebutDate = now,
            FinDate = now.AddDays(5),

            CoucheMetier = LienRelanceCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            Module = LienRelanceModule.ModuleRelances
        };
    }

    // -------------------------
    //  Cas OK
    // -------------------------

    [Test]
    public void Valid_command_should_pass_validation()
    {
        var command = CreateValidCommand();

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    // -------------------------
    //  Statut
    // -------------------------

    [Test]
    public void New_relance_with_Termine_status_should_fail()
    {
        var command = CreateValidCommand();
        command.Statut = RelanceStatut.Termine;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Statut" &&
            e.ErrorMessage == "Une nouvelle relance ne peut pas être déjà terminée.");
    }

    [Test]
    public void Invalid_statut_should_fail_with_expected_message()
    {
        var command = CreateValidCommand();
        command.Statut = (RelanceStatut)999;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Statut" &&
            e.ErrorMessage == "Ce statut n'existe pas.");
    }

    // -------------------------
    //  Type
    // -------------------------

    [Test]
    public void Invalid_type_should_fail_with_expected_message()
    {
        var command = CreateValidCommand();
        command.Type = (RelanceType)999;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Type" &&
            e.ErrorMessage == "Ce type n'existe pas.");
    }

    // -------------------------
    //  Fréquence
    // -------------------------

    [Test]
    public void Invalid_frequence_should_fail_with_expected_message()
    {
        var command = CreateValidCommand();
        command.Frequence = (RelanceFrequence)999;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Frequence" &&
            e.ErrorMessage == "Cette fréquence n'existe pas.");
    }

    // -------------------------
    //  Méthode
    // -------------------------

    [Test]
    public void Invalid_methode_should_fail_with_expected_message()
    {
        var command = CreateValidCommand();
        command.Methode = (RelanceMethode)999;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Methode" &&
            e.ErrorMessage == "Cette méthode n'existe pas.");
    }

    // -------------------------
    //  Dates
    // -------------------------

    [Test]
    public void DebutDate_after_FinDate_should_fail()
    {
        var command = CreateValidCommand();
        var now = DateTimeOffset.UtcNow;

        command.DebutDate = now.AddDays(10);
        command.FinDate = now.AddDays(1);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "DebutDate" &&
            e.ErrorMessage == "La date de début de relance doit être inférieure à la date de fin.");
    }
}
