using Hkn.Application.Modules.Transactions.Interfaces;
using Hkn.Module.Mandats.Services;
using Hkn.Module.Transactions.Interfaces;
using Hkn.Module.Transactions.Services;
using Hkn.Module.TransactionsRib.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Hkn.Module.Transactions;

public static class DependencyInjection
{
    public static IServiceCollection AddModuleTransactions(this IServiceCollection services)
    {
        _ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddScoped<ITransactionsService, TransactionsService>();
        _ = services.AddScoped<ILiensSystempayTransactionsService, LiensSystempayTransactionsService>();
        _ = services.AddScoped<ILotPrelevementsService, LotPrelevementsService>();
        _ = services.AddScoped<ILotVirementsService, LotVirementsService>();
        _ = services.AddScoped<IMandatsService, MandatsService>();
        _ = services.AddScoped<ITransactionsRibService, TransactionsRibService>();

        return services;
    }
}
