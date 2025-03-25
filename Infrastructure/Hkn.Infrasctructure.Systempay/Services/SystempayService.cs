using AutoMapper;
using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Application.Modules.Transactions.Models;
using Hkn.Infrasctructure.Systempay.Models;
using Hkn.Infrasctructure.Systempay.Settings;
using Hkn.Infrastructure.Systempay.Helpers;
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
                return sysresponse.Answer;//.AsOrdrePaiementDto();
            else
                return null;

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    public async Task<TransactionCB?> CreatePaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default)
    {

        //if (string.IsNullOrWhiteSpace(OrderId))
        //    throw new ArgumentNullException(nameof(OrderId), $"{nameof(SystempayService)}.{nameof(CreatePaymentOrder)}");

        PaymentOrder order = _mapper.Map<PaymentOrder>(transaction);

        try
        {
            PaymentOrder? results = await GetResultsAsync(SystempaySettings.ChargeUri + "CreatePaymentOrder", order, cancellationToken);

            //_mapper.Map<PaymentOrder, TransactionCB>(results, transaction);
            return _mapper.Map<PaymentOrder, TransactionCB>(results, transaction);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }
}
