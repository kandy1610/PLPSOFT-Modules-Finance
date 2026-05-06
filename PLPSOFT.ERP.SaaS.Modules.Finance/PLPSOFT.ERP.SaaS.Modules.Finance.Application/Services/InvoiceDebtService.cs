using Microsoft.EntityFrameworkCore;
using PLPSOFT.ERP.SaaS.Modules.Finance.Application.DTOs;
using PLPSOFT.ERP.SaaS.Modules.Finance.Application.Interfaces;
using PLPSOFT.ERP.SaaS.Modules.Finance.Domain.Entities;
using PLPSOFT.ERP.SaaS.Modules.Finance.Infrastructure.Persistence;

namespace PLPSOFT.ERP.SaaS.Modules.Finance.Application.Services;

public class InvoiceDebtService : IInvoiceDebtService
{
    private readonly FinanceDbContext _context;

    public InvoiceDebtService(FinanceDbContext context)
    {
        _context = context;
    }

    public async Task<InvoiceDebtDto> CreateDebtFromInvoiceAsync(CreateDebtRequest request)
    {
        var existing = await _context.InvoiceDebts
            .FirstOrDefaultAsync(x => x.RefTypeID == request.RefTypeID && x.RefID == request.RefID);

        if (existing != null)
        {
            throw new InvalidOperationException($"Debt for invoice type {request.RefTypeID}, id {request.RefID} already exists!");
        }

        var debt = new InvoiceDebt
        {
            RefTypeID = request.RefTypeID,
            RefID = request.RefID,
            CompanyID = request.CompanyID,
            PartyTypeID = request.PartyTypeID,
            PartyID = request.PartyID,
            InvoiceAmount = request.InvoiceAmount,
            PaidAmount = 0,
            RemainingAmount = request.InvoiceAmount,
            DebtStatusID = (long)DebtStatus.OPEN,
            DueDate = request.DueDate ?? DateTime.Now.AddDays(30),
            CreatedAt = DateTime.Now,
            LastUpdatedAt = DateTime.Now
        };

        _context.InvoiceDebts.Add(debt);
        await _context.SaveChangesAsync();

        return MapToDto(debt);
    }

    public async Task UpdateDebtStatusAsync(long refTypeId, long refId)
    {
        var debt = await _context.InvoiceDebts
            .FirstOrDefaultAsync(x => x.RefTypeID == refTypeId && x.RefID == refId);

        if (debt == null)
            throw new KeyNotFoundException($"Debt not found for RefType {refTypeId}, RefID {refId}");

        var newStatusId = CalculateDebtStatus(debt.RemainingAmount, debt.InvoiceAmount);

        if (debt.DebtStatusID != newStatusId)
        {
            debt.DebtStatusID = newStatusId;
            debt.LastUpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdatePaidAmountAsync(long refTypeId, long refId, decimal additionalPaidAmount)
    {
        var debt = await _context.InvoiceDebts
            .FirstOrDefaultAsync(x => x.RefTypeID == refTypeId && x.RefID == refId);

        if (debt == null)
            throw new KeyNotFoundException($"Debt not found for RefType {refTypeId}, RefID {refId}");

        debt.PaidAmount += additionalPaidAmount;
        debt.RemainingAmount = debt.InvoiceAmount - debt.PaidAmount;

        if (debt.RemainingAmount < 0) debt.RemainingAmount = 0;
        if (debt.PaidAmount > debt.InvoiceAmount) debt.PaidAmount = debt.InvoiceAmount;

        debt.LastUpdatedAt = DateTime.Now;
        debt.DebtStatusID = CalculateDebtStatus(debt.RemainingAmount, debt.InvoiceAmount);

        await _context.SaveChangesAsync();
    }

    public async Task<(IEnumerable<InvoiceDebtDto> Items, int TotalCount)> GetPendingDebtsAsync(DebtFilterDto filter)
    {
        var query = _context.InvoiceDebts
            .Where(x => x.RemainingAmount > 0)
            .AsQueryable();

        if (filter.PartyTypeID.HasValue)
            query = query.Where(x => x.PartyTypeID == filter.PartyTypeID.Value);
        if (filter.PartyID.HasValue)
            query = query.Where(x => x.PartyID == filter.PartyID.Value);
        if (!string.IsNullOrEmpty(filter.DebtStatus))
        {
            var statusId = GetStatusIdFromString(filter.DebtStatus);
            if (statusId.HasValue) query = query.Where(x => x.DebtStatusID == statusId.Value);
        }
        if (filter.FromDate.HasValue)
            query = query.Where(x => x.DueDate >= filter.FromDate);
        if (filter.ToDate.HasValue)
            query = query.Where(x => x.DueDate <= filter.ToDate);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.DueDate)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        var result = items.Select(x => MapToDto(x)).ToList();

        foreach (var item in result)
        {
            item.RefTypeName = item.RefTypeID == 1 ? "Sales Invoice" : "Purchase Invoice";
            item.PartyTypeName = item.PartyTypeID == 1 ? "Customer" : "Supplier";
            item.PartyName = item.PartyTypeID == 1
                ? $"Customer {item.PartyID}"
                : $"Supplier {item.PartyID}";
        }

        return (result, totalCount);
    }

    public async Task<InvoiceDebtDto?> GetDebtDetailAsync(long refTypeId, long refId)
    {
        var debt = await _context.InvoiceDebts
            .FirstOrDefaultAsync(x => x.RefTypeID == refTypeId && x.RefID == refId);

        if (debt == null) return null;
        return MapToDto(debt);
    }

    public async Task<decimal> GetTotalDebtByPartyAsync(long partyTypeId, long partyId)
    {
        return await _context.InvoiceDebts
            .Where(x => x.PartyTypeID == partyTypeId && x.PartyID == partyId && x.RemainingAmount > 0)
            .SumAsync(x => x.RemainingAmount);
    }

    public bool CanModifyDirectly() => false;

    private long CalculateDebtStatus(decimal remainingAmount, decimal invoiceAmount)
    {
        if (remainingAmount <= 0) return (long)DebtStatus.PAID;
        if (remainingAmount < invoiceAmount && remainingAmount > 0) return (long)DebtStatus.PARTIAL;
        return (long)DebtStatus.OPEN;
    }

    private InvoiceDebtDto MapToDto(InvoiceDebt debt)
    {
        var partyTypeName = debt.PartyTypeID == 1 ? "Customer" : "Supplier";
        var partyName = debt.PartyTypeID == 1
            ? $"Customer {debt.PartyID}"
            : $"Supplier {debt.PartyID}";

        return new InvoiceDebtDto
        {
            RefTypeID = debt.RefTypeID,
            RefTypeName = debt.RefTypeID == 1 ? "Sales Invoice" : "Purchase Invoice",
            RefID = debt.RefID,
            CompanyID = debt.CompanyID,
            PartyTypeID = debt.PartyTypeID,
            PartyTypeName = partyTypeName,
            PartyID = debt.PartyID,
            PartyName = partyName,
            InvoiceAmount = debt.InvoiceAmount,
            PaidAmount = debt.PaidAmount,
            RemainingAmount = debt.RemainingAmount,
            DebtStatus = GetStatusStringFromId(debt.DebtStatusID),
            DueDate = debt.DueDate,
            OverdueDays = debt.DueDate.HasValue && debt.DueDate.Value.Date < DateTime.Now.Date
                ? (DateTime.Now.Date - debt.DueDate.Value.Date).Days : 0,
            CreatedAt = debt.CreatedAt,
            LastUpdatedAt = debt.LastUpdatedAt
        };
    }

    private string GetStatusStringFromId(long statusId)
    {
        return statusId switch
        {
            1 => "OPEN",
            2 => "PARTIAL",
            3 => "PAID",
            _ => "OPEN"
        };
    }

    private long? GetStatusIdFromString(string status)
    {
        if (string.IsNullOrEmpty(status)) return null;

        return status.ToUpper() switch
        {
            "OPEN" => 1,
            "PARTIAL" => 2,
            "PAID" => 3,
            _ => null
        };
    }
}