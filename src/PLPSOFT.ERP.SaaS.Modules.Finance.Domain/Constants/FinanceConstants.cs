namespace PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Constants;

/// <summary>
/// Finance module constants for Party Type and Reference Type validation
/// Ensures Polymorphism safety: Customer with Sales Invoice, Supplier with Purchase Invoice
/// </summary>
public static class FinanceConstants
{
    /// <summary>
    /// Party Type identifiers - Ensures strict type checking
    /// </summary>
    public static class PartyType
    {
        public const long Customer = 1;
        public const long Supplier = 2;

        /// <summary>
        /// Validates if PartyTypeID is valid
        /// </summary>
        public static bool IsValid(long partyTypeId)
        {
            return partyTypeId == Customer || partyTypeId == Supplier;
        }

        /// <summary>
        /// Gets the name of PartyTypeID
        /// </summary>
        public static string GetName(long partyTypeId)
        {
            return partyTypeId switch
            {
                Customer => "Customer",
                Supplier => "Supplier",
                _ => "Unknown"
            };
        }
    }

    /// <summary>
    /// Reference Type identifiers - Ensures strict invoice type checking
    /// </summary>
    public static class RefType
    {
        public const long SalesInvoice = 1;
        public const long PurchaseInvoice = 2;

        /// <summary>
        /// Validates if RefTypeID is valid
        /// </summary>
        public static bool IsValid(long refTypeId)
        {
            return refTypeId == SalesInvoice || refTypeId == PurchaseInvoice;
        }

        /// <summary>
        /// Gets the name of RefTypeID
        /// </summary>
        public static string GetName(long refTypeId)
        {
            return refTypeId switch
            {
                SalesInvoice => "Sales Invoice",
                PurchaseInvoice => "Purchase Invoice",
                _ => "Unknown"
            };
        }

        /// <summary>
        /// Validates polymorphic relationship: Customer can only have Sales Invoice
        /// Supplier can only have Purchase Invoice
        /// </summary>
        public static bool IsValidForPartyType(long refTypeId, long partyTypeId)
        {
            return (partyTypeId == PartyType.Customer && refTypeId == SalesInvoice) ||
                   (partyTypeId == PartyType.Supplier && refTypeId == PurchaseInvoice);
        }
    }

    /// <summary>
    /// Debt Status identifiers
    /// </summary>
    public static class DebtStatus
    {
        public const long Unpaid = 1;
        public const long PartiallyPaid = 2;
        public const long Paid = 3;
        public const long Cancelled = 4;
    }
}
