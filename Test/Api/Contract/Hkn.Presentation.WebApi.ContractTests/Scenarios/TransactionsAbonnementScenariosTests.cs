using FluentAssertions;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Models;
using MediatR;
using Moq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hkn.Presentation.WebApi.ContractTests.Controller;

[TestFixture]
public class TransactionsAbonnementScenariosTests
{
    private ApiFactory _factory = null!;
    private HttpClient _client = null!;
    private Mock<IMediator> _mediatorMock = null!;

    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var opts = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        opts.Converters.Add(new JsonStringEnumConverter());
        return opts;
    }

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _factory = new ApiFactory();
        _client = _factory.CreateClient();
        _mediatorMock = _factory.MediatorMock;
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }

    [SetUp]
    public void SetUp()
    {
        _mediatorMock.Reset();
    }

    [TearDown]
    public void TearDown()
    {
        _mediatorMock.VerifyNoOtherCalls();
    }

    /// <summary>
    /// Scénario métier complet :
    /// 1) POST /api/Transactions/abonnement/premier-paiement → TransactionPrelevementCB
    /// 2) POST /api/Transactions/transaction-prelevement-cb/{id}/abonnement → Abonnement
    ///
    /// On vérifie :
    /// - Que le premier endpoint retourne bien la transaction créée par MediatR.
    /// - Que le second endpoint envoie une commande dont TransactionId == Id de la transaction du 1er appel.
    /// - Que l'abonnement retourné est bien celui renvoyé par MediatR.
    /// </summary>
    [Test]
    public async Task AbonnementCb_Complet_PremierPaiement_Puis_Abonnement_Recurrent()
    {
        // ---------- Arrange ----------
        // Transaction créée par le premier endpoint (premier paiement)
        var transactionId = Guid.NewGuid();
        var createdTransaction = new TransactionPrelevementCB
        {
            Id = transactionId,
            ModuleId = Guid.NewGuid(),
            Libelle = "Abonnement Formule X - 1er prélèvement",
            Montant = 100_00,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            HokenRibId = Guid.NewGuid(),
            AbonnementId = Guid.Empty,
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5)
        };

        // Abonnement qui sera créé par le second endpoint
        var debut = new DateTimeOffset(2025, 1, 10, 0, 0, 0, TimeSpan.Zero);
        var fin = new DateTimeOffset(2025, 7, 10, 0, 0, 0, TimeSpan.Zero);

        var expectedAbonnement = new Abonnement
        {
            Id = Guid.NewGuid(),
            Frequence = AbonnementFrequence.Mensuel,
            DebutDate = debut,
            FinDate = fin,
            MontantRecurrent = createdTransaction.Montant,
            PrelevementJour = 10
        };

        object? sentSubscriptionCommand = null;

        // 1) Premier appel MediatR : création du premier paiement d’abonnement
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<IRequest<TransactionPrelevementCB>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdTransaction);

        // 2) Second appel MediatR : création de l’abonnement récurrent à partir de la transaction
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<IRequest<Abonnement>>(), It.IsAny<CancellationToken>()))
            .Callback<IRequest<Abonnement>, CancellationToken>((req, _) =>
            {
                sentSubscriptionCommand = req;
            })
            .ReturnsAsync(expectedAbonnement);

        var premierPaiementBody = new
        {
            // IMPORTANT : ces noms doivent correspondre aux propriétés
            // de CreerAbonnementPremierPaiementCommand. Si ça ne compile pas
            // ou retourne un 400, ajuste les noms/valeurs ici.
            ClientEmail = "client@test.com",
            Libelle = "Abonnement Formule X",
            Devise = TransactionDevise.Euro,
            Statut = TransactionStatut.Attente,
            Frequence = AbonnementFrequence.Mensuel,
            DebutDate = debut,
            FinDate = fin,
            PrelevementJour = expectedAbonnement.PrelevementJour
        };

        // ---------- Act 1 : appel du endpoint "premier paiement" ----------
        var responsePremier = await _client.PostAsJsonAsync(
            "/api/Transactions/abonnement/premier-paiement",
            premierPaiementBody,
            JsonOptions);

        // ---------- Assert HTTP 1 ----------
        responsePremier.StatusCode.Should().Be(HttpStatusCode.OK);

        var returnedTransaction =
            await responsePremier.Content.ReadFromJsonAsync<TransactionPrelevementCB>(JsonOptions);

        returnedTransaction.Should().NotBeNull();
        returnedTransaction!.Should().BeEquivalentTo(createdTransaction);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<IRequest<TransactionPrelevementCB>>(), It.IsAny<CancellationToken>()),
            Times.Once);

        // ---------- Act 2 : appel du endpoint "créer abonnement récurrent" ----------
        var responseAbonnement = await _client.PostAsync(
            $"/api/Transactions/transaction-prelevement-cb/{createdTransaction.Id}/abonnement",
            content: null);

        // ---------- Assert HTTP 2 ----------
        responseAbonnement.StatusCode.Should().Be(HttpStatusCode.OK);

        var returnedAbonnement =
            await responseAbonnement.Content.ReadFromJsonAsync<Abonnement>(JsonOptions);

        returnedAbonnement.Should().NotBeNull();
        returnedAbonnement!.Should().BeEquivalentTo(expectedAbonnement);

        // Vérifie que la commande envoyée à MediatR contient bien l'Id de la transaction
        sentSubscriptionCommand.Should()
            .NotBeNull("la commande de création d'abonnement doit être envoyée via MediatR");

        // On passe par dynamic pour ne pas dépendre directement du type concret de la commande
        dynamic dynCommand = sentSubscriptionCommand!;
        Guid transactionIdFromCommand = dynCommand.TransactionId;

        transactionIdFromCommand.Should().Be(createdTransaction.Id);

        _mediatorMock.Verify(
            m => m.Send(It.IsAny<IRequest<Abonnement>>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
