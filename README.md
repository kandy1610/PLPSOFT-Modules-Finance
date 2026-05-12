# PLPSOFT Finance Module

## Giới thiệu
Module Finance là phần quản lý nợ, công nợ cho hệ thống ERP. Module này cung cấp:
- Quản lý nợ khách hàng (Customer debt - Sales Invoice)
- Quản lý nợ nhà cung cấp (Supplier debt - Purchase Invoice)
- Báo cáo công nợ tổng hợp
- Báo cáo aging (phân tích nợ quá hạn)

## Cấu trúc Project

```
src/
├── PLPSOFT.ERP.SaaS.Modules.Finance.Domain/       # Domain layer (entities, interfaces)
│   ├── Entities/                                    # InvoiceDebt, PartyDebt
│   ├── Interfaces/                                  # IDebtRepository, IFinanceUnitOfWork, IDebtValidator
│   ├── Constants/                                   # FinanceConstants (PartyType, RefType)
│   └── Exceptions/                                  # Custom exceptions
│
├── PLPSOFT.ERP.SaaS.Modules.Finance.Application/   # Application layer (services, DTOs)
│   ├── Services/                                    # DebtService
│   ├── DTOs/                                        # Data transfer objects
│   └── Interfaces/                                  # IDebtService
│
├── PLPSOFT.ERP.SaaS.Modules.Finance.Infrastructure/ # Infrastructure layer (repositories, validators)
│   ├── Repositories/                                # DebtRepository
│   ├── Validators/                                  # DebtValidator
│   └── DependencyInjection.cs                      # Service registration
│
└── PLPSOFT.ERP.SaaS.Modules.Finance.Web/           # Web layer (controllers, views)
    └── Areas/Finance/                               # Finance area
```

## Tính năng Polymorphism Safety

Module này đảm bảo an toàn Polymorphism:
- **Customer (PartyTypeID=1)** chỉ có **Sales Invoice (RefTypeID=1)**
- **Supplier (PartyTypeID=2)** chỉ có **Purchase Invoice (RefTypeID=2)**

### Validation
- `PartyTypeValidator`: Kiểm tra PartyTypeID hợp lệ (1 hoặc 2)
- `RefTypeValidator`: Kiểm tra RefTypeID hợp lệ (1 hoặc 2)
- `PolymorphismValidator`: Kiểm tra mối quan hệ giữa PartyType và RefType

Nếu vi phạm, hệ thống sẽ throw:
- `InvalidPartyTypeException`
- `InvalidRefTypeException`
- `PolymorphismViolationException`

## Hướng dẫn Sử dụng

### 1. Cấu hình
Thêm vào `Program.cs`:
```csharp
services.AddFinanceApplication();
services.AddFinanceInfrastructure(connectionString);
```

### 2. Sử dụng Service
```csharp
var debtService = serviceProvider.GetRequiredService<IDebtService>();

// Lấy báo cáo công nợ tổng hợp
var summary = await debtService.GetPartyDebtSummaryAsync(companyId, "CUSTOMER");

// Lấy báo cáo aging
var aging = await debtService.GetAgingReportAsync(companyId, "ALL");
```

### 3. Controller
```
GET /Finance/InvoiceDebts/DebtReport?companyId=1&partyType=ALL
```

## Constants

```csharp
// PartyType
FinanceConstants.PartyType.Customer    // = 1
FinanceConstants.PartyType.Supplier    // = 2

// RefType
FinanceConstants.RefType.SalesInvoice      // = 1
FinanceConstants.RefType.PurchaseInvoice   // = 2

// DebtStatus
FinanceConstants.DebtStatus.Unpaid         // = 1
FinanceConstants.DebtStatus.PartiallyPaid  // = 2
FinanceConstants.DebtStatus.Paid           // = 3
FinanceConstants.DebtStatus.Cancelled      // = 4
```

## Dependencies

- .NET 8.0
- Entity Framework Core
- Dapper (for queries)
- SQL Server

## Build & Run

```bash
dotnet build
dotnet run
```

## Notes

- Module tuân thủ Clean Architecture pattern
- Dependency Injection được sử dụng cho tất cả services
- Validation chặt chẽ để ngăn chặn lỗi Polymorphism
- Sử dụng Unit of Work pattern cho data consistency

---
**Last Updated**: 5-12-2026
