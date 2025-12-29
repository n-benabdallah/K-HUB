using FluentAssertions;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;

namespace Hkn.Application.UnitTests.Modules.Taches.Features;

[TestFixture]
public class CreerTacheCommandValidatorTests
{
    private CreerTacheCommandValidator _validator = null!;

    [SetUp]
    public void Setup()
    {
        _validator = new CreerTacheCommandValidator();
    }

    private static CreerTacheCommand CreateValidCommand()
    {
        return new CreerTacheCommand
        {
            Titre = "Tâche valide",
            Description = "Desc",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production,
            PersonneAffecteeId = null,
            Module = LienTacheModule.ModuleTaches,
            CoucheMetier = LienTacheCoucheMetier.Dossier,
            CoucheMetierId = Guid.NewGuid(),
            CreateurID = Guid.NewGuid()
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
    //  Règles sur le Statut
    // -------------------------

    [Test]
    public void New_task_with_Termine_status_should_fail()
    {
        var command = CreateValidCommand();
        command.Statut = TacheStatut.Termine;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Statut" &&
            e.ErrorMessage == "Une nouvelle tâche ne peut pas être déjà terminée.");
    }

    [Test]
    public void New_task_with_EnAttente_status_should_fail()
    {
        var command = CreateValidCommand();
        command.Statut = TacheStatut.EnAttente;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Statut" &&
            e.ErrorMessage == "Une nouvelle tâche ne peut pas être déjà en attente.");
    }

    [Test]
    public void Invalid_statut_should_fail_with_expected_message()
    {
        var command = CreateValidCommand();
        command.Statut = (TacheStatut)999;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Statut" &&
            e.ErrorMessage == "Ce statut n'existe pas.");
    }

    // -------------------------
    //  Titre
    // -------------------------

    [Test]
    public void Empty_title_should_fail()
    {
        var command = CreateValidCommand();
        command.Titre = "";

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Titre" &&
            e.ErrorMessage == "Une tâche doit avoir un titre.");
    }

    [Test]
    public void Null_title_should_fail()
    {
        var command = CreateValidCommand();
        command.Titre = null!;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Titre" &&
            e.ErrorMessage == "Une tâche doit avoir un titre.");
    }

    // -------------------------
    //  Criticité
    // -------------------------

    [Test]
    public void Invalid_criticite_should_fail_with_expected_message()
    {
        var command = CreateValidCommand();
        command.Criticite = (TacheCriticite)999;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Criticite" &&
            e.ErrorMessage == "Ce niveau de criticité n'existe pas.");
    }

    // -------------------------
    //  Type
    // -------------------------

    [Test]
    public void Invalid_type_should_fail_with_expected_message()
    {
        var command = CreateValidCommand();
        command.Type = (TacheType)999;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Type" &&
            e.ErrorMessage == "Ce type n'existe pas.");
    }

    // -------------------------
    //  Catégorie
    // -------------------------

    [Test]
    public void Invalid_categorie_should_fail_with_expected_message()
    {
        var command = CreateValidCommand();
        command.Categorie = (TacheCategorie)999;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "Categorie" &&
            e.ErrorMessage == "Cette catégorie n'existe pas.");
    }
}
