using FluentAssertions;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.UnitTests.Modules.Notes.Features;

[TestFixture]
public class ModifierNoteCommandValidatorTests
{
    private ModifierNoteCommandValidator _validator = null!;

    [SetUp]
    public void Setup()
    {
        _validator = new ModifierNoteCommandValidator();
    }

    private static ModifierNoteCommand CreateValidCommand()
    {
        return new ModifierNoteCommand
        {
            Note = new Note
            {
                Id = Guid.NewGuid(),
                ModuleId = Guid.NewGuid(),
                Statut = NoteStatut.Brouillon,
                Criticite = NoteCriticite.Normal,
                Visibilite = NoteVisibilite.General,
                Commentaire = "Test"
                // PublicationDate null par défaut → OK pour Brouillon
            }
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
        var command = CreateValidCommand();
        command.Note.Id = Guid.Empty;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Note.Id" &&
            e.ErrorMessage == "L'Id n'est pas renseigné.");
    }

    [Test]
    public void Invalid_statut_should_fail_with_expected_message()
    {
        var command = CreateValidCommand();
        command.Note.Statut = (NoteStatut)999;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Note.Statut" &&
            e.ErrorMessage == "Ce statut n'existe pas.");
    }

    [Test]
    public void Brouillon_with_PublicationDate_set_should_fail()
    {
        var command = CreateValidCommand();
        command.Note.Statut = NoteStatut.Brouillon;
        command.Note.PublicationDate = DateTimeOffset.UtcNow;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Note.PublicationDate" &&
            e.ErrorMessage == "Un brouillon ne peut pas avoir de date de publication.");
    }

    [Test]
    public void Invalid_criticite_should_fail_with_expected_message()
    {
        var command = CreateValidCommand();
        command.Note.Criticite = (NoteCriticite)999;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Note.Criticite" &&
            e.ErrorMessage == "Ce niveau de criticité n'existe pas.");
    }

    [Test]
    public void Invalid_visibilite_should_fail_with_current_message_even_if_it_looks_wrong()
    {
        var command = CreateValidCommand();
        command.Note.Visibilite = (NoteVisibilite)999;

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Note.Visibilite" &&
            e.ErrorMessage == "Ce niveau de visibilité n'existe pas.");
    }
}
