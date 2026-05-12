namespace PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Interfaces;

public interface IDebtRepository
{
    Task<List<PartyDebtSummary>> GetPartyDebtSummaryAsync(long companyId, string partyTypeFilter);
    Task<List<AgingRow>> GetAgingReportAsync(long companyId, string partyTypeFilter);
}

public class PartyDebtSummary
{
    public long PartyID { get; set; }
    public string PartyName { get; set; } = string.Empty;
    public string PartyType { get; set; } = string.Empty;
    public decimal TotalInvoiceAmount { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public decimal TotalDebtAmount { get; set; }
    public DateTime LastCalculatedAt { get; set; }
}

public class AgingRow
{
    public long PartyID { get; set; }
    public string PartyName { get; set; } = string.Empty;
    public string PartyType { get; set; } = string.Empty;
    public decimal InDueDate { get; set; }
    public decimal Overdue_1_30 { get; set; }
    public decimal Overdue_31_60 { get; set; }
    public decimal Overdue_61_90 { get; set; }
    public decimal Overdue_90Plus { get; set; }
    public decimal NoDueDate { get; set; }
    public decimal Total { get; set; }
}
