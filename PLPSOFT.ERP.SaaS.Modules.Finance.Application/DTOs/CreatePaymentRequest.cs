using System;
using System.Collections.Generic;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Application.DTOs
{
    public class CreatePaymentRequest
    {
        public long CompanyID { get; set; }
        public long BranchID { get; set; }
        public string PaymentCode { get; set; } = string.Empty;
        public long PaymentTypeID { get; set; }
        public long PaymentMethodID { get; set; }
        public long? CustomerID { get; set; }
        public long? SupplierID { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? Note { get; set; }
        public long CreatedByUserID { get; set; }

        // Danh sách các hóa đơn muốn gạch nợ (nếu có)
        public List<InvoiceApplyDto>? InvoiceApplies { get; set; }
    }

    public class InvoiceApplyDto
    {
        public long RefTypeID { get; set; }
        public long RefID { get; set; }
        public decimal AppliedAmount { get; set; }
    }
}
