using Microsoft.AspNetCore.Mvc;
using PLPSOFT.ERP.SaaS.Modules.Finance.Application.DTOs;
using PLPSOFT.ERP.SaaS.Modules.Finance.Application.Interfaces;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Controllers;

public class InvoiceDebtsController : Controller
{
    private readonly IInvoiceDebtService _invoiceDebtService;

    public InvoiceDebtsController(IInvoiceDebtService invoiceDebtService)
    {
        _invoiceDebtService = invoiceDebtService;
    }

    public async Task<IActionResult> Index(DebtFilterDto filter)
    {
        var result = await _invoiceDebtService.GetPendingDebtsAsync(filter);
        ViewBag.TotalDebt = result.Items.Sum(x => x.RemainingAmount);
        return View(result.Items);
    }

    public async Task<IActionResult> Details(long refTypeId, long refId)
    {
        var debt = await _invoiceDebtService.GetDebtDetailAsync(refTypeId, refId);
        if (debt == null) return NotFound();
        return View(debt);
    }
}