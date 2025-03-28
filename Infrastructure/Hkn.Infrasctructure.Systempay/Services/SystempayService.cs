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
    public SystempayService(ILogger<SystempayService> logger, IMapper mapper)
    {
        _logger = logger;
        _mapper = mapper;
        _credentials = new SystempayCredentials(SystempaySettings.Username, SystempaySettings.Password);
    }

    private async Task<PaymentOrder?> GetResultsAsync(string query, PaymentOrder paymentOrder, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentNullException(nameof(query), $"{nameof(SystempayService)}.{nameof(GetResultsAsync)}");

        JsonSerializerSettings camelSettings = new() { ContractResolver = new CamelCasePropertyNamesContractResolver() };
        JObject data = JObject.Parse(JsonConvert.SerializeObject(paymentOrder, camelSettings));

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

    public async Task<LienSystempayTransaction?> CreatePaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default)
    {
        PaymentOrder order = _mapper.Map<PaymentOrder>(transaction);

        try
        {
            PaymentOrder? results = await GetResultsAsync(SystempaySettings.ChargeUri + "CreatePaymentOrder", order, cancellationToken);

            LienSystempayTransaction lien = new() { ModuleId = transaction.ModuleId, SystempayId = results.PaymentOrderId, UrlTransaction = results.PaymentUrl };

            return lien;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    public async Task<TransactionCB?> UpdatePaymentOrder(TransactionCB newTransaction, string paymentOrderId, CancellationToken cancellationToken = default)
    {
        PaymentOrder newOrder = _mapper.Map<PaymentOrder>(newTransaction);
        newOrder.PaymentOrderId = paymentOrderId;

        try
        {
            PaymentOrder? results = await GetResultsAsync(SystempaySettings.ChargeUri + "PaymentOrder/Update", newOrder, cancellationToken);

            TransactionCB updatedTransaction = _mapper.Map<TransactionCB>(results);

            return updatedTransaction;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    public async Task<TransactionCB?> GetPaymentOrder(LienSystempayTransaction lien, CancellationToken cancellationToken = default)
    {
        PaymentOrder order = _mapper.Map<PaymentOrder>(lien);
        try
        {
            PaymentOrder? results = await GetResultsAsync(SystempaySettings.ChargeUri + "PaymentOrder/Get", order, cancellationToken);

            TransactionCB transaction = _mapper.Map<TransactionCB>(results);

            return transaction;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    public async Task<TransactionCB?> CancelPaymentOrder(LienSystempayTransaction lien, CancellationToken cancellationToken = default)
    {
        PaymentOrder order = _mapper.Map<PaymentOrder>(lien);
        try
        {
            PaymentOrder? results = await GetResultsAsync(SystempaySettings.ChargeUri + "PaymentOrder/Cancel", order, cancellationToken);

            TransactionCB transaction = _mapper.Map<TransactionCB>(results);

            return transaction;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }
}
