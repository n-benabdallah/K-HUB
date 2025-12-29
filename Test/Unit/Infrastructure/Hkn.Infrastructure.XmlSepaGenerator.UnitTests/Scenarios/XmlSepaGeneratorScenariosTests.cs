using FluentAssertions;
using Hkn.Application.Common.Enums;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Infrastructure.XmlSepaGenerator.Services;
using Moq;

namespace Hkn.Infrastructure.XmlSepaGenerator.Tests.Scenarios;

[TestFixture]
public class XmlSepaGeneratorScenariosTests
{
    private Mock<ITransactionsRibService> _transactionsRibServiceMock = null!;
    private Mock<IMandatsService> _mandatsServiceMock = null!;
    private XmlSepaGeneratorService _service = null!;

    private const string PrelevementsDirectory = "XML_Prelevements_Sepa";
    private const string VirementsDirectory = "XML_Virements_Sepa";

    [SetUp]
    public void SetUp()
    {
        _transactionsRibServiceMock = new(MockBehavior.Strict);
        _mandatsServiceMock = new(MockBehavior.Strict);

        _service = new XmlSepaGeneratorService(
            _transactionsRibServiceMock.Object,
            _mandatsServiceMock.Object);

        CleanDirectory(PrelevementsDirectory);
        CleanDirectory(VirementsDirectory);
    }

    private static void CleanDirectory(string directory)
    {
        if (Directory.Exists(directory))
        {
            foreach (string file in Directory.GetFiles(directory, "*.xml"))
            {
                File.Delete(file);
            }
        }
        else
        {
            Directory.CreateDirectory(directory);
        }
    }

    [TearDown]
    public void TearDown()
    {
        _transactionsRibServiceMock.VerifyNoOtherCalls();
        _mandatsServiceMock.VerifyNoOtherCalls();
    }

    /// <summary>
    /// Scénario métier :
    /// - 1 RIB Hoken créditeur
    /// - 2 RIB clients débiteurs
    /// - 2 mandats (même ICS, RUM différents)
    /// - 1 lot de 2 transactions de prélèvement SEPA
    /// On vérifie que le XML généré contient bien les IBAN / ICS / RUM attendus.
    /// </summary>
    [Test]
    public async Task GenerateXmlPrelevement_Should_Write_File_With_Mandats_And_Rib_Data()
    {
        // ---------- Arrange ----------
        // RIB Hoken (créancier)
        Guid creditorRibId = Guid.NewGuid();
        TransactionRib creditorRib = new()
        {
            Id = creditorRibId,
            Type = (CoordonneesBancairesType)0,
            Titulaire = "HOKEN SA",
            Domiciliation = "Banque Hoken",
            Iban = "FR76HOKEN000000000000000001",
            Bic = "HOKENFRPPXXX",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            SuppressionDate = null,
            SuppressionToken = null
        };

        // RIB clients (débiteurs)
        Guid clientRib1Id = Guid.NewGuid();
        Guid clientRib2Id = Guid.NewGuid();

        TransactionRib clientRib1 = new()
        {
            Id = clientRib1Id,
            Type = (CoordonneesBancairesType)1,
            Titulaire = "Client 1",
            Domiciliation = "Banque Client 1",
            Iban = "FR761234000000000000000001",
            Bic = "CLIENT1XXX",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            SuppressionDate = null,
            SuppressionToken = null
        };

        TransactionRib clientRib2 = new()
        {
            Id = clientRib2Id,
            Type = (CoordonneesBancairesType)1,
            Titulaire = "Client 2",
            Domiciliation = "Banque Client 2",
            Iban = "FR761234000000000000000002",
            Bic = "CLIENT2XXX",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            SuppressionDate = null,
            SuppressionToken = null
        };

        // Mandats (même ICS, RUM différents)
        Guid mandat1Id = Guid.NewGuid();
        Guid mandat2Id = Guid.NewGuid();

        Mandat mandat1 = new()
        {
            Id = mandat1Id,
            ICS = "FR12ZZZ123456",
            RumId = "RUM0001",
            DebutDate = new DateTimeOffset(2025, 01, 10, 0, 0, 0, TimeSpan.Zero),
            ClientRibId = clientRib1Id
        };

        Mandat mandat2 = new()
        {
            Id = mandat2Id,
            ICS = "FR12ZZZ123456",
            RumId = "RUM0002",
            DebutDate = new DateTimeOffset(2025, 01, 15, 0, 0, 0, TimeSpan.Zero),
            ClientRibId = clientRib2Id
        };

        // Transactions de prélèvement SEPA (un seul lot avec 2 transactions)
        Guid lotId = Guid.NewGuid();
        DateTimeOffset prelevementDate = new(2025, 02, 05, 0, 0, 0, TimeSpan.Zero);

        TransactionPrelevementSepa transaction1 = new()
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            LotId = lotId,
            HokenRibId = creditorRibId,
            MandatId = mandat1Id,
            Montant = 100_00,
            Libelle = "Prélèvement client 1",
            PrelevementDate = prelevementDate,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,        // la valeur précise n'est pas utilisée ici
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        TransactionPrelevementSepa transaction2 = new()
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            LotId = lotId,
            HokenRibId = creditorRibId,
            MandatId = mandat2Id,
            Montant = 200_00,
            Libelle = "Prélèvement client 2",
            PrelevementDate = prelevementDate,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        List<List<TransactionPrelevementSepa>> lots = new()
        {
            new() { transaction1, transaction2 }
        };

        // Mocks cross-aggregate : les services de mandats / RIB renvoient les bons objets
        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(creditorRibId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(creditorRib);

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(clientRib1Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientRib1);

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(clientRib2Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientRib2);

        _mandatsServiceMock
            .Setup(s => s.GetMandatByIdAsync(mandat1Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mandat1);

        _mandatsServiceMock
            .Setup(s => s.GetMandatByIdAsync(mandat2Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mandat2);

        // ---------- Act ----------
        await _service.GenerateXmlPrelevement(
            lots,
            firstPrel: true,
            cancellationToken: CancellationToken.None);

        // ---------- Assert ----------
        string[] files = Directory.GetFiles(PrelevementsDirectory, "PRLV*.xml");
        files.Should().NotBeEmpty("le service doit générer au moins un fichier XML de prélèvements SEPA");

        string lastFile = files
            .Select(path => new FileInfo(path))
            .OrderByDescending(f => f.CreationTimeUtc)
            .First()
            .FullName;

        string content = await File.ReadAllTextAsync(lastFile);

        // On vérifie qu'on retrouve bien les informations cross-aggregate
        content.Should().Contain(creditorRib.Iban);    // IBAN Hoken
        content.Should().Contain(clientRib1.Iban);     // IBAN Client 1
        content.Should().Contain(clientRib2.Iban);     // IBAN Client 2

        content.Should().Contain(mandat1.ICS);         // ICS commun
        content.Should().Contain(mandat1.RumId);       // RUM 1
        content.Should().Contain(mandat2.RumId);       // RUM 2

        content.Should().Contain("FRST");              // firstPrel = FRST

        _transactionsRibServiceMock.Verify(
            s => s.GetTransactionRibByIdAsync(creditorRibId, It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionsRibServiceMock.Verify(
            s => s.GetTransactionRibByIdAsync(clientRib1Id, It.IsAny<CancellationToken>()),
            Times.AtLeastOnce);

        _transactionsRibServiceMock.Verify(
            s => s.GetTransactionRibByIdAsync(clientRib2Id, It.IsAny<CancellationToken>()),
            Times.AtLeastOnce);

        _mandatsServiceMock.Verify(
            s => s.GetMandatByIdAsync(mandat1Id, It.IsAny<CancellationToken>()),
            Times.AtLeastOnce);

        _mandatsServiceMock.Verify(
            s => s.GetMandatByIdAsync(mandat2Id, It.IsAny<CancellationToken>()),
            Times.AtLeastOnce);
    }

    /// <summary>
    /// Scénario métier :
    /// - 1 RIB Hoken débiteur
    /// - 2 RIB bénéficiaires
    /// - 1 lot de 2 virements
    /// On vérifie que le XML généré contient les IBAN débiteur + créditeurs.
    /// </summary>
    [Test]
    public async Task GenerateXmlVirement_Should_Write_File_With_Debtor_And_Creditor_Rib_Data()
    {
        // ---------- Arrange ----------
        // RIB Hoken (débiteur)
        Guid debtorRibId = Guid.NewGuid();
        TransactionRib debtorRib = new()
        {
            Id = debtorRibId,
            Type = (CoordonneesBancairesType)0,
            Titulaire = "HOKEN SA",
            Domiciliation = "Banque Hoken",
            Iban = "FR76HOKEN000000000000000010",
            Bic = "HOKENFRPPXXX",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            SuppressionDate = null,
            SuppressionToken = null
        };

        // RIB bénéficiaires
        Guid beneficiaryRib1Id = Guid.NewGuid();
        Guid beneficiaryRib2Id = Guid.NewGuid();

        TransactionRib beneficiaryRib1 = new()
        {
            Id = beneficiaryRib1Id,
            Type = (CoordonneesBancairesType)1,
            Titulaire = "Benef 1",
            Domiciliation = "Banque Benef 1",
            Iban = "FR761999000000000000000001",
            Bic = "BENEF1XXX",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            SuppressionDate = null,
            SuppressionToken = null
        };

        TransactionRib beneficiaryRib2 = new()
        {
            Id = beneficiaryRib2Id,
            Type = (CoordonneesBancairesType)1,
            Titulaire = "Benef 2",
            Domiciliation = "Banque Benef 2",
            Iban = "FR761999000000000000000002",
            Bic = "BENEF2XXX",
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            SuppressionDate = null,
            SuppressionToken = null
        };

        Guid lotId = Guid.NewGuid();
        DateTimeOffset virementDate = new(2025, 03, 01, 0, 0, 0, TimeSpan.Zero);

        TransactionVirement virement1 = new()
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            LotId = lotId,
            HokenRibId = debtorRibId,
            ClientRibId = beneficiaryRib1Id,
            Montant = 150_00,
            Libelle = "Virement 1",
            VirementDate = virementDate,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB, // la valeur exacte n'est pas utilisée ici
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        TransactionVirement virement2 = new()
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            LotId = lotId,
            HokenRibId = debtorRibId,
            ClientRibId = beneficiaryRib2Id,
            Montant = 250_00,
            Libelle = "Virement 2",
            VirementDate = virementDate,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        List<List<TransactionVirement>> lots = new()
        {
            new() { virement1, virement2 }
        };

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(debtorRibId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(debtorRib);

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(beneficiaryRib1Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(beneficiaryRib1);

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(beneficiaryRib2Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(beneficiaryRib2);

        // ---------- Act ----------
        await _service.GenerateXmlVirement(lots, CancellationToken.None);

        // ---------- Assert ----------
        string[] files = Directory.GetFiles(VirementsDirectory, "VIR*.xml");
        files.Should().NotBeEmpty("le service doit générer au moins un fichier XML de virements SEPA");

        string lastFile = files
            .Select(path => new FileInfo(path))
            .OrderByDescending(f => f.CreationTimeUtc)
            .First()
            .FullName;

        string content = await File.ReadAllTextAsync(lastFile);

        content.Should().Contain(debtorRib.Iban);          // IBAN débiteur
        content.Should().Contain(beneficiaryRib1.Iban);    // IBAN bénéficiaire 1
        content.Should().Contain(beneficiaryRib2.Iban);    // IBAN bénéficiaire 2

        _transactionsRibServiceMock.Verify(
            s => s.GetTransactionRibByIdAsync(debtorRibId, It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionsRibServiceMock.Verify(
            s => s.GetTransactionRibByIdAsync(beneficiaryRib1Id, It.IsAny<CancellationToken>()),
            Times.AtLeastOnce);

        _transactionsRibServiceMock.Verify(
            s => s.GetTransactionRibByIdAsync(beneficiaryRib2Id, It.IsAny<CancellationToken>()),
            Times.AtLeastOnce);
    }
}

/*
 * Ce test décrit vraiment le use case métier complet :

1- Premier paiement d’abonnement

- Appel HTTP : POST /api/Transactions/abonnement/premier-paiement

- Le contrôleur envoie une commande via MediatR (IRequest<TransactionPrelevementCB>).

- On simule la réponse avec une TransactionPrelevementCB réaliste.

- On vérifie que la réponse HTTP retourne bien cette transaction.

2- Création de l’abonnement récurrent

- Appel HTTP : POST /api/Transactions/transaction-prelevement-cb/{id}/abonnement

- Le contrôleur envoie une commande IRequest<Abonnement> via MediatR.

- On capture cette commande (sans dépendre de son type concret) et on vérifie :

   - qu’elle contient bien la propriété TransactionId égale à l’Id de la transaction du 1er appel,

   - que la réponse HTTP retourne l’Abonnement attendu.
*/