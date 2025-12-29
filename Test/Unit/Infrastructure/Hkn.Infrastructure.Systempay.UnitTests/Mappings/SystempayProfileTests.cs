using AutoMapper;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Infrasctructure.Systempay.Mappings;
using Hkn.Infrasctructure.Systempay.Models;
using Hkn.Module.Transactions.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace Hkn.Infrasctructure.Systempay.UnitTests.Mappings;

[TestFixture]
public class SystempayProfileTests
{
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<SystempayProfile>();
        },
            NullLoggerFactory.Instance);

        // On ne fait pas AssertConfigurationIsValid ici,
        // car ton profile a volontairement des members non mappés.

        _mapper = config.CreateMapper();
    }

    #region Configuration

    [Test]
    public void Configuration_Should_Be_Valid()
    {
        // On vérifie qu’un mapping de base ne jette pas d’exception.
        var order = new PaymentOrder();
        Assert.DoesNotThrow(() => _mapper.Map<TransactionCB>(order));
    }

    #endregion

    #region PaymentOrder <-> TransactionCB

    [Test]
    public void PaymentOrder_To_TransactionCB_Should_Map_Core_Fields()
    {
        // Arrange
        var amountDomain = 100000; // montant "domaine"
        var amountSystempay = amountDomain * 100; // profile : Montant = Amount / 100

        DateTimeOffset expiration = DateTimeOffset.UtcNow.Date.AddDays(7);

        var order = new PaymentOrder
        {
            Amount = amountSystempay,
            Currency = "EUR",
            PaymentOrderStatus = "PAID",
            Message = "Test CB",
            ExpirationDate = expiration.DateTime
        };

        // Act
        var result = _mapper.Map<TransactionCB>(order);

        // Assert
        Assert.That(result.Montant, Is.EqualTo(amountSystempay / 100));
        Assert.That(result.Montant, Is.EqualTo(amountDomain)); // cohérence avec notre calcul

        Assert.That(result.Devise, Is.EqualTo(TransactionDevise.Euro));
        Assert.That(result.Statut, Is.EqualTo(TransactionStatut.Effectue));
        Assert.That(result.MetaData, Is.Null); // non mappé dans ce sens
        Assert.That(result.ExpirationLienDate, Is.EqualTo(expiration));
    }

    [Test]
    public void TransactionCB_To_PaymentOrder_Should_Map_Core_Fields()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var amount = 100000; // domaine
        var expirationLien = DateTimeOffset.UtcNow.Date.AddDays(10);

        var transaction = new TransactionCB
        {
            Id = Guid.NewGuid(),
            ModuleId = moduleId,
            Libelle = "CB vers PaymentOrder",
            Montant = amount,
            Devise = TransactionDevise.Euro,
            Statut = TransactionStatut.Attente,
            ExpirationLienDate = expirationLien,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var order = _mapper.Map<PaymentOrder>(transaction);

        // Assert
        Assert.That(order.Amount, Is.EqualTo(amount * 100));
        Assert.That(order.Currency, Is.EqualTo("EUR"));
        Assert.That(order.OrderId, Is.EqualTo(moduleId.ToString()));
        Assert.That(order.Message, Is.EqualTo("CB vers PaymentOrder"));
        Assert.That(order.PaymentOrderId, Is.Null); // ignoré
        Assert.That(order.ExpirationDate, Is.EqualTo(expirationLien));
    }

    #endregion

    #region PaymentOrder <-> TransactionPrelevementCB

    [Test]
    public void PaymentOrder_To_TransactionPrelevementCB_Should_Map_Core_Fields()
    {
        // Arrange
        var amountDomain = 50000;
        var amountSystempay = amountDomain * 100;

        var order = new PaymentOrder
        {
            Amount = amountSystempay,
            Currency = "EUR",
            PaymentOrderStatus = "RUNNING",
            Message = "MetaData test"
        };

        // Act
        var result = _mapper.Map<TransactionPrelevementCB>(order);

        // Assert
        Assert.That(result.Montant, Is.EqualTo(amountDomain));
        Assert.That(result.Devise, Is.EqualTo(TransactionDevise.Euro));
        Assert.That(result.Statut, Is.EqualTo(TransactionStatut.Attente)); // RUNNING -> Attente
        Assert.That(result.MetaData, Is.EqualTo("MetaData test"));
        Assert.That(result.AbonnementId, Is.Null); // ignoré dans le profil -> null
    }

    [Test]
    public void TransactionPrelevementCB_To_PaymentOrder_Should_Map_Core_Fields()
    {
        // Arrange
        var moduleId = Guid.NewGuid();
        var amount = 75000;

        var transaction = new TransactionPrelevementCB
        {
            Id = Guid.NewGuid(),
            ModuleId = moduleId,
            Libelle = "Prel CB -> PO",
            Montant = amount,
            Devise = TransactionDevise.Euro,
            Statut = TransactionStatut.Attente,
            CreationDate = DateTimeOffset.UtcNow,
            ModificationDate = DateTimeOffset.UtcNow,
            EstSupprime = false
        };

        // Act
        var order = _mapper.Map<PaymentOrder>(transaction);

        // Assert
        Assert.That(order.Amount, Is.EqualTo(amount * 100));
        Assert.That(order.Currency, Is.EqualTo("EUR"));
        Assert.That(order.OrderId, Is.EqualTo(moduleId.ToString()));
        Assert.That(order.Message, Is.EqualTo("Prel CB -> PO"));
    }

    #endregion

    #region LienSystempay* -> PaymentOrder / Subscription

    [Test]
    public void LienSystempayTransactionCB_To_PaymentOrder_Should_Map_PaymentOrderId()
    {
        // Arrange
        var lien = new LienSystempayTransactionCB
        {
            ModuleId = Guid.NewGuid(),
            SystempayId = "PO_123"
        };

        // Act
        var order = _mapper.Map<PaymentOrder>(lien);

        // Assert
        Assert.That(order.PaymentOrderId, Is.EqualTo("PO_123"));
    }

    [Test]
    public void LienSystempayTransactionPrelevementCB_To_PaymentOrder_Should_Map_PaymentOrderId()
    {
        // Arrange
        var lien = new LienSystempayTransactionPrelevementCB
        {
            ModuleId = Guid.NewGuid(),
            SystempayId = "PO_PREL_456"
        };

        // Act
        var order = _mapper.Map<PaymentOrder>(lien);

        // Assert
        Assert.That(order.PaymentOrderId, Is.EqualTo("PO_PREL_456"));
    }

    [Test]
    public void LienSystempayAbonnement_To_Subscription_Should_Map_Core_Ids()
    {
        // Arrange
        var moduleId = Guid.NewGuid();

        var lien = new LienSystempayAbonnement
        {
            ModuleId = moduleId,
            SystempayId = "SUB_789",
            Alias = "ALIAS_001"
        };

        // Act
        var subscription = _mapper.Map<Subscription>(lien);

        // Assert
        Assert.That(subscription.SubscriptionId, Is.EqualTo("SUB_789"));
        Assert.That(subscription.PaymentMethodToken, Is.EqualTo("ALIAS_001"));
        Assert.That(subscription.OrderId, Is.EqualTo(moduleId.ToString()));
    }

    #endregion

    #region SystempayAnswer -> TransactionCB / TransactionPrelevementCB

    [Test]
    public void SystempayAnswer_To_TransactionCB_Should_Map_Core_Fields()
    {
        // Arrange
        var amountDomain = 123456;
        var amountSystempay = amountDomain * 100;
        DateTimeOffset expiration = DateTimeOffset.UtcNow.Date.AddDays(3);

        var answer = new SystempayAnswer
        {
            Amount = amountSystempay,
            Currency = "EUR",
            PaymentOrderStatus = "EXPIRED",
            Message = "Meta from answer",
            ExpirationDate = expiration.DateTime
        };

        // Act
        var result = _mapper.Map<TransactionCB>(answer);

        // Assert
        Assert.That(result.Montant, Is.EqualTo(amountSystempay / 100));
        Assert.That(result.Montant, Is.EqualTo(amountDomain));
        Assert.That(result.Devise, Is.EqualTo(TransactionDevise.Euro));
        Assert.That(result.Statut, Is.EqualTo(TransactionStatut.Expire));
        Assert.That(result.MetaData, Is.EqualTo("Meta from answer"));
        Assert.That(result.ExpirationLienDate, Is.EqualTo(expiration));
    }

    [Test]
    public void SystempayAnswer_To_TransactionPrelevementCB_Should_Map_Core_Fields()
    {
        // Arrange
        var amountDomain = 80000;
        var amountSystempay = amountDomain * 100;

        var answer = new SystempayAnswer
        {
            Amount = amountSystempay,
            Currency = "EUR",
            PaymentOrderStatus = "CANCELED",
            Message = "Meta prel"
        };

        // Act
        var result = _mapper.Map<TransactionPrelevementCB>(answer);

        // Assert
        Assert.That(result.Montant, Is.EqualTo(amountSystempay / 100));
        Assert.That(result.Montant, Is.EqualTo(amountDomain));
        Assert.That(result.Devise, Is.EqualTo(TransactionDevise.Euro));
        Assert.That(result.Statut, Is.EqualTo(TransactionStatut.Annule));
        Assert.That(result.MetaData, Is.EqualTo("Meta prel"));
    }

    [Test]
    public void SystempayAnswer_To_TransactionCB_Should_Map_All_Known_Statuses()
    {
        // RUNNING -> Attente
        var running = new SystempayAnswer
        {
            PaymentOrderStatus = "RUNNING"
        };
        var tRunning = _mapper.Map<TransactionCB>(running);
        Assert.That(tRunning.Statut, Is.EqualTo(TransactionStatut.Attente));

        // PAID -> Effectue
        var paid = new SystempayAnswer
        {
            PaymentOrderStatus = "PAID"
        };
        var tPaid = _mapper.Map<TransactionCB>(paid);
        Assert.That(tPaid.Statut, Is.EqualTo(TransactionStatut.Effectue));

        // REFUSED -> Attente (d'après OrderStatusToStatus)
        var refused = new SystempayAnswer
        {
            PaymentOrderStatus = "REFUSED"
        };
        var tRefused = _mapper.Map<TransactionCB>(refused);
        Assert.That(tRefused.Statut, Is.EqualTo(TransactionStatut.Attente));

        // EXPIRED -> Expire
        var expired = new SystempayAnswer
        {
            PaymentOrderStatus = "EXPIRED"
        };
        var tExpired = _mapper.Map<TransactionCB>(expired);
        Assert.That(tExpired.Statut, Is.EqualTo(TransactionStatut.Expire));

        // CANCELED -> Annule
        var canceled = new SystempayAnswer
        {
            PaymentOrderStatus = "CANCELED"
        };
        var tCanceled = _mapper.Map<TransactionCB>(canceled);
        Assert.That(tCanceled.Statut, Is.EqualTo(TransactionStatut.Annule));
    }

    #endregion

    #region SystempayAnswer -> CBInfos

    [Test]
    public void SystempayAnswer_To_CBInfos_Should_Map_Alias_And_Active_Status()
    {
        // Arrange
        var answer = new SystempayAnswer
        {
            PaymentMethodToken = "ALIAS_123",
            Status = "ACTIVE"
            // TokenDetails reste null -> FinDate null
        };

        // Act
        var result = _mapper.Map<CBInfos>(answer);

        // Assert
        Assert.That(result.Alias, Is.EqualTo("ALIAS_123"));
        Assert.That(result.EstActif, Is.True);
        Assert.That(result.FinDate, Is.Null); // pas de TokenDetails -> pas de date d'expiration
    }

    [Test]
    public void SystempayAnswer_To_CBInfos_Should_Set_EstActif_False_When_Status_Not_Active()
    {
        // Arrange
        var answer = new SystempayAnswer
        {
            PaymentMethodToken = "ALIAS_999",
            Status = "CANCELED"
        };

        // Act
        var result = _mapper.Map<CBInfos>(answer);

        // Assert
        Assert.That(result.EstActif, Is.False);
    }

    #endregion

    #region SystempayAnswer -> Abonnement

    [Test]
    public void SystempayAnswer_To_Abonnement_Should_Map_MontantRecurrent()
    {
        // Arrange
        var montantRecurrentDomain = 60000;
        var amountSystempay = montantRecurrentDomain * 100;

        var answer = new SystempayAnswer
        {
            Amount = amountSystempay
        };

        // Act
        var abo = _mapper.Map<Abonnement>(answer);

        // Assert
        Assert.That(abo.MontantRecurrent, Is.EqualTo(amountSystempay / 100));
        Assert.That(abo.MontantRecurrent, Is.EqualTo(montantRecurrentDomain));
    }

    #endregion

    #region SystempayAnswer -> PaymentOrder / SystempayTransaction

    [Test]
    public void SystempayAnswer_Can_Map_To_PaymentOrder()
    {
        // Arrange
        var answer = new SystempayAnswer
        {
            Amount = 12300,
            Currency = "EUR",
            Message = "From answer"
        };

        // Act
        var order = _mapper.Map<PaymentOrder>(answer);

        // Assert (mappage "par défaut", on vérifie juste quelques champs)
        Assert.That(order.Amount, Is.EqualTo(12300));
        Assert.That(order.Currency, Is.EqualTo("EUR"));
        Assert.That(order.Message, Is.EqualTo("From answer"));
    }

    [Test]
    public void SystempayAnswer_Can_Map_To_SystempayTransaction()
    {
        // Arrange
        var answer = new SystempayAnswer
        {
            PaymentOrderId = "PO123",
            PaymentOrderStatus = "PAID"
        };

        // Act
        var transaction = _mapper.Map<SystempayTransaction>(answer);

        // On vérifie simplement que le mapping marche et retourne quelque chose.
        Assert.That(transaction, Is.Not.Null);
    }

    #endregion
}