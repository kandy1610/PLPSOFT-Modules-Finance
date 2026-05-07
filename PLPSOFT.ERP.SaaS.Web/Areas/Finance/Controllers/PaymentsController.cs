using Microsoft.AspNetCore.Mvc;
using PLPSOFT.ERP.SaaS.Modules.Finance.Application.DTOs;
using PLPSOFT.ERP.SaaS.Modules.Finance.Application.Interfaces;
using PLPSOFT.ERP.SaaS.Modules.Finance.Infrastructure.Persistence;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace PLPSOFT.ERP.SaaS.Web.Areas.Finance.Controllers
{
    [Area("Finance")]
    public class PaymentsController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly IFinanceDbContext _context;

        public PaymentsController(IPaymentService paymentService, IFinanceDbContext context)
        {
            _paymentService = paymentService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var payments = await _context.Payments
                .OrderByDescending(x => x.CreatedAt)
                .Take(100)
                .ToListAsync();
            return View(payments);
        }

        public IActionResult Create()
        {
            return View(new CreatePaymentRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePaymentRequest request)
        {
            if (ModelState.IsValid)
            {
                await _paymentService.CreatePaymentAsync(request);
                return RedirectToAction(nameof(Index));
            }
            return View(request);
        }

        public async Task<IActionResult> Print(long id)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(x => x.PaymentID == id);
            
            if (payment == null) return NotFound();

            return View(payment);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(long id)
        {
            // Trong thực tế sẽ lấy UserID từ Claims
            long currentUserId = 1; 
            await _paymentService.CancelPaymentAsync(id, currentUserId);
            return RedirectToAction(nameof(Index));
        }
    }
}
