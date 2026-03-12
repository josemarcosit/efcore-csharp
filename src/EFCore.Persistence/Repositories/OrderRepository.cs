using EFCore.Core.Entities;
using EFCore.Core.Interfaces;
using EFCore.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Persistence.Repositories
{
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

        public async Task<Order?> GetByIdAsync(Guid id)
        {
            return await _context.Orders.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
        }
    }
}
