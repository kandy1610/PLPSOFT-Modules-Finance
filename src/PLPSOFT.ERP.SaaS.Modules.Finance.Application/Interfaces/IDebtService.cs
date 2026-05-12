using PLPSOFT.ERP.SaaS.Modules.Finance.Application.DTOs;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Application.Interfaces;

public interface IDebtService
{
    Task<List<PartyDebtDto>> GetPartyDebtSummaryAsync(long companyId, string partyTypeFilter);
    Task<List<AgingReportDto>> GetAgingReportAsync(long companyId, string partyTypeFilter);
}
