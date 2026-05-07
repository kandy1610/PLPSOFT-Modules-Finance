using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Application.Interfaces
{
    public interface IFinanceDbContext
    {
        DatabaseFacade Database { get; }
        DbSet<Payment> Payments { get; }
        DbSet<InvoiceDebt> InvoiceDebts { get; }
        DbSet<PaymentInvoiceApply> PaymentInvoiceApplies { get; }
        DbSet<CustomerSupplierLedger> CustomerSupplierLedger { get; }
        DbSet<PartyDebt> PartyDebts { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    }
}
