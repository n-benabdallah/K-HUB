using AutoMapper;
using FluentAssertions;
using Hkn.Application.Modules.Siren.Enums;
using Hkn.Application.Modules.Siren.Models;
using Hkn.Infrastructure.Data.Siren.Mappings;
using Hkn.Infrastructure.Data.Siren.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Hkn.Infrastructure.Data.Tests.Siren;

[TestFixture]
public class SirenProfileTests
{
    private IMapper _mapper = null!;

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<SirenProfile>();
        }, loggerFactory);

        config.AssertConfigurationIsValid();
        _mapper = config.CreateMapper();
    }

    // -------- Nettoyage [NON-DIFFUSIBLE] / [ND] --------

    [Test]
    public void Mapping_SirenResult_To_SirenResult_Should_Remove_NonDiffusible_Strings()
    {
        var source = new SirenResult
        {
            NomComplet = "[NON-DIFFUSIBLE] NOM",
            ActivitePrincipale = "01.11",
            CategorieEntreprise = "[ND]"
        };

        var dest = _mapper.Map<SirenResult>(source);

        dest.NomComplet.Should().BeNull();         // filtré
        dest.CategorieEntreprise.Should().BeNull(); // filtré
        dest.ActivitePrincipale.Should().Be("01.11"); // conservé
    }

    [Test]
    public void Mapping_SirenSiege_To_SirenSiege_Should_Remove_NonDiffusible_Strings()
    {
        var source = new SirenSiege
        {
            Adresse = "[NON-DIFFUSIBLE] ADRESSE",
            LibelleVoie = "RUE TEST",
            Commune = "[ND]"
        };

        var dest = _mapper.Map<SirenSiege>(source);

        dest.Adresse.Should().BeNull();
        dest.Commune.Should().BeNull();
        dest.LibelleVoie.Should().Be("RUE TEST");
    }

    // -------- SirenSiege -> Siege / Activite / Effectif / Coordonnées --------

    [Test]
    public void Mapping_SirenSiege_To_Siege_Should_Map_Core_Fields()
    {
        var dateCreation = new DateTime(2020, 1, 1);
        var dateDebut = new DateTime(2020, 2, 1);
        var dateFermeture = new DateTime(2023, 12, 31);

        var source = new SirenSiege
        {
            Siret = "12345678900019",
            NomCommercial = "Siège social",
            DateCreation = dateCreation,
            DateDebutActivite = dateDebut,
            DateFermeture = dateFermeture,
            EstSiege = true,
            EtatAdministratif = "A",
            StatutDiffusionEtablissement = "O",
            ActivitePrincipale = "01.11",
            TrancheEffectifSalarie = "01",
            AnneeTrancheEffectifSalarie = "2022",
            Commune = "75056",
            LibelleCommune = "PARIS",
            CodePostal = "75002",
            Adresse = "10 RUE DE LA PAIX",
            NumeroVoie = "10",
            TypeVoie = "RUE",
            Latitude = "48.8698",
            Longitude = "2.3320",
            IndiceRepetition = "BIS"
        };

        var siege = _mapper.Map<Siege>(source);

        siege.Siret.Should().Be("12345678900019");
        siege.NomCommercial.Should().Be("Siège social");
        siege.CreationDate.Should().Be(dateCreation);
        siege.DebutActiviteDate.Should().Be(dateDebut);
        siege.FermetureDate.Should().Be(dateFermeture);
        siege.EstSiege.Should().BeTrue();
        siege.EtatAdministratif.Should().Be(EtatAdministratifEnum.Active);
        siege.StatutDiffusionEtablissement.Should().Be(StatutDiffusionEnum.Ouverte);

        siege.CoordonneesPostales.Should().NotBeNull();
        siege.CoordonneesPostales!.CodePostal.Should().Be("75002");
        siege.CoordonneesPostales.LibelleCommune.Should().Be("PARIS");
        siege.CoordonneesPostales.Adresse.Should().Be("10 RUE DE LA PAIX");
        siege.CoordonneesPostales.NumeroVoie.Should().Be(10);
        siege.CoordonneesPostales.TypeVoie.Should().Be("RUE");
        siege.CoordonneesPostales.Bis.Should().Be("BIS");

        siege.EffectifSalarie.Should().NotBeNull();
        siege.EffectifSalarie!.TrancheEffectif.Should().Be("01");
        siege.EffectifSalarie.Annee.Should().Be(2022);
        // Effectif (libellé) vient du dictionnaire TrancheEffectif.json : le contenu exact dépendra du JSON
    }

    [Test]
    public void Mapping_SirenSiege_To_ActivitePrincipale_Should_Use_Dictionnaires()
    {
        var source = new SirenSiege
        {
            ActivitePrincipale = "01.11"
        };

        var ap = _mapper.Map<ActivitePrincipale>(source);

        ap.CodeNaf.Should().Be("01.11");
        ap.Activite.Should().NotBeNull(); // issu d'ActivitePrincipale.json
        ap.Domaine.Should().NotBeNull();  // issu d'ActivitePrincipale.json (clé "01")
    }

    // -------- SirenEtablissement -> Etablissement --------

    [Test]
    public void Mapping_SirenEtablissement_To_Etablissement_Should_Map_Core_Fields()
    {
        var dateCreation = new DateTime(2019, 1, 1);

        var source = new SirenEtablissement
        {
            Siret = "12345678900028",
            NomCommercial = "Agence Lyon",
            DateCreation = dateCreation,
            DateDebutActivite = dateCreation,
            DateFermeture = null,
            EstSiege = false,
            EtatAdministratif = "A",
            StatutDiffusionEtablissement = "O",
            Commune = "69123",
            LibelleCommune = "LYON",
            CodePostal = "69002",
            Adresse = "20 RUE VICTOR HUGO",
            Latitude = "45.75",
            Longitude = "4.85",
            ActivitePrincipale = "01.11",
            TrancheEffectifSalarie = "02",
            AnneeTrancheEffectifSalarie = "2021"
        };

        var etab = _mapper.Map<Etablissement>(source);

        etab.Siret.Should().Be("12345678900028");
        etab.NomCommercial.Should().Be("Agence Lyon");
        etab.CreationDate.Should().Be(dateCreation);
        etab.EstSiege.Should().BeFalse();
        etab.EtatAdministratif.Should().Be(EtatAdministratifEnum.Active);
        etab.StatutDiffusionEtablissement.Should().Be(StatutDiffusionEnum.Ouverte);

        etab.CoordonneesPostales.Should().NotBeNull();
        etab.CoordonneesPostales!.CodePostal.Should().Be("69002");
        etab.CoordonneesPostales.LibelleCommune.Should().Be("LYON");
        etab.CoordonneesPostales.Adresse.Should().Be("20 RUE VICTOR HUGO");

        etab.ActivitePrincipale.Should().NotBeNull();
        etab.ActivitePrincipale!.CodeNaf.Should().Be("01.11");
    }

    // -------- SirenDirigeant -> Dirigeant / PersonneMorale / PersonnePhysique --------

    [Test]
    public void Mapping_SirenDirigeant_PersonneMorale_Should_Populate_PersonneMorale_Only()
    {
        var source = new SirenDirigeant
        {
            TypeDirigeant = "personne morale",
            Qualite = "Président",
            Siren = "987654321",
            Denomination = "Holding Hoken"
        };

        var dirigeant = _mapper.Map<Dirigeant>(source);

        dirigeant.TypeDirigeant.Should().Be("personne morale");
        dirigeant.Qualite.Should().Be("Président");
        dirigeant.PersonneMorale.Should().NotBeNull();
        dirigeant.PersonneMorale!.Siren.Should().Be("987654321");
        dirigeant.PersonnePhysique.Should().BeNull();
    }

    [Test]
    public void Mapping_SirenDirigeant_PersonnePhysique_Should_Populate_PersonnePhysique_Only()
    {
        var source = new SirenDirigeant
        {
            TypeDirigeant = "personne physique",
            Qualite = "Gérant",
            Nom = "DOE",
            Prenoms = "John"
        };

        var dirigeant = _mapper.Map<Dirigeant>(source);

        dirigeant.TypeDirigeant.Should().Be("personne physique");
        dirigeant.PersonnePhysique.Should().NotBeNull();
        dirigeant.PersonnePhysique!.Nom.Should().Be("DOE");
        dirigeant.PersonneMorale.Should().BeNull();
    }

    // -------- SirenResult -> Societe / Activite / Effectif / NatureJuridique --------

    [Test]
    public void Mapping_SirenResult_To_Societe_Should_Map_Basic_Fields_And_Compositions()
    {
        var dateCreation = new DateTime(2010, 1, 1);

        var source = new SirenResult
        {
            Siren = "123456789",
            NomRaisonSociale = "RAISON SOCIALE",
            NomComplet = "Nom complet",
            NombreEtablissements = 3,
            NombreEtablissementsOuverts = 2,
            Siege = new SirenSiege { Siret = "12345678900019", EstSiege = true },
            ActivitePrincipale = "01.11",
            CategorieEntreprise = "PME",
            AnneeCategorieEntreprise = "2023",
            EtatAdministratif = "A",
            DateCreation = dateCreation,
            NatureJuridique = "5498",
            TrancheEffectifSalarie = "01",
            AnneeTrancheEffectifSalarie = "2022",
            StatutDiffusion = "O",
            Dirigeants = new List<SirenDirigeant>
            {
                new() { TypeDirigeant = "personne physique", Nom = "DOE", Prenoms = "John" }
            },
            FinancesParAnnee = new List<SirenFinanceParAnnee>
            {
                new() { Annee = "2021", ChiffreAffaire = 1_000_000, ResultatNet = 100_000 }
            }
        };

        var societe = _mapper.Map<Societe>(source);

        societe.Siren.Should().Be("123456789");

        // Ici, on exprime l’intention métier : utiliser NomRaisonSociale si présent, sinon NomComplet.
        // Avec le code actuel, ton mapping utilise toujours NomComplet : ce test t’aidera à corriger le profile si besoin.
        societe.Nom.Should().Be("RAISON SOCIALE");

        societe.NombreEtablissements.Should().Be(3);
        societe.NombreEtablissementsOuverts.Should().Be(2);
        societe.Siege.Should().NotBeNull();
        societe.Siege!.Siret.Should().Be("12345678900019");

        societe.ActivitePrincipale.Should().NotBeNull();
        societe.CategorieSociete.Should().NotBeNull();
        societe.EffectifSalarie.Should().NotBeNull();
        societe.NatureJuridique.Should().NotBeNull();

        societe.EtatAdministratif.Should().Be(EtatAdministratifEnum.Active);
        societe.StatutDiffusion.Should().Be(StatutDiffusionEnum.Ouverte);
        societe.CreationDate.Should().Be(dateCreation);

        societe.Dirigeants.Should().HaveCount(1);
        societe.Dirigeants![0].PersonnePhysique!.Nom.Should().Be("DOE");

        societe.Finances.Should().HaveCount(1);
        societe.Finances![0].Annee.Should().Be(2021);
        societe.Finances![0].ChiffreAffaire.Should().Be(1_000_000);
    }

    // -------- JToken -> SirenFinanceParAnnee -> FinanceParAnnee --------

    [Test]
    public void Mapping_JToken_Finances_To_FinanceParAnnee_Should_Map_Year_And_Amounts()
    {
        // Simule un JSON du type:
        // "2021": { "ca": 1000000, "resultat_net": 100000 }
        var json = JObject.Parse("{\"2021\": { \"ca\": 1000000, \"resultat_net\": 100000 }}");
        var token = json.First!; // propriété "2021"

        var sirenFinance = _mapper.Map<SirenFinanceParAnnee>(token);

        sirenFinance.Annee.Should().Be("2021");
        sirenFinance.ChiffreAffaire.Should().Be(1_000_000);
        sirenFinance.ResultatNet.Should().Be(100_000);

        var finance = _mapper.Map<FinanceParAnnee>(sirenFinance);

        finance.Annee.Should().Be(2021);
        finance.ChiffreAffaire.Should().Be(1_000_000);
        finance.ResultatNet.Should().Be(100_000);
    }
}
