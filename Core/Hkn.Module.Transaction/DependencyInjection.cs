using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Module.Transactions.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hkn.Module.Transactions;

public static class DependencyInjection
{
    public static IServiceCollection AddModuleTransactions(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddScoped<ITransactionsService, TransactionsService>();

        return services;
    }
}
