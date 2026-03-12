using EFCore.Core.Entities;
using EFCore.Persistence.Context;
using EFCore.Persistence.Queries;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;


namespace EFCore.Tests.Queries
{
    public class OrderQueriesTests : IDisposable
    {
        private readonly EFCoreDbContext _context;
        private readonly SqliteConnection _connection;

        public OrderQueriesTests()
        {            
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<EFCoreDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new EFCoreDbContext(options);
            _context.Database.EnsureCreated();
            
        }

        [Fact]
        public async Task GetOrdersByMinTotal_ShouldFilterCorrectValue()
        {
            // Arrange
            var id = Guid.NewGuid();
            _context.Orders.Add(new Order { Id = id, CustomerName = "Jose", Total = 500 });
            _context.Orders.Add(new Order { Id = Guid.NewGuid(), CustomerName = "Test", Total = 50 });
            await _context.SaveChangesAsync();

            // Act 
            var result = await _context.GetOrdersByMinTotalAsync(100);

            // Assert
            Assert.Single(result);
            Assert.Equal("Jose", result[0].CustomerName);
            Assert.Equal(id, result[0].Id);
        }
        public void Dispose()
        {
            _connection.Close(); 
            _context.Dispose();
        }
    }
}