using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Entities;

[Table("InvoiceDebts")]
public class InvoiceDebt
{
    [Key]
    [Column(Order = 0)]
    public long RefTypeID { get; set; }

    [Key]
    [Column(Order = 1)]
    public long RefID { get; set; }

    public long CompanyID { get; set; }
    public long PartyTypeID { get; set; }
    public long PartyID { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal InvoiceAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PaidAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal RemainingAmount { get; set; }

    public long DebtStatusID { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdatedAt { get; set; }
}

public enum DebtStatus
{
    OPEN = 1,
    PARTIAL = 2,
    PAID = 3
}