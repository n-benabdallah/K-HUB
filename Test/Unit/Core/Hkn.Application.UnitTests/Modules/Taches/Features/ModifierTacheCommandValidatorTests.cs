using FluentAssertions;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;

namespace Hkn.Application.UnitTests.Modules.Taches.Features;

[TestFixture]
public class ModifierTacheCommandValidatorTests
{
    private ModifierTacheCommandValidator _validator = null!;

    [SetUp]
    public void Setup()
    {
        _validator = new ModifierTacheCommandValidator();
    }

    private static ModifierTacheCommand CreateValidCommand()
    {
        var tache = new Tache
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Titre = "Tâche test",
            Description = "Desc",
            Statut = TacheStatut.Brouillon,
            Criticite = TacheCriticite.Normal,
            Type = TacheType.Etude,
            Categorie = TacheCategorie.Production,
            PublicationDate = null,
            DebutTraitementDate = null,
            FinTraitementDate = null,
            PersonneAffecteeId = null
        };

        return new ModifierTacheCommand
        {
            Tache = tache
        };
    }

    [Test]
    public void Valid_command_should_pass_validation()
    {
        // Arrange
        var command = CreateValidCommand();

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Test]
    public void Empty_Id_should_fail_with_expected_message()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Tache.Id = Guid.Empty;

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Tache.Id" &&
            e.ErrorMessage == "L'Id n'est pas renseigné.");
    }

    [Test]
    public void Empty_ModuleId_should_fail_with_expected_message()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Tache.ModuleId = Guid.Empty;

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Tache.ModuleId" &&
            e.ErrorMessage == "Le ModuleId n'est pas renseigné.");
    }

    [Test]
    public void Invalid_statut_should_fail_with_expected_message()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Tache.Statut = (TacheStatut)999;

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Tache.Statut" &&
            e.ErrorMessage == "Ce statut n'existe pas.");
    }

    [Test]
    public void Invalid_criticite_should_fail_with_expected_message()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Tache.Criticite = (TacheCriticite)999;

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Tache.Criticite" &&
            e.ErrorMessage == "Ce niveau de criticité n'existe pas.");
    }

    [Test]
    public void Invalid_type_should_fail_with_expected_message()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Tache.Type = (TacheType)999;

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Tache.Type" &&
            e.ErrorMessage == "Ce type n'existe pas.");
    }

    [Test]
    public void Invalid_categorie_should_fail_with_expected_message()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Tache.Categorie = (TacheCategorie)999;

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Tache.Categorie" &&
            e.ErrorMessage == "Cette catégorie n'existe pas.");
    }

    [Test]
    public void FinTraitementDate_before_or_equal_DebutTraitementDate_should_fail()
    {
        // Arrange
        var command = CreateValidCommand();
        var debut = DateTimeOffset.UtcNow;
        var fin = debut.AddMinutes(-5); // fin avant début

        command.Tache.DebutTraitementDate = debut;
        command.Tache.FinTraitementDate = fin;

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Tache.FinTraitementDate" &&
            e.ErrorMessage == "La date de début de traitement doit être inférieure à la date de fin.");
    }

    [Test]
    public void Brouillon_with_PublicationDate_set_should_fail()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Tache.Statut = TacheStatut.Brouillon;
        command.Tache.PublicationDate = DateTimeOffset.UtcNow;

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Tache.PublicationDate" &&
            e.ErrorMessage == "Un brouillon ne peut pas avoir de date de publication.");
    }
}
