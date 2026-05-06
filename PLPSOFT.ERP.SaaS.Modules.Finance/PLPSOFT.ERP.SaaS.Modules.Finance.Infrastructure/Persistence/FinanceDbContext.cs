using Microsoft.EntityFrameworkCore;
using PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Entities;
using PLPSOFT.ERP.SaaS.Modules.Finance.Infrastructure.Configurations;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Infrastructure.Persistence;

public class FinanceDbContext : DbContext
{
    public FinanceDbContext(DbContextOptions<FinanceDbContext> options) : base(options)
    {
    }

    public DbSet<InvoiceDebt> InvoiceDebts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new InvoiceDebtConfiguration());
    }
}