using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Infrastructure.XmlSepaGenerator.Services;
using Moq;

namespace Hkn.Infrastructure.XmlSepaGenerator.Tests.Services;

[TestFixture]
public class XmlSepaGeneratorServiceTests
{
    private XmlSepaGeneratorService _service = null!;
    private Mock<ITransactionsRibService> _transactionsRibServiceMock = null!;
    private Mock<IMandatsService> _mandatsServiceMock = null!;

    private const string PrelevementsDirectory = "XML_Prelevements_Sepa";
    private const string VirementsDirectory = "XML_Virements_Sepa";

    [SetUp]
    public void SetUp()
    {
        _transactionsRibServiceMock = new Mock<ITransactionsRibService>();
        _mandatsServiceMock = new Mock<IMandatsService>();

        _service = new XmlSepaGeneratorService(
            _transactionsRibServiceMock.Object,
            _mandatsServiceMock.Object);

        // On s’assure que les dossiers existent et sont vides pour chaque test
        PrepareDirectory(PrelevementsDirectory);
        PrepareDirectory(VirementsDirectory);
    }

    [TearDown]
    public void TearDown()
    {
        // Nettoyage des fichiers générés (sans casser si utilisé ailleurs)
        CleanupDirectory(PrelevementsDirectory);
        CleanupDirectory(VirementsDirectory);
    }

    private static void PrepareDirectory(string path)
    {
        if (!Directory.Exists(path))
        {
            _ = Directory.CreateDirectory(path);
        }
        else
        {
            foreach (var file in Directory.GetFiles(path))
            {
                File.Delete(file);
            }
        }
    }

    private static void CleanupDirectory(string path)
    {
        if (!Directory.Exists(path))
        {
            return;
        }

        foreach (var file in Directory.GetFiles(path))
        {
            File.Delete(file);
        }
    }

    #region GenerateXmlPrelevement

    [Test]
    public async Task GenerateXmlPrelevement_Should_Do_Nothing_When_List_Is_Empty()
    {
        // Arrange
        var lots = new List<List<TransactionPrelevementSepa>>();

        // Act
        await _service.GenerateXmlPrelevement(lots, firstPrel: true, CancellationToken.None);

        // Assert : aucun appel aux services dépendants
        _transactionsRibServiceMock.Verify(
            s => s.GetTransactionRibByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _mandatsServiceMock.Verify(
            s => s.GetMandatByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        var files = Directory.GetFiles(PrelevementsDirectory);
        Assert.That(files.Length, Is.EqualTo(0));
    }

    [Test]
    public async Task GenerateXmlPrelevement_Should_Call_Dependencies_And_Save_File()
    {
        // Arrange
        var lotId = Guid.NewGuid();
        var hokenRibId = Guid.NewGuid();
        var mandatId = Guid.NewGuid();
        var clientRibId = Guid.NewGuid();

        var prelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5);

        var transaction = new TransactionPrelevementSepa
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            LotId = lotId,
            Libelle = "PREL test",
            Montant = 100000,
            HokenRibId = hokenRibId,
            MandatId = mandatId,
            PrelevementDate = prelevementDate,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        var lots = new List<List<TransactionPrelevementSepa>>
        {
            new() { transaction }
        };

        // Creditor (HOKEN)
        var creditorRib = new TransactionRib
        {
            Id = hokenRibId,
            Titulaire = "HOKEN",
            Domiciliation = "1 rue Hoken",
            Iban = "FR7612345678901234567890123",
            Bic = "HKNKFRPP"
        };

        // Mandat + client rib
        var mandat = new Mandat
        {
            Id = mandatId,
            ICS = "FR12ZZZ123456",
            RumId = "RUM123456",
            ClientRibId = clientRibId,
            DebutDate = DateTimeOffset.UtcNow.AddMonths(-1)
        };

        var clientRib = new TransactionRib
        {
            Id = clientRibId,
            Titulaire = "Client Test",
            Domiciliation = "2 rue Client",
            Iban = "FR7698765432109876543210987",
            Bic = "CLTFFRPP"
        };

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(hokenRibId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(creditorRib);

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(clientRibId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(clientRib);

        _mandatsServiceMock
            .Setup(s => s.GetMandatByIdAsync(mandatId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(mandat);

        // Act
        await _service.GenerateXmlPrelevement(lots, firstPrel: true, CancellationToken.None);

        // Assert : les services sont bien appelés
        _transactionsRibServiceMock.Verify(
            s => s.GetTransactionRibByIdAsync(hokenRibId, It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionsRibServiceMock.Verify(
            s => s.GetTransactionRibByIdAsync(clientRibId, It.IsAny<CancellationToken>()),
            Times.Once);

        _mandatsServiceMock.Verify(
            s => s.GetMandatByIdAsync(mandatId, It.IsAny<CancellationToken>()),
            Times.AtLeastOnce);

        var files = Directory.GetFiles(PrelevementsDirectory, "PRLV*.xml");
        Assert.That(files.Length, Is.EqualTo(1));
    }

    #endregion

    #region GenerateXmlVirement

    [Test]
    public async Task GenerateXmlVirement_Should_Do_Nothing_When_List_Is_Empty()
    {
        // Arrange
        var lots = new List<List<TransactionVirement>>();

        // Act
        await _service.GenerateXmlVirement(lots, CancellationToken.None);

        // Assert : seul ITransactionsRibService est potentiellement utilisé, mais pas ici
        _transactionsRibServiceMock.Verify(
            s => s.GetTransactionRibByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never);

        var files = Directory.GetFiles(VirementsDirectory);
        Assert.That(files.Length, Is.EqualTo(0));
    }

    [Test]
    public async Task GenerateXmlVirement_Should_Call_Dependencies_And_Save_File()
    {
        // Arrange
        var lotId = Guid.NewGuid();
        var hokenRibId = Guid.NewGuid();
        var clientRibId = Guid.NewGuid();

        var virementDate = DateTimeOffset.UtcNow.Date.AddDays(3);

        var transaction = new TransactionVirement
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            LotId = lotId,
            Libelle = "VIR test",
            Montant = 200000,
            HokenRibId = hokenRibId,
            ClientRibId = clientRibId,
            VirementDate = virementDate,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        var lots = new List<List<TransactionVirement>>
        {
            new() { transaction }
        };

        var debtorRib = new TransactionRib
        {
            Id = hokenRibId,
            Titulaire = "HOKEN DEBTOR",
            Domiciliation = "1 rue Hoken",
            Iban = "FR7611111111111111111111111",
            Bic = "HKNKFRPP"
        };

        var beneficiaryRib = new TransactionRib
        {
            Id = clientRibId,
            Titulaire = "Bénéficiaire Test",
            Domiciliation = "3 rue Benef",
            Iban = "FR7622222222222222222222222",
            Bic = "BNFTFRPP"
        };

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(hokenRibId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(debtorRib);

        _transactionsRibServiceMock
            .Setup(s => s.GetTransactionRibByIdAsync(clientRibId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(beneficiaryRib);

        // Act
        await _service.GenerateXmlVirement(lots, CancellationToken.None);

        // Assert : les RIBs sont bien récupérés
        _transactionsRibServiceMock.Verify(
            s => s.GetTransactionRibByIdAsync(hokenRibId, It.IsAny<CancellationToken>()),
            Times.Once);

        _transactionsRibServiceMock.Verify(
            s => s.GetTransactionRibByIdAsync(clientRibId, It.IsAny<CancellationToken>()),
            Times.Once);

        var files = Directory.GetFiles(VirementsDirectory, "VIR*.xml");
        Assert.That(files.Length, Is.EqualTo(1));
    }

    #endregion
}
