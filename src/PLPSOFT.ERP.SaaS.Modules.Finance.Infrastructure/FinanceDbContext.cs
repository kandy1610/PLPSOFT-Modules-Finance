using Microsoft.EntityFrameworkCore;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Infrastructure;

public class FinanceDbContext : DbContext
{
    public FinanceDbContext(DbContextOptions<FinanceDbContext> options) : base(options)
    {
    }
}
