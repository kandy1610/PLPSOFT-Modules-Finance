namespace PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Constants
{
    public static class FinanceConstants
    {
        public static class RefType
        {
            public const long SalesInvoice = 1; // Giả định ID từ Seed Data
            public const long PurchaseInvoice = 2;
            public const long Payment = 3;
        }

        public static class PartyType
        {
            public const long Customer = 1;
            public const long Supplier = 2;
        }

        public static class PaymentType
        {
            public const long Receipt = 1; // Phiếu Thu
            public const long Payment = 2; // Phiếu Chi
        }

        public static class PaymentStatus
        {
            public const long Completed = 1;
            public const long Canceled = 2;
        }

        public static class DebtStatus
        {
            public const long Open = 1;
            public const long Partial = 2;
            public const long Paid = 3;
        }
    }
}
