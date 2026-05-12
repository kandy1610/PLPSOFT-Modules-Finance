using Microsoft.Extensions.DependencyInjection;
using PLPSOFT.ERP.SaaS.Modules.Finance.Application.Interfaces;
using PLPSOFT.ERP.SaaS.Modules.Finance.Application.Services;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddFinanceApplication(this IServiceCollection services)
    {
        services.AddScoped<IDebtService, DebtService>();
        return services;
    }
}
