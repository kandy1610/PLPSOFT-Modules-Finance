using Microsoft.AspNetCore.Mvc;
using PLPSOFT.ERP.SaaS.Modules.Finance.Application.Interfaces;
using PLPSOFT.ERP.SaaS.Modules.Finance.Web.Areas.Finance.ViewModels;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Web.Areas.Finance.Controllers;

[Area("Finance")]
public class InvoiceDebtsController : Controller
{
    private readonly IDebtService _debtService;

    public InvoiceDebtsController(IDebtService debtService) => _debtService = debtService;

    public async Task<IActionResult> DebtReport(long companyId = 1, string partyType = "ALL")
    {
        var vm = new DebtReportViewModel
        {
            CompanyID = companyId,
            PartyTypeFilter = partyType,
            PartyDebts = await _debtService.GetPartyDebtSummaryAsync(companyId, partyType),
            AgingReport = await _debtService.GetAgingReportAsync(companyId, partyType)
        };

        return View(vm);
    }
}
