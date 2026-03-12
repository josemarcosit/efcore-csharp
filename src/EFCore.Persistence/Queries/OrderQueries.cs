using EFCore.Core.Entities;
using EFCore.Core.Responses;
using EFCore.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Persistence.Queries
{
    public static class OrderQueries
    {
        public static IQueryable<OrderResponse> MapToResponse(this IQueryable<Order> query)
        {
            return query.Select(o => new OrderResponse(
                o.Id,
                o.CustomerName,
                o.Total,
                o.CreatedAt));
        }

        public static async Task<List<OrderResponse>> GetOrdersByMinTotalAsync(
            this EFCoreDbContext context, decimal minTotal)
        {
            return await context.Orders
                .AsNoTracking()
                .Where(o => o.Total >= minTotal)
                .OrderByDescending(o => o.CreatedAt)
                .MapToResponse()
                .ToListAsync();
        }
    }
}
