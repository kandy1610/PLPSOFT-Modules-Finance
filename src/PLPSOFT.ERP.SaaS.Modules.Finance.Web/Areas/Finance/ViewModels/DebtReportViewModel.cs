using PLPSOFT.ERP.SaaS.Modules.Finance.Application.DTOs;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Web.Areas.Finance.ViewModels;

public class DebtReportViewModel
{
    public List<PartyDebtDto> PartyDebts { get; set; } = new();
    public List<AgingReportDto> AgingReport { get; set; } = new();
    public long CompanyID { get; set; }
    public string PartyTypeFilter { get; set; } = "ALL";
}
