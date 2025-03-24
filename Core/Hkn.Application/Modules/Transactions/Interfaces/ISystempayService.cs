using Hkn.Application.Modules.Transactions.Models;

namespace Hkn.Application.Modules.Transactions.Interfaces;

public interface ISystempayService
{
    Task<TransactionCB?> CreatePaymentOrder(TransactionCB transaction, CancellationToken cancellationToken = default);
}
