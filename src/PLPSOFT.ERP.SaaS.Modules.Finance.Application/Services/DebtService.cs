using PLPSOFT.ERP.SaaS.Modules.Finance.Application.DTOs;
using PLPSOFT.ERP.SaaS.Modules.Finance.Application.Interfaces;
using PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Interfaces;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Application.Services;

public class DebtService : IDebtService
{
    private readonly IFinanceUnitOfWork _uow;

    public DebtService(IFinanceUnitOfWork uow) => _uow = uow;

    public async Task<List<PartyDebtDto>> GetPartyDebtSummaryAsync(long companyId, string partyTypeFilter)
    {
        var rows = await _uow.Debts.GetPartyDebtSummaryAsync(companyId, partyTypeFilter);
        return rows.Select(r => new PartyDebtDto
        {
            PartyID = r.PartyID,
            PartyName = r.PartyName,
            PartyType = r.PartyType,
            TotalInvoiceAmount = r.TotalInvoiceAmount,
            TotalPaidAmount = r.TotalPaidAmount,
            TotalDebtAmount = r.TotalDebtAmount,
            LastCalculatedAt = r.LastCalculatedAt
        }).ToList();
    }

    public async Task<List<AgingReportDto>> GetAgingReportAsync(long companyId, string partyTypeFilter)
    {
        var rows = await _uow.Debts.GetAgingReportAsync(companyId, partyTypeFilter);
        return rows.Select(r => new AgingReportDto
        {
            PartyID = r.PartyID,
            PartyName = r.PartyName,
            PartyType = r.PartyType,
            InDueDate = r.InDueDate,
            Overdue_1_30 = r.Overdue_1_30,
            Overdue_31_60 = r.Overdue_31_60,
            Overdue_61_90 = r.Overdue_61_90,
            Overdue_90Plus = r.Overdue_90Plus,
            NoDueDate = r.NoDueDate,
            Total = r.Total
        }).ToList();
    }
}
