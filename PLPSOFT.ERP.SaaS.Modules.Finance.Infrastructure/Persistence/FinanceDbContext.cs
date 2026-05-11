using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PLPSOFT.ERP.SaaS.Modules.Finance.Application.Interfaces;
using PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Entities;
using PLPSOFT.ERP.SaaS.Modules.Finance.Infrastructure.Persistence.Configurations;
using System.Threading;
using System.Threading.Tasks;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Infrastructure.Persistence
{
    public class FinanceDbContext : DbContext, IFinanceDbContext
    {
        public FinanceDbContext(DbContextOptions<FinanceDbContext> options) : base(options)
        {
        }

        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<InvoiceDebt> InvoiceDebts { get; set; } = null!;
        public DbSet<PaymentInvoiceApply> PaymentInvoiceApplies { get; set; } = null!;
        public DbSet<CustomerSupplierLedger> CustomerSupplierLedger { get; set; } = null!;
        public DbSet<PartyDebt> PartyDebts { get; set; } = null!;

        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            return await Database.BeginTransactionAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Áp dụng tất cả cấu hình từ assembly này
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinanceDbContext).Assembly);
        }
    }
}
