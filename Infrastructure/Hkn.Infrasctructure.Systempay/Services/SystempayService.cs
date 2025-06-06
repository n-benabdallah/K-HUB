using AutoMapper;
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

public class SystempayService : ITransactionsCBService
{
    private readonly SystempayCredentials _credentials;

    private readonly ILogger<SystempayService> _logger;
    private readonly IMapper _mapper;
    private readonly ILiensSystempayTransactionsService _liensSystempayTransactionsService;

    public SystempayService(ILogger<SystempayService> logger, IMapper mapper, ILiensSystempayTransactionsService liensSystempayTransactionsService)
    {
        _logger = logger;
        _mapper = mapper;
        _credentials = new SystempayCredentials(SystempaySettings.Username, SystempaySettings.Password);
        _liensSystempayTransactionsService = liensSystempayTransactionsService;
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

    public async Task<LienSystempayTransaction> CreatePaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            PaymentOrder order = _mapper.Map<PaymentOrder>(transaction);
            order.IpnTargetUrl = "https://"+/*url*/"/transactions/transaction-cb/" + transaction.ModuleId+"/update-status"; // TODO : remplacer le lien une fois en prod

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(order, camelSettings));

            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.ChargeUri + "CreatePaymentOrder", data, cancellationToken);

            LienSystempayTransaction lien = new() { ModuleId = transaction.ModuleId, SystempayId = results?.PaymentOrderId, UrlTransaction = results?.PaymentUrl };

            return lien;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception("Erreur lors de la création du paymentOrder.", e);
        }
    }

    public async Task<TransactionCB> UpdatePaymentOrder(TransactionCB newTransaction, string paymentOrderId, CancellationToken cancellationToken = default)
    {   
        try
        {
            PaymentOrder newOrder = _mapper.Map<PaymentOrder>(newTransaction);
            newOrder.PaymentOrderId = paymentOrderId;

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

    public async Task<TransactionCB> GetPaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default)
    {
        try
        {
            LienSystempayTransaction lien = await _liensSystempayTransactionsService.GetLienByTransactionIdAsync(transaction.ModuleId);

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
            LienSystempayTransaction lien = await _liensSystempayTransactionsService.GetLienByTransactionIdAsync(transaction.Id);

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
            //LienSystempayTransaction lien = await _liensSystempayTransactionsService.GetLienByTransactionIdAsync(transactionId);

            //PaymentOrder order = _mapper.Map<PaymentOrder>(lien);

            JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            JObject data = JObject.Parse(JsonConvert.SerializeObject(new { PaymentOrderId = transactionId }, camelSettings));

            SystempayAnswer? results = await GetResultsAsync(SystempaySettings.ChargeUri + "PaymentOrder/Cancel", data, cancellationToken);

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
}
