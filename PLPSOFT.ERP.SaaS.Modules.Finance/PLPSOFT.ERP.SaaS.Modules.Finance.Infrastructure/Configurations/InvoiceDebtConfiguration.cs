using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Entities;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Infrastructure.Configurations;

public class InvoiceDebtConfiguration : IEntityTypeConfiguration<InvoiceDebt>
{
    public void Configure(EntityTypeBuilder<InvoiceDebt> builder)
    {
        builder.ToTable("InvoiceDebts");
        builder.HasKey(x => new { x.RefTypeID, x.RefID });

        builder.Property(x => x.InvoiceAmount).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(x => x.PaidAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(x => x.RemainingAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("SYSDATETIME()");
    }
}