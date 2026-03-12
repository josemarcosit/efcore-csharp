using EFCore.Core.Entities;
using EFCore.Core.Interfaces;

namespace efcore_csharp.Endpoints.V1
{
    public static class OrdersLegacy
    {
        public static void Map(WebApplication app)
        {
            app.MapGet("/v1/orders-legacy", async (IOrderRepository repo) =>
            {
                return await repo.GetAllAsync();
            });

            app.MapPost("/v1/orders-legacy", async (IOrderRepository repo, Order order) =>
            {
                await repo.AddAsync(order);
                return Results.Created($"/v1/orders-legacy/{order.Id}", order);
            });
        }
    }
}
