using Dapper;
using Microsoft.Data.SqlClient;
using PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Constants;
using PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Interfaces;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Infrastructure.Repositories;

public class DebtRepository : IDebtRepository
{
    private readonly string _connStr;
    private readonly IDebtValidator _validator;

    public DebtRepository(string connStr, IDebtValidator validator)
    {
        _connStr = connStr;
        _validator = validator;
    }

    public async Task<List<PartyDebtSummary>> GetPartyDebtSummaryAsync(long companyId, string partyTypeFilter)
    {
        // Validate partyTypeFilter if provided
        ValidatePartyTypeFilter(partyTypeFilter);
        const string sql = @"
            SELECT
                pd.PartyID,
                COALESCE(c.CustomerName, s.SupplierName, N'N/A') AS PartyName,
                stv.ValueName AS PartyType,
                pd.TotalInvoiceAmount,
                pd.TotalPaidAmount,
                pd.TotalDebtAmount,
                pd.LastCalculatedAt
            FROM PartyDebts pd
            JOIN SystemTypeValues stv ON stv.TypeValueID = pd.PartyTypeID
            LEFT JOIN Customers c ON c.CustomerID = pd.PartyID AND stv.ValueCode = 'CUSTOMER'
            LEFT JOIN Suppliers s ON s.SupplierID = pd.PartyID AND stv.ValueCode = 'SUPPLIER'
            WHERE pd.CompanyID = @CompanyID
              AND pd.TotalDebtAmount > 0
              AND (@Filter = 'ALL' OR stv.ValueCode = @Filter)
            ORDER BY pd.TotalDebtAmount DESC";

        await using var conn = new SqlConnection(_connStr);
        var rows = await conn.QueryAsync<PartyDebtSummary>(sql, new { CompanyID = companyId, Filter = partyTypeFilter ?? "ALL" });
        return rows.ToList();
    }

    public async Task<List<AgingRow>> GetAgingReportAsync(long companyId, string partyTypeFilter)
    {
        // Validate partyTypeFilter if provided
        ValidatePartyTypeFilter(partyTypeFilter);

        const string sql = @"
            SELECT
                id.PartyID,
                COALESCE(c.CustomerName, s.SupplierName, N'N/A') AS PartyName,
                stv.ValueName AS PartyType,
                SUM(CASE WHEN id.DueDate >= CAST(GETDATE() AS DATE)
                         THEN id.RemainingAmount ELSE 0 END) AS InDueDate,
                SUM(CASE WHEN DATEDIFF(DAY, id.DueDate, GETDATE()) BETWEEN 1 AND 30
                         THEN id.RemainingAmount ELSE 0 END) AS Overdue_1_30,
                SUM(CASE WHEN DATEDIFF(DAY, id.DueDate, GETDATE()) BETWEEN 31 AND 60
                         THEN id.RemainingAmount ELSE 0 END) AS Overdue_31_60,
                SUM(CASE WHEN DATEDIFF(DAY, id.DueDate, GETDATE()) BETWEEN 61 AND 90
                         THEN id.RemainingAmount ELSE 0 END) AS Overdue_61_90,
                SUM(CASE WHEN DATEDIFF(DAY, id.DueDate, GETDATE()) > 90
                         THEN id.RemainingAmount ELSE 0 END) AS Overdue_90Plus,
                SUM(CASE WHEN id.DueDate IS NULL
                         THEN id.RemainingAmount ELSE 0 END) AS NoDueDate,
                SUM(id.RemainingAmount) AS Total
            FROM InvoiceDebts id
            JOIN SystemTypeValues stv ON stv.TypeValueID = id.PartyTypeID
            LEFT JOIN Customers c ON c.CustomerID = id.PartyID AND stv.ValueCode = 'CUSTOMER'
            LEFT JOIN Suppliers s ON s.SupplierID = id.PartyID AND stv.ValueCode = 'SUPPLIER'
            WHERE id.CompanyID = @CompanyID
              AND id.RemainingAmount > 0
              AND (@Filter = 'ALL' OR stv.ValueCode = @Filter)
            GROUP BY id.PartyID, stv.ValueName, c.CustomerName, s.SupplierName
            ORDER BY Total DESC";

        await using var conn = new SqlConnection(_connStr);
        var rows = await conn.QueryAsync<AgingRow>(sql, new { CompanyID = companyId, Filter = partyTypeFilter ?? "ALL" });
        return rows.ToList();
    }

    /// <summary>
    /// Validates partyTypeFilter to ensure it's either 'ALL', 'CUSTOMER', or 'SUPPLIER'
    /// This ensures polymorphism safety by preventing invalid type filters
    /// </summary>
    private void ValidatePartyTypeFilter(string partyTypeFilter)
    {
        if (string.IsNullOrWhiteSpace(partyTypeFilter))
        {
            return; // null or empty is treated as "ALL"
        }

        var filter = partyTypeFilter.ToUpper().Trim();
        var validFilters = new[] { "ALL", "CUSTOMER", "SUPPLIER" };

        if (!validFilters.Contains(filter))
        {
            throw new ArgumentException(
                $"Invalid PartyTypeFilter: '{partyTypeFilter}'. Valid values are: 'ALL', 'CUSTOMER', 'SUPPLIER'.");
        }
    }
}
