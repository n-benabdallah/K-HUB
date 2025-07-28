using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Transactions.Enums;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Infrasctructure.Systempay.Models;
using Hkn.Infrasctructure.Systempay.Settings;
using Hkn.Infrastructure.Systempay.Helpers;
using Hkn.Module.Transactions.Interfaces;
using Hkn.Module.Transactions.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace Hkn.Infrasctructure.Systempay.Services;

public class SystempayService : ISystempayService
{
    private readonly SystempayCredentials _credentials;
    private readonly ILogger<SystempayService> _logger;
    private readonly IMapper _mapper;
    private readonly ILiensSystempayTransactionsCBService _liensSystempayTransactionsCBService;
    private readonly ILiensSystempayTransactionsPrelevementCBService _liensSystempayTransactionsPrelevementCBService;
    private readonly ILiensSystempayAbonnementsService _liensSystempayAbonnementsService;

    public SystempayService(ILogger<SystempayService> logger, IMapper mapper, ILiensSystempayTransactionsCBService liensSystempayTransactionsService, ILiensSystempayTransactionsPrelevementCBService liensSystempayTransactionsPrelevementCBService, ILiensSystempayAbonnementsService liensSystempayAbonnementsService)
    {
        _logger = logger;
        _mapper = mapper;
        _credentials = new SystempayCredentials(SystempaySettings.Username, SystempaySettings.Password);
        _liensSystempayTransactionsCBService = liensSystempayTransactionsService;
        _liensSystempayTransactionsPrelevementCBService = liensSystempayTransactionsPrelevementCBService;
        _liensSystempayAbonnementsService = liensSystempayAbonnementsService;
    }

    private async Task<SystempayAnswer?> GetResultsAsync(string query, JObject data, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentNullException(nameof(query), $"{nameof(SystempayService)}.{nameof(GetResultsAsync)}");

        using HttpClient httpClient = new HttpClient();
        ApiHelper apiHelper = new(httpClient);

        try
        {
            HttpResponseMessage response = await apiHelper.PostAsync(SystempaySettings.ApiBaseUrl + query, data, _credentials.EncodedValue());

            if (response == null)
                return null;

            _ = response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            SystempayResponse? sysresponse = JsonConvert.DeserializeObject<SystempayResponse>(responseBody);

            if (sysresponse == null)
                return null;

            if (sysresponse.Status == SystempayResponse.StatusSuccess)
                return sysresponse.Answer;
            else
                return null;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    public async Task<LienSystempayTransactionCB> CreatePaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            PaymentOrder order = _mapper.Map<PaymentOrder>(transaction);
            order.IpnTargetUrl = "https://"+/*url*/"/transactions/transaction-cb/" + transaction.ModuleId+"/update-status"; // TODO : remplacer le lien une fois en prod

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(order, camelSettings));

            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.ChargeUri + "CreatePaymentOrder", data, cancellationToken);

            LienSystempayTransactionCB lien = new() { ModuleId = transaction.ModuleId, SystempayId = results?.PaymentOrderId, UrlTransaction = results?.PaymentUrl };

            return lien;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la création du paymentOrder.", e);
        }
    }

    public async Task<TransactionCB> UpdatePaymentOrder(TransactionCB newTransaction, CancellationToken cancellationToken = default)
    {   
        try
        {
            LienSystempayTransactionCB lien = await _liensSystempayTransactionsCBService.GetLienByTransactionIdAsync(newTransaction.ModuleId, cancellationToken);
            PaymentOrder newOrder = _mapper.Map<PaymentOrder>(newTransaction);
            newOrder.PaymentOrderId = lien.SystempayId;

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(newOrder, camelSettings));

            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.ChargeUri + "PaymentOrder/Update", data, cancellationToken);

            if (results == null)
            {
                throw new ArgumentException(
                    "La mise à jour du paymentOrder a échoué");
            }

            _ = _mapper.Map(results, newTransaction);

            return newTransaction;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la mise à jour du paymentOrder.", e);
        }
    }

    public async Task<Transaction> GetPaymentOrder(Transaction transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransactionCB lien = await _liensSystempayTransactionsCBService.GetLienByTransactionIdAsync(transaction.ModuleId);

            PaymentOrder order = _mapper.Map<PaymentOrder>(lien);

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(order, camelSettings));

            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.ChargeUri + "PaymentOrder/Get", data, cancellationToken);

            if (results == null)
            {
                throw new ArgumentException(
                    "Ce paymentOrder n'existe pas");
            }

            TransactionCB transactionRes = _mapper.Map<SystempayAnswer, TransactionCB>(results); 

            return transactionRes;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la récupération du paymentOrder.", e);
        }
    }

    public async Task<TransactionCB> CancelPaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransactionCB lien = await _liensSystempayTransactionsCBService.GetLienByTransactionIdAsync(transaction.Id);

            PaymentOrder order = _mapper.Map<PaymentOrder>(lien);

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(order, camelSettings));

            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.ChargeUri + "PaymentOrder/Cancel", data, cancellationToken);

            if (results == null)
            {
                throw new ArgumentException(
                    "Ce paymentOrder n'existe pas");
            }

            _ = _mapper.Map<SystempayAnswer, TransactionCB>(results, transaction);

            return transaction;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de l'annulation du paymentOrder.", e);
        }
    }

    public async Task<TransactionCB> GetTransaction(string transactionId, CancellationToken cancellationToken = default)
    {
        try
        {
            SystempayTransaction transaction = new SystempayTransaction() { Uuid = transactionId };

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(transaction, camelSettings));

            SystempayAnswer? results = await GetResultsAsync("Transaction/Get", data, cancellationToken);

            TransactionCB transactionRes = _mapper.Map<TransactionCB>(results);

            return transactionRes;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la récupération de la SystempayTransaction .", e);
        }
    }

    public async Task<bool> CheckIfExist(Guid transactionId, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransactionCB? lienCb = null;

            try
            {
                lienCb = await _liensSystempayTransactionsCBService.GetLienByTransactionIdAsync(transactionId);
            }
            catch (Exception ex) 
            {
                if (ex.Message != "Erreur lors de la récupération du lien par son Id de Transaction.")
                {
                    throw new Exception("Erreur lors de la vérification de l'existance du payment order .", ex);
                }                
            }


            LienSystempayTransactionPrelevementCB? lienPrelCb = null;
            try
            {
                lienPrelCb = await _liensSystempayTransactionsPrelevementCBService.GetLienByTransactionIdAsync(transactionId);
            }
            catch (Exception ex) 
            {
                if (ex.Message != "Erreur lors de la récupération du lien par son Id de Transaction.")
                {
                    throw new Exception("Erreur lors de la vérification de l'existance du payment order .", ex);
                }                
            }

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(new { PaymentOrderId = lienCb == null ? lienPrelCb?.SystempayId : lienCb.SystempayId }, camelSettings));

            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.ChargeUri + "PaymentOrder/Get", data, cancellationToken);

            if (results == null)
            {
                return false;
            }

            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la vérification de l'existance du payment order .", e);
        }
    }

    public async Task<LienSystempayTransactionPrelevementCB> CreateAliasWithPayment(TransactionPrelevementCB transaction, string email,  CancellationToken cancellationToken = default)
    {
        try
        {
            PaymentOrder order = _mapper.Map<PaymentOrder>(transaction);
            Customer customer = new() { Email = email, Reference = transaction.HokenRibId.ToString() };
            order.Customer = customer;
            order.FormAction = "REGISTER_PAY";
            order.IpnTargetUrl = "https://" +/*url*/"/transactions/transaction-prelevement-cb/" + transaction.ModuleId + "/abonnement"; // TODO : remplacer par le bon lien

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(order, camelSettings));

            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.ChargeUri + "CreatePaymentOrder", data, cancellationToken);

            if (results == null)
            {
                throw new ArgumentException(
                    "La creation du payement n'a pas fonctionné");
            }

            LienSystempayTransactionPrelevementCB lien = new() { ModuleId = transaction.ModuleId, SystempayId = results.PaymentOrderId, UrlTransaction = results.PaymentUrl };

            return lien;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la création du payment.", e);
        }
    }

    public async Task<TransactionPrelevementCB> UpdatePaymentOrder(TransactionPrelevementCB newTransaction, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransactionPrelevementCB lien = await _liensSystempayTransactionsPrelevementCBService.GetLienByTransactionIdAsync(newTransaction.ModuleId, cancellationToken);

            PaymentOrder oldOrder = _mapper.Map<PaymentOrder>(lien);

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(oldOrder, camelSettings));

            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.ChargeUri + "PaymentOrder/Get", data, cancellationToken);

            if (results == null)
            {
                throw new ArgumentException(
                    "Ce paymentOrder n'existe pas");
            }

            PaymentOrder newOrder = _mapper.Map<PaymentOrder>(newTransaction);
            newOrder.PaymentOrderId = lien.SystempayId;
            Customer customer = new() { Email = results.Customer?.Email, Reference = newTransaction.HokenRibId.ToString() };
            newOrder.Customer = customer;
            newOrder.FormAction = "REGISTER_PAY";
            newOrder.IpnTargetUrl = "https://" +/*url*/"/transactions/transaction-prelevement-cb/" + newTransaction.ModuleId + "/abonnement"; // TODO : remplacer par le bon lien

            data = JObject.Parse(JsonConvert.SerializeObject(newOrder, camelSettings));

            results = await GetResultsAsync(SystempaySettings.ChargeUri + "PaymentOrder/Update", data, cancellationToken);

            if (results == null)
            {
                throw new ArgumentException(
                    "La mise à jour du paymentOrder a échoué");
            }

            _ = _mapper.Map(results, newTransaction);

            return newTransaction;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la mise à jour du paymentOrder.", e);
        }
    }

    public async Task<LienSystempayAbonnement> CreateSubscription(Abonnement abonnement, string alias, CancellationToken cancellationToken = default)
    {
        try
        {
            DateTimeOffset effectDate = CalculateEffectDate(abonnement.Frequence, abonnement.DebutDate);

            if (effectDate > abonnement.FinDate)
            {
                // L'abonnement n'a pas lieu d'être, il y avait une seule échéance à payer et elle est passée avec le paiement de création d'alias
                // retourner une erreur ? ou null ? 
                throw new ArgumentException("Un abonnement doit contenir plus d'une échéance à payer.");
            }

            Subscription subscription = new()
            {
                Amount = (int)abonnement.MontantRecurrent * 100,
                Currency = "EUR",
                EffectDate = effectDate.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                PaymentMethodToken = alias,
                Rrule = FormatFrequency(abonnement.Frequence, abonnement.FinDate!.Value, abonnement.PrelevementJour),
                OrderId = abonnement.Id.ToString()
            };

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(subscription, camelSettings));
            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.ChargeUri + "CreateSubscription", data, cancellationToken);

            if (results == null)
            {
                throw new ArgumentException(
                    "La creation de l'abonnement n'a pas fonctionné");
            }

            LienSystempayAbonnement lien = new() { ModuleId = abonnement.Id, SystempayId = results.SubscriptionId, Alias = alias };

            return lien;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la création de l'abonnement.", e);
        }
    }

    public async Task<CBInfos> GetCBInfosByAlias(string alias, CancellationToken cancellationToken = default)
    {
        try
        {
            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(new { paymentMethodToken = alias }, camelSettings));
            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.TokenUri + "Get", data, cancellationToken);

            if (results == null)
            {
                throw new ArgumentException(
                    "Cet alias n'existe pas");
            }

            CBInfos updatedCBInfos = _mapper.Map<SystempayAnswer, CBInfos>(results);

            return updatedCBInfos;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la création de l'alias.", e);
        }
    }

    public async Task<string?> GetAliasByTransactionId(Guid transactionModuleId, CancellationToken cancellationToken = default)
    {
        try
        {
            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(new { orderId = transactionModuleId }, camelSettings));
            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.OrderUri + "Get", data, cancellationToken);

            if (results == null)
            {
                throw new ArgumentException(
                    "Aucun Payment Order ne correspond à cet Id");
            }

            if (results.Transactions == null || results.Transactions.Count == 0)
            {
                throw new ArgumentException(
                    "Aucun paiement n'a encore été effectué pour ce PaymentOrder. L'alias n'existe pas encore.");
            }

            string? alias = results.Transactions.FirstOrDefault(e => e.Status == "PAID" && e.PaymentMethodToken != null)?.PaymentMethodToken;

            return alias;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la récupération de l'alias.", e);
        }
    }

    public async Task<Abonnement> GetSubscription(Guid abonnementId, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayAbonnement lien = await _liensSystempayAbonnementsService.GetLienByAbonnementIdAsync(abonnementId);

            Subscription subscription = _mapper.Map<Subscription>(lien);

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(subscription, camelSettings));

            SystempayAnswer? results = await GetResultsAsync("Subscription/Get", data, cancellationToken);

            Abonnement abonnementRes = _mapper.Map<Abonnement>(results);

            return abonnementRes;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la récupération de la subscription.", e);
        }
    }

    public async Task<TransactionPrelevementCB> CancelPaymentOrder(TransactionPrelevementCB transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransactionPrelevementCB lien = await _liensSystempayTransactionsPrelevementCBService.GetLienByTransactionIdAsync(transaction.Id);

            PaymentOrder order = _mapper.Map<PaymentOrder>(lien);

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(order, camelSettings));

            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.ChargeUri + "PaymentOrder/Cancel", data, cancellationToken);

            if (results == null)
            {
                throw new ArgumentException(
                    "Ce paymentOrder n'existe pas");
            }

            _ = _mapper.Map<SystempayAnswer, TransactionPrelevementCB>(results, transaction);

            return transaction;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de l'annulation du paymentOrder.", e);
        }
    }

    public async Task<bool> CancelSubscription(Guid abonnementId, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayAbonnement lien = await _liensSystempayAbonnementsService.GetLienByAbonnementIdAsync(abonnementId);

            Subscription subscription = _mapper.Map<Subscription>(lien);

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(subscription, camelSettings));

            SystempayAnswer? results = await GetResultsAsync("Subscription/Cancel", data, cancellationToken);

            if (results == null || results.ResponseCode != 0 )
            {
                throw new ArgumentException(
                    "L'annulation de la subscription n'a pas fonctionné");
            }

            lien = await _liensSystempayAbonnementsService.DeleteLienSystempayAbonnementAsync(lien.ModuleId, lien.SystempayId);

            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de l'annulation de la subscription.", e);
        }
    }

    public async Task<LienSystempayAbonnement> UpdateSubscription(Abonnement abonnement, string alias, CancellationToken cancellationToken = default)
    {
        try
        {
            _ = await CancelSubscription(abonnement.Id, cancellationToken);

            LienSystempayAbonnement lien = await CreateSubscription(abonnement, alias, cancellationToken : cancellationToken);

            return lien;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la mise à jour de la subscription.", e);
        }
    }

    private string FormatFrequency(AbonnementFrequence frequence, DateTimeOffset finDate, int prelevementJour)
    {
        switch(frequence)
        {
            case (AbonnementFrequence.Mensuel):
                return "RRULE:FREQ=MONTHLY;INTERVAL=1;BYMONTHDAY="+prelevementJour+";UNTIL="+ new DateTimeOffset(finDate.Year, finDate.Month, finDate.Day, 0, 0, 0, finDate.Offset).ToString("yyyyMMdd'T'HHmmss'Z'")+";";
            case (AbonnementFrequence.Trimestriel):
                return "RRULE:FREQ=MONTHLY;INTERVAL=4;BYMONTHDAY="+prelevementJour+";UNTIL="+ new DateTimeOffset(finDate.Year, finDate.Month, finDate.Day, 0, 0, 0, finDate.Offset).ToString("yyyyMMdd'T'HHmmss'Z'")+";";
            case (AbonnementFrequence.Semestriel):
                return "RRULE:FREQ=MONTHLY;INTERVAL=6;BYMONTHDAY="+prelevementJour+";UNTIL="+ new DateTimeOffset(finDate.Year, finDate.Month, finDate.Day, 0, 0, 0, finDate.Offset).ToString("yyyyMMdd'T'HHmmss'Z'")+";";
            case (AbonnementFrequence.Annuel):
                return "RRULE:FREQ=YEARLY;INTERVAL=1;BYMONTHDAY="+prelevementJour+";UNTIL="+ new DateTimeOffset(finDate.Year, finDate.Month, finDate.Day, 0, 0, 0, finDate.Offset).ToString("yyyyMMdd'T'HHmmss'Z'")+";";
            default:
                throw new Exception("Cette fréquence n'existe pas");
        }
    }

    private DateTimeOffset CalculateEffectDate(AbonnementFrequence frequence, DateTimeOffset debutDate)
    {
        int annee = debutDate.Year;
        int mois = debutDate.Month;
        int jour = debutDate.Day;

        switch (frequence)
        {
            case (AbonnementFrequence.Mensuel):
                mois += 1;
                mois %= 12;
                if (mois == 0)
                    mois = 12;
                if (mois == 1)
                    annee += 1;
                break;
            case (AbonnementFrequence.Trimestriel):
                mois += 4;
                mois %= 12;
                if (mois == 0)
                    mois = 12;
                if (mois <= 4)
                    annee += 1;
                break;
            case (AbonnementFrequence.Semestriel):
                mois += 6;
                mois %= 12;
                if (mois == 0)
                    mois = 12;
                if (mois <= 6)
                    annee += 1;
                break;
            case (AbonnementFrequence.Annuel):
                annee += 1;
                break;
        }

        return new DateTimeOffset(annee, mois, jour, 0, 0, 0, debutDate.Offset);
    }
}