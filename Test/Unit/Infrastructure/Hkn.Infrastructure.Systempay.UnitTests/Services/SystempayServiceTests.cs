using AutoMapper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Infrasctructure.Systempay.Services;
using Hkn.Module.Transactions.Interfaces;
using Hkn.Module.Transactions.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Reflection;

namespace Hkn.Infrasctructure.Systempay.UnitTests.Services;

[TestFixture]
public class SystempayServiceTests
{
    private IMapper _mapper = null!;
    private SystempayService _service = null!;

    private Mock<ILiensSystempayTransactionsCBService> _liensCbMock = null!;
    private Mock<ILiensSystempayTransactionsPrelevementCBService> _liensPrelevementCbMock = null!;
    private Mock<ILiensSystempayAbonnementsService> _liensAbonnementsMock = null!;
    private Mock<ILogger<SystempayService>> _loggerMock = null!;

    [SetUp]
    public void SetUp()
    {
        // AutoMapper minimal (aucun profil nécessaire pour ces tests)
        var mapperConfig = new MapperConfiguration(
            cfg => { },
            NullLoggerFactory.Instance);

        _mapper = mapperConfig.CreateMapper();

        _loggerMock = new Mock<ILogger<SystempayService>>();
        _liensCbMock = new Mock<ILiensSystempayTransactionsCBService>();
        _liensPrelevementCbMock = new Mock<ILiensSystempayTransactionsPrelevementCBService>();
        _liensAbonnementsMock = new Mock<ILiensSystempayAbonnementsService>();

        _service = new SystempayService(
            _loggerMock.Object,
            _mapper,
            _liensCbMock.Object,
            _liensPrelevementCbMock.Object,
            _liensAbonnementsMock.Object);
    }

    #region CreatePaymentOrder (CB)

    [Test]
    public void CreatePaymentOrder_Should_Wrap_Exception_When_Mapping_Fails()
    {
        // Arrange
        // AutoMapper n'a pas de configuration pour TransactionCB -> PaymentOrder,
        // donc Map va lever une AutoMapperMappingException avant tout appel HTTP.
        TransactionCB transaction = new TransactionCB
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "CB",
            Montant = 10000,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var act = () => _service.CreatePaymentOrder(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la création du paymentOrder."));
        Assert.That(ex.InnerException, Is.Not.Null);
    }

    #endregion

    #region GetPaymentOrder / CancelPaymentOrder / UpdatePaymentOrder (CB)

    [Test]
    public void GetPaymentOrder_Should_Wrap_Exception_When_LienService_Fails()
    {
        // Arrange
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Test",
            Montant = 100_00,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _liensCbMock
            .Setup(s => s.GetLienByTransactionIdAsync(transaction.ModuleId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Test lien error"));

        // Act
        var act = () => _service.GetPaymentOrder(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la récupération du paymentOrder."));
        Assert.That(ex.InnerException, Is.TypeOf<InvalidOperationException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Test lien error"));
    }

    [Test]
    public void CancelPaymentOrder_CB_Should_Wrap_Exception_When_LienService_Fails()
    {
        // Arrange
        var transaction = new TransactionCB
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "CB",
            Montant = 100_00,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
        };

        _liensCbMock
            .Setup(s => s.GetLienByTransactionIdAsync(transaction.ModuleId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Test lien error"));

        // Act
        var act = () => _service.CancelPaymentOrder(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de l'annulation du paymentOrder."));
        Assert.That(ex.InnerException, Is.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void UpdatePaymentOrder_CB_Should_Wrap_Exception_When_LienService_Fails()
    {
        // Arrange
        var transaction = new TransactionCB
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "CB",
            Montant = 100_00,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        _liensCbMock
            .Setup(s => s.GetLienByTransactionIdAsync(transaction.ModuleId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Test lien error"));

        // Act
        var act = () => _service.UpdatePaymentOrder(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la mise à jour du paymentOrder."));
        Assert.That(ex.InnerException, Is.TypeOf<InvalidOperationException>());
    }

    #endregion

    #region CreateAliasWithPayment / UpdatePaymentOrder (Prélèvement CB)

    [Test]
    public void CreateAliasWithPayment_Should_Wrap_Exception_When_Mapping_Fails()
    {
        // Arrange
        var transaction = new TransactionPrelevementCB
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Prélevement CB",
            Montant = 100_00,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            HokenRibId = Guid.NewGuid(),
            AbonnementId = Guid.NewGuid(),
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5)
        };

        const string email = "test@test.com";

        // Act
        var act = () => _service.CreateAliasWithPayment(transaction, email, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la création du payment."));
        Assert.That(ex.InnerException, Is.Not.Null);
    }

    [Test]
    public void UpdatePaymentOrder_PrelevementCB_Should_Wrap_Exception_When_LienService_Fails()
    {
        // Arrange
        var transaction = new TransactionPrelevementCB
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Prélevement CB",
            Montant = 100_00,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            HokenRibId = Guid.NewGuid(),
            AbonnementId = Guid.NewGuid(),
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5)
        };

        _liensPrelevementCbMock
            .Setup(s => s.GetLienByTransactionIdAsync(transaction.ModuleId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Test lien error"));

        // Act
        var act = () => _service.UpdatePaymentOrder(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la mise à jour du paymentOrder."));
        Assert.That(ex.InnerException, Is.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void CancelPaymentOrder_PrelevementCB_Should_Wrap_Exception_When_LienService_Fails()
    {
        // Arrange
        var transaction = new TransactionPrelevementCB
        {
            Id = Guid.NewGuid(),
            ModuleId = Guid.NewGuid(),
            Libelle = "Prélevement CB",
            Montant = 100_00,
            Devise = TransactionDevise.Euro,
            Mode = TransactionMode.CB,
            Type = TransactionType.Debit,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false,
            HokenRibId = Guid.NewGuid(),
            AbonnementId = Guid.NewGuid(),
            PrelevementDate = DateTimeOffset.UtcNow.Date.AddDays(5)
        };

        _liensPrelevementCbMock
            .Setup(s => s.GetLienByTransactionIdAsync(transaction.Id, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Test lien error"));

        // Act
        var act = () => _service.CancelPaymentOrder(transaction, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de l'annulation du paymentOrder."));
        Assert.That(ex.InnerException, Is.TypeOf<InvalidOperationException>());
    }

    #endregion

    #region CheckIfExist

    [Test]
    public void CheckIfExist_Should_Wrap_Unexpected_Exception_From_LienService()
    {
        // Arrange
        var transactionId = Guid.NewGuid();

        // On renvoie une erreur "non standard" pour vérifier le wrap
        _liensCbMock
            .Setup(s => s.GetLienByTransactionIdAsync(transactionId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Test lien error"));

        // Act
        var act = () => _service.CheckIfExist(transactionId, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la vérification de l'existance du payment order ."));
        Assert.That(ex.InnerException, Is.Not.Null);
        Assert.That(ex.InnerException!.InnerException, Is.TypeOf<InvalidOperationException>());
        Assert.That(ex.InnerException!.InnerException!.Message, Is.EqualTo("Test lien error"));
    }

    [Test]
    public void CheckIfExist_Should_Wrap_Unexpected_Exception_From_LienPrelevementService()
    {
        // Arrange
        var transactionId = Guid.NewGuid();

        // Lien CB trouvé normalement
        _liensCbMock
            .Setup(s => s.GetLienByTransactionIdAsync(transactionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LienSystempayTransactionCB
            {
                ModuleId = transactionId,
                SystempayId = "SYS-CB-123"
            });

        // Lien prélèvement CB renvoie une erreur "non standard"
        _liensPrelevementCbMock
            .Setup(s => s.GetLienByTransactionIdAsync(transactionId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Prelevement lien error"));

        // Act
        var act = () => _service.CheckIfExist(transactionId, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la vérification de l'existance du payment order ."));
        Assert.That(ex.InnerException, Is.Not.Null);
        Assert.That(ex.InnerException!.InnerException, Is.TypeOf<InvalidOperationException>());
        Assert.That(ex.InnerException!.InnerException!.Message, Is.EqualTo("Prelevement lien error"));
    }

    #endregion

    #region Abonnements : Create / Get / Cancel / Update

    [Test]
    public void CreateSubscription_Should_Throw_When_EffectDate_After_FinDate()
    {
        // Arrange
        var debut = new DateTimeOffset(2025, 1, 15, 0, 0, 0, TimeSpan.Zero);
        var fin = debut.AddDays(5); // plus tôt que la date d'effet (M+1)

        var abonnementId = Guid.NewGuid();

        var abonnement = new Abonnement
        {
            Id = abonnementId,
            Frequence = AbonnementFrequence.Mensuel,
            DebutDate = debut,
            FinDate = fin,
            MontantRecurrent = 10000,
            PrelevementJour = debut.Day
        };

        const string alias = "ALIAS-TEST";

        // Act
        var act = () => _service.CreateSubscription(abonnement, alias, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la création de l'abonnement."));
        Assert.That(ex.InnerException, Is.TypeOf<ArgumentException>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Un abonnement doit contenir plus d'une échéance à payer."));
    }

    [Test]
    public void GetSubscription_Should_Wrap_Exception_When_LienService_Fails()
    {
        // Arrange
        var abonnementId = Guid.NewGuid();

        _liensAbonnementsMock
            .Setup(s => s.GetLienByAbonnementIdAsync(abonnementId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Test lien error"));

        // Act
        var act = () => _service.GetSubscription(abonnementId, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la récupération de la subscription."));
        Assert.That(ex.InnerException, Is.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void CancelSubscription_Should_Wrap_Exception_When_LienService_Fails()
    {
        // Arrange
        var abonnementId = Guid.NewGuid();

        _liensAbonnementsMock
            .Setup(s => s.GetLienByAbonnementIdAsync(abonnementId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Test lien error"));

        // Act
        var act = () => _service.CancelSubscription(abonnementId, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de l'annulation de la subscription."));
        Assert.That(ex.InnerException, Is.TypeOf<InvalidOperationException>());
    }

    [Test]
    public void UpdateSubscription_Should_Wrap_Exception_From_CancelSubscription()
    {
        // Arrange
        var debut = new DateTimeOffset(2025, 1, 15, 0, 0, 0, TimeSpan.Zero);
        var fin = debut.AddMonths(6);

        var abonnementId = Guid.NewGuid();

        var abonnement = new Abonnement
        {
            Id = abonnementId,
            Frequence = AbonnementFrequence.Mensuel,
            DebutDate = debut,
            FinDate = fin,
            MontantRecurrent = 10000,
            PrelevementJour = debut.Day
        };

        const string alias = "ALIAS-TEST";

        // On force la première étape (CancelSubscription) à échouer
        _liensAbonnementsMock
            .Setup(s => s.GetLienByAbonnementIdAsync(abonnementId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Test lien error"));

        // Act
        var act = () => _service.UpdateSubscription(abonnement, alias, CancellationToken.None);

        // Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await act());
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo("Erreur lors de la mise à jour de la subscription."));
        Assert.That(ex.InnerException, Is.Not.Null);
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Erreur lors de l'annulation de la subscription."));
        Assert.That(ex.InnerException!.InnerException, Is.TypeOf<InvalidOperationException>());
    }

    #endregion

    #region Private helpers : CalculateEffectDate / FormatFrequency

    [Test]
    public void CalculateEffectDate_Should_Add_One_Month_For_Mensuel()
    {
        // Arrange
        var debut = new DateTimeOffset(2025, 1, 15, 0, 0, 0, TimeSpan.Zero);

        // Act
        var result = InvokePrivate<DateTimeOffset>(
            _service,
            "CalculateEffectDate",
            AbonnementFrequence.Mensuel,
            debut);

        // Assert
        var expected = new DateTimeOffset(2025, 2, 15, 0, 0, 0, TimeSpan.Zero);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void CalculateEffectDate_Should_Handle_Year_Change_For_Mensuel()
    {
        // Arrange
        var debut = new DateTimeOffset(2025, 12, 10, 0, 0, 0, TimeSpan.Zero);

        // Act
        var result = InvokePrivate<DateTimeOffset>(
            _service,
            "CalculateEffectDate",
            AbonnementFrequence.Mensuel,
            debut);

        // Assert
        var expected = new DateTimeOffset(2026, 1, 10, 0, 0, 0, TimeSpan.Zero);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void CalculateEffectDate_Should_Add_Four_Months_For_Trimestriel_With_Year_Rollover()
    {
        // Arrange
        var debut = new DateTimeOffset(2025, 10, 5, 0, 0, 0, TimeSpan.Zero);

        // Act
        var result = InvokePrivate<DateTimeOffset>(
            _service,
            "CalculateEffectDate",
            AbonnementFrequence.Trimestriel,
            debut);

        // Assert
        var expected = new DateTimeOffset(2026, 2, 5, 0, 0, 0, TimeSpan.Zero);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void CalculateEffectDate_Should_Add_Six_Months_For_Semestriel_With_Year_Rollover()
    {
        // Arrange
        var debut = new DateTimeOffset(2025, 9, 1, 0, 0, 0, TimeSpan.Zero);

        // Act
        var result = InvokePrivate<DateTimeOffset>(
            _service,
            "CalculateEffectDate",
            AbonnementFrequence.Semestriel,
            debut);

        // Assert
        var expected = new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void CalculateEffectDate_Should_Add_One_Year_For_Annuel()
    {
        // Arrange
        var debut = new DateTimeOffset(2025, 3, 20, 0, 0, 0, TimeSpan.Zero);

        // Act
        var result = InvokePrivate<DateTimeOffset>(
            _service,
            "CalculateEffectDate",
            AbonnementFrequence.Annuel,
            debut);

        // Assert
        var expected = new DateTimeOffset(2026, 3, 20, 0, 0, 0, TimeSpan.Zero);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void FormatFrequency_Should_Return_Expected_RRule_For_Mensuel()
    {
        // Arrange
        var fin = new DateTimeOffset(2025, 12, 31, 0, 0, 0, TimeSpan.Zero);
        const int jour = 15;

        // Act
        var result = InvokePrivate<string>(
            _service,
            "FormatFrequency",
            AbonnementFrequence.Mensuel,
            fin,
            jour);

        // Assert
        Assert.That(
            result,
            Is.EqualTo("RRULE:FREQ=MONTHLY;INTERVAL=1;BYMONTHDAY=15;UNTIL=20251231T000000Z;"));
    }

    [Test]
    public void FormatFrequency_Should_Return_Expected_RRule_For_Trimestriel()
    {
        // Arrange
        var fin = new DateTimeOffset(2025, 12, 31, 0, 0, 0, TimeSpan.Zero);
        const int jour = 5;

        // Act
        var result = InvokePrivate<string>(
            _service,
            "FormatFrequency",
            AbonnementFrequence.Trimestriel,
            fin,
            jour);

        // Assert
        Assert.That(
            result,
            Is.EqualTo("RRULE:FREQ=MONTHLY;INTERVAL=4;BYMONTHDAY=5;UNTIL=20251231T000000Z;"));
    }

    [Test]
    public void FormatFrequency_Should_Return_Expected_RRule_For_Semestriel()
    {
        // Arrange
        var fin = new DateTimeOffset(2025, 12, 31, 0, 0, 0, TimeSpan.Zero);
        const int jour = 20;

        // Act
        var result = InvokePrivate<string>(
            _service,
            "FormatFrequency",
            AbonnementFrequence.Semestriel,
            fin,
            jour);

        // Assert
        Assert.That(
            result,
            Is.EqualTo("RRULE:FREQ=MONTHLY;INTERVAL=6;BYMONTHDAY=20;UNTIL=20251231T000000Z;"));
    }

    [Test]
    public void FormatFrequency_Should_Return_Expected_RRule_For_Annuel()
    {
        // Arrange
        var fin = new DateTimeOffset(2025, 12, 31, 0, 0, 0, TimeSpan.Zero);
        const int jour = 1;

        // Act
        var result = InvokePrivate<string>(
            _service,
            "FormatFrequency",
            AbonnementFrequence.Annuel,
            fin,
            jour);

        // Assert
        Assert.That(
            result,
            Is.EqualTo("RRULE:FREQ=YEARLY;INTERVAL=1;BYMONTHDAY=1;UNTIL=20251231T000000Z;"));
    }

    [Test]
    public void FormatFrequency_Should_Throw_For_Unknown_Frequency()
    {
        // Arrange
        var fin = new DateTimeOffset(2025, 12, 31, 0, 0, 0, TimeSpan.Zero);
        const int jour = 10;

        // Act
        var ex = Assert.Throws<TargetInvocationException>(() =>
            InvokePrivate<string>(
                _service,
                "FormatFrequency",
                (AbonnementFrequence)999, // valeur invalide
                fin,
                jour));

        // Assert
        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.InnerException, Is.Not.Null);
        Assert.That(ex.InnerException, Is.TypeOf<Exception>());
        Assert.That(ex.InnerException!.Message, Is.EqualTo("Cette fréquence n'existe pas"));
    }

    #endregion

    #region Private reflection helper

    private static T InvokePrivate<T>(object instance, string methodName, params object[] args)
    {
        var type = instance.GetType();
        var method = type.GetMethod(
            methodName,
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.That(method, Is.Not.Null, $"Méthode privée '{methodName}' introuvable sur {type.FullName}.");

        var result = method!.Invoke(instance, args);
        return (T)result!;
    }

    #endregion
}
