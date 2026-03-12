using EFCore.Core.Entities;
using EFCore.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace efcore_csharp.Endpoints.V2
{
    public static class OrdersModern
    {
        public static void Map(WebApplication app)
        {
            app.MapGet("/v2/orders-modern", async (EFCoreDbContext db) =>
            {
                return await db.Orders
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync();
            });

            app.MapPost("/v2/orders-modern", async (EFCoreDbContext db, Order order) =>
            {
                db.Orders.Add(order);
                await db.SaveChangesAsync();

                return Results.Created($"/v2/orders-modern/{order.Id}", order);
            });
        }
    }
}
