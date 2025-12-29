using FluentAssertions;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Models;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Taches.Features
{
    [TestFixture]
    public class FiltrerTachesQueryValidatorTests
    {
        private FiltrerTachesQueryValidator _validator = null!;

        [SetUp]
        public void Setup()
        {
            _validator = new FiltrerTachesQueryValidator();
        }

        private static FiltrerTachesQuery CreateValidQuery()
        {
            var now = DateTimeOffset.UtcNow;

            return new FiltrerTachesQuery
            {
                Filtre = new TacheFiltre
                {
                    Type = TacheType.Etude,
                    Categorie = TacheCategorie.Production,
                    Statut = TacheStatut.Brouillon,
                    Criticite = TacheCriticite.Normal,
                    IntervalleDateDebut = now.AddDays(-10),
                    IntervalleDateFin = now,
                    DebutTraitementDate = now.AddDays(-5),
                    FinTraitementDate = now
                }
            };
        }

        [Test]
        public void Valid_query_should_pass_validation()
        {
            // Arrange
            var query = CreateValidQuery();

            // Act
            var result = _validator.Validate(query);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();
        }

        [Test]
        public void Invalid_enums_should_fail_with_expected_messages()
        {
            // Arrange
            var query = CreateValidQuery();
            query.Filtre.Type = (TacheType)999;
            query.Filtre.Categorie = (TacheCategorie)999;
            query.Filtre.Statut = (TacheStatut)999;
            query.Filtre.Criticite = (TacheCriticite)999;

            // Act
            var result = _validator.Validate(query);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e =>
                e.PropertyName == "Filtre.Type" &&
                e.ErrorMessage == "Ce type n'existe pas.");
            result.Errors.Should().Contain(e =>
                e.PropertyName == "Filtre.Categorie" &&
                e.ErrorMessage == "Cette catégorie n'existe pas.");
            result.Errors.Should().Contain(e =>
                e.PropertyName == "Filtre.Statut" &&
                e.ErrorMessage == "Ce statut n'existe pas.");
            result.Errors.Should().Contain(e =>
                e.PropertyName == "Filtre.Criticite" &&
                e.ErrorMessage == "Ce niveau de criticité n'existe pas.");
        }

        [Test]
        public void Invalid_publication_interval_should_fail_with_expected_message()
        {
            // Arrange
            var now = DateTimeOffset.UtcNow;
            var query = CreateValidQuery();
            query.Filtre.IntervalleDateDebut = now.AddDays(1);  // début > fin
            query.Filtre.IntervalleDateFin = now;

            // Act
            var result = _validator.Validate(query);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().ContainSingle(e =>
                e.PropertyName == "Filtre.IntervalleDateDebut" &&
                e.ErrorMessage == "La date de début de l'intervalle de publication doit être inférieure à la date de fin.");
        }

        [Test]
        public void Invalid_traitement_interval_should_fail_with_expected_message()
        {
            // Arrange
            var now = DateTimeOffset.UtcNow;
            var query = CreateValidQuery();
            query.Filtre.DebutTraitementDate = now.AddDays(2); // début > fin
            query.Filtre.FinTraitementDate = now;

            // Act
            var result = _validator.Validate(query);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().ContainSingle(e =>
                e.PropertyName == "Filtre.DebutTraitementDate" &&
                e.ErrorMessage == "La date de début de l'intervalle de traitement doit être inférieure à la date de fin.");
        }
    }
}
