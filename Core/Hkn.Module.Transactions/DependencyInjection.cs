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
        _ = services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());  //_ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.AddScoped<ITransactionsService, TransactionsService>();
        _ = services.AddScoped<ILiensSystempayTransactionsCBService, LiensSystempayTransactionsCBService>();
        _ = services.AddScoped<ILiensSystempayTransactionsPrelevementCBService, LiensSystempayTransactionsPrelevementCBService>();
        _ = services.AddScoped<ILotPrelevementsService, LotPrelevementsService>();
        _ = services.AddScoped<ILotVirementsService, LotVirementsService>();
        _ = services.AddScoped<IMandatsService, MandatsService>();
        _ = services.AddScoped<ITransactionsRibService, TransactionsRibService>();
        _ = services.AddScoped<IAbonnementsService, AbonnementsService>();
        _ = services.AddScoped<ICBInfosService, CBInfosService>();
        _ = services.AddScoped<ILiensSystempayAbonnementsService, LiensSystempayAbonnementsService>();

        return services;
    }
}
