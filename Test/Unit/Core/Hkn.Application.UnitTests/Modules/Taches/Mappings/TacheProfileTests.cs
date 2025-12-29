using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Features;
using Hkn.Application.Modules.Taches.Mappings;
using Hkn.Application.Modules.Taches.Models;
using Microsoft.Extensions.Logging;
using NUnit.Framework;

namespace Hkn.Application.UnitTests.Modules.Taches.Mappings
{
    [TestFixture]
    public class TacheProfileTests
    {
        private IMapper _mapper = null!;

        [OneTimeSetUp]
        public void Setup()
        {
            var loggerFactory = LoggerFactory.Create(builder => { /* builder.AddConsole(); */ });

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<TacheProfile>();
            }, loggerFactory);

            // Vérifie que la config AutoMapper est cohérente
            config.AssertConfigurationIsValid();
            _mapper = config.CreateMapper();
        }

        [Test]
        public void CreerTacheCommand_Should_Map_To_Tache()
        {
            // Arrange
            var cmd = new CreerTacheCommand
            {
                Titre = "Tâche de test",
                Description = "Description de test",
                Statut = TacheStatut.Brouillon,
                Criticite = TacheCriticite.Normal,
                Type = TacheType.Etude,
                Categorie = TacheCategorie.Production,
                PersonneAffecteeId = Guid.NewGuid(),
                Module = LienTacheModule.ModuleTaches,
                CoucheMetier = LienTacheCoucheMetier.Dossier,
                CoucheMetierId = Guid.NewGuid(),
                CreateurID = Guid.NewGuid()
            };

            // Act
            var tache = _mapper.Map<Tache>(cmd);

            // Assert
            tache.Should().NotBeNull();

            // Champs mappés 1:1
            tache.Titre.Should().Be(cmd.Titre);
            tache.Description.Should().Be(cmd.Description);
            tache.Statut.Should().Be(cmd.Statut);
            tache.Criticite.Should().Be(cmd.Criticite);
            tache.Type.Should().Be(cmd.Type);
            tache.Categorie.Should().Be(cmd.Categorie);
            tache.PersonneAffecteeId.Should().Be(cmd.PersonneAffecteeId);

            // Champs ignorés explicitement dans TacheProfile
            tache.Id.Should().Be(Guid.Empty);
            tache.ModuleId.Should().Be(Guid.Empty);
            tache.PublicationDate.Should().BeNull();
            tache.AffectationDate.Should().BeNull();
            tache.DebutTraitementDate.Should().BeNull();
            tache.FinTraitementDate.Should().BeNull();
        }
    }
}
