using FluentAssertions;
using Hkn.Application.Modules.Notes.Enums;
using Hkn.Application.Modules.Notes.Features;
using Hkn.Application.Modules.Notes.Models;

namespace Hkn.Application.UnitTests.Modules.Notes.Features;

[TestFixture]
public class FiltrerNotesQueryValidatorTests
{
    private FiltrerNotesQueryValidator _validator = null!;

    [SetUp]
    public void Setup()
    {
        _validator = new FiltrerNotesQueryValidator();
    }

    [Test]
    public void Valid_query_should_pass_validation()
    {
        // Arrange
        var query = new FiltrerNotesQuery
        {
            Filtre = new NoteFiltre
            {
                Statut = NoteStatut.Brouillon,
                Criticite = NoteCriticite.Normal,
                Visibilite = NoteVisibilite.General,
                IntervalleDateDebut = DateTimeOffset.UtcNow.AddDays(-2),
                IntervalleDateFin = DateTimeOffset.UtcNow.AddDays(-1)
            }
        };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Test]
    public void Invalid_statut_should_fail_with_expected_message()
    {
        // Arrange
        var query = new FiltrerNotesQuery
        {
            Filtre = new NoteFiltre
            {
                Statut = (NoteStatut)999, // valeur invalide
                Criticite = NoteCriticite.Normal,
                Visibilite = NoteVisibilite.General
            }
        };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Filtre.Statut" &&
            e.ErrorMessage == "Ce statut n'existe pas.");
    }

    [Test]
    public void Invalid_criticite_should_fail_with_expected_message()
    {
        var query = new FiltrerNotesQuery
        {
            Filtre = new NoteFiltre
            {
                Statut = NoteStatut.Brouillon,
                Criticite = (NoteCriticite)999,
                Visibilite = NoteVisibilite.General
            }
        };

        var result = _validator.Validate(query);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Filtre.Criticite" &&
            e.ErrorMessage == "Ce niveau de criticité n'existe pas.");
    }

    [Test]
    public void Invalid_visibilite_should_fail_with_expected_message()
    {
        var query = new FiltrerNotesQuery
        {
            Filtre = new NoteFiltre
            {
                Statut = NoteStatut.Brouillon,
                Criticite = NoteCriticite.Normal,
                Visibilite = (NoteVisibilite)999
            }
        };

        var result = _validator.Validate(query);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Filtre.Visibilite" &&
            e.ErrorMessage == "Ce niveau de visibilité n'existe pas.");
    }

    [Test]
    public void IntervalleDateDebut_greater_or_equal_than_IntervalleDateFin_should_fail()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var query = new FiltrerNotesQuery
        {
            Filtre = new NoteFiltre
            {
                IntervalleDateDebut = now,
                IntervalleDateFin = now.AddHours(-1) // début > fin
            }
        };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e =>
            e.PropertyName == "Filtre.IntervalleDateDebut" &&
            e.ErrorMessage == "La date de début de l'intervalle doit être inférieure à la date de fin.");
    }
}
