using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Entities;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Infrastructure.Persistence.Configurations
{
    public class InvoiceDebtConfiguration : IEntityTypeConfiguration<InvoiceDebt>
    {
        public void Configure(EntityTypeBuilder<InvoiceDebt> builder)
        {
            builder.ToTable("InvoiceDebts");
            builder.HasKey(e => new { e.RefTypeID, e.RefID });

            builder.Property(e => e.InvoiceAmount).HasPrecision(18, 2).HasDefaultValue(0);
            builder.Property(e => e.PaidAmount).HasPrecision(18, 2).HasDefaultValue(0);
            builder.Property(e => e.RemainingAmount).HasPrecision(18, 2).HasDefaultValue(0);
            
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("SYSDATETIME()");
        }
    }

    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");
            builder.HasKey(e => e.PaymentID);

            builder.Property(e => e.PaymentCode).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => new { e.CompanyID, e.PaymentCode }).IsUnique();

            builder.Property(e => e.TotalAmount).HasPrecision(18, 2);
            builder.Property(e => e.ExchangeRate).HasPrecision(18, 4);
            builder.Property(e => e.Note).HasMaxLength(500);
            
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("SYSDATETIME()");
        }
    }

    public class PaymentInvoiceApplyConfiguration : IEntityTypeConfiguration<PaymentInvoiceApply>
    {
        public void Configure(EntityTypeBuilder<PaymentInvoiceApply> builder)
        {
            builder.ToTable("PaymentInvoiceApplies");
            builder.HasKey(e => new { e.PaymentID, e.RefTypeID, e.RefID });

            builder.Property(e => e.AppliedAmount).HasPrecision(18, 2);
            builder.Property(e => e.AppliedAt).HasDefaultValueSql("SYSDATETIME()");
        }
    }

    public class CustomerSupplierLedgerConfiguration : IEntityTypeConfiguration<CustomerSupplierLedger>
    {
        public void Configure(EntityTypeBuilder<CustomerSupplierLedger> builder)
        {
            builder.ToTable("CustomerSupplierLedger");
            builder.HasKey(e => e.LedgerEntryID);

            builder.Property(e => e.IncreaseAmount).HasPrecision(18, 2).HasDefaultValue(0);
            builder.Property(e => e.DecreaseAmount).HasPrecision(18, 2).HasDefaultValue(0);
            builder.Property(e => e.BalanceAfter).HasPrecision(18, 2).HasDefaultValue(0);
            builder.Property(e => e.Note).HasMaxLength(500);

            builder.Property(e => e.CreatedAt).HasDefaultValueSql("SYSDATETIME()");
        }
    }

    public class PartyDebtConfiguration : IEntityTypeConfiguration<PartyDebt>
    {
        public void Configure(EntityTypeBuilder<PartyDebt> builder)
        {
            builder.ToTable("PartyDebts");
            builder.HasKey(e => new { e.CompanyID, e.PartyTypeID, e.PartyID });

            builder.Property(e => e.TotalInvoiceAmount).HasPrecision(18, 2).HasDefaultValue(0);
            builder.Property(e => e.TotalPaidAmount).HasPrecision(18, 2).HasDefaultValue(0);
            builder.Property(e => e.TotalDebtAmount).HasPrecision(18, 2).HasDefaultValue(0);
            builder.Property(e => e.LastCalculatedAt).HasDefaultValueSql("SYSDATETIME()");
        }
    }
}
