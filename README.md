# EFCore API — Repository Pattern vs Modern DbContext

This project demonstrates **two different architectural approaches** for accessing data in a .NET API using **Entity Framework Core**:

1. **Repository Pattern (Legacy Approach)**
2. **Direct DbContext Usage (Modern Approach)**

The goal is to **compare complexity, abstraction, and development speed** between these two patterns in a clear and practical way.

---

# Project Structure

```
src/
├── EFCore.Api/                # ASP.NET API Entry Point
├── EFCore.Core/               # Domain Models & Interfaces
├── EFCore.Persistence/        # Data Access Layer
│   ├── Context/               # Entity Framework DbContext
│   ├── Repositories/          # Repository Pattern implementation
│   └── Queries/               # Direct DbContext queries
└── EFCore.Tests/              # Unit & Integration Tests
```

---

# Purpose

Modern .NET applications often debate whether the **Repository Pattern is still necessary** when using **Entity Framework Core**, since EF already implements many repository-like behaviors.

This project intentionally implements **both approaches side-by-side** to illustrate:

| Aspect                | Repository Pattern   | Direct DbContext          |
| --------------------- | -------------------- | ------------------------- |
| Abstraction           | High                 | Low                       |
| Number of files       | Many                 | Few                       |
| Development speed     | Medium               | Fast                      |
| Flexibility with LINQ | Limited              | Full                      |
| Testability           | Explicit abstraction | Often handled differently |

---

# The Two Approaches

## 1. Legacy Route — Repository Pattern

Endpoint:

```
/v1/orders-legacy
```

Flow:

```
Endpoint → Interface → Repository → DbContext → Database
```

Characteristics:

* Uses an interface (`IOrderRepository`)
* Hides Entity Framework from the application layer
* Introduces additional abstraction
* Requires more files and boilerplate

Example:

```csharp
public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync();
    Task AddAsync(Order order);
}
```

Repository implementation:

```csharp
public class OrderRepository : IOrderRepository
{
    private readonly EFCoreDbContext _context;

    public OrderRepository(EFCoreDbContext context)
    {
        _context = context;
    }

    public async Task<List<Order>> GetAllAsync()
    {
        return await _context.Orders.ToListAsync();
    }
}
```

---

## 2. Modern Route — Direct DbContext

Endpoint:

```
/v2/orders-modern
```

Flow:

```
Endpoint → DbContext → Database
```

Characteristics:

* No repository abstraction
* Uses `DbContext` directly in endpoints or services
* Full LINQ and EF Core feature access
* Fewer layers and faster development

Example:

```csharp
app.MapGet("/v2/orders-modern", async (EFCoreDbContext db) =>
{
    return await db.Orders
        .OrderByDescending(o => o.CreatedAt)
        .ToListAsync();
});
```

---

# Running the Project

### 1. Clone the repository

```
git clone https://github.com/josemarcosit/efcore-csharp.git
cd efcore-csharp
```

### 2. Restore dependencies

```
dotnet restore
```

### 3. Run the API

```
dotnet run --project src/EFCore.Api
```

---

# API Documentation

Swagger is available at:

```
http://localhost:5109/swagger
```

Available endpoints:

```
GET  /v1/orders-legacy
POST /v1/orders-legacy

GET  /v2/orders-modern
POST /v2/orders-modern
```

---

# Testing

Tests are located in:

```
src/EFCore.Tests
```

Run them with:

```
dotnet test
```

---

# Key Takeaway

Entity Framework Core already behaves similarly to a **Repository + Unit of Work**, which leads many modern architectures to **skip custom repositories entirely**.

However, the Repository Pattern may still be useful when:

* Multiple data sources exist
* You need strict abstraction boundaries
* The project enforces domain-driven architecture

Otherwise, **direct DbContext usage is often simpler and more productive**.

---

# Technologies Used

* .NET 10
* ASP.NET Core
* Entity Framework Core
* Minimal APIs
* Swagger / OpenAPI
* xUnit

---

Created as an educational project to explore architectural trade-offs in modern .NET development.
