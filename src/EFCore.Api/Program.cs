
using EFCore.Core.Interfaces;
using EFCore.Persistence.Context;
using EFCore.Persistence.Repositories;
using efcore_csharp.Endpoints.V1;
using efcore_csharp.Endpoints.V2;
using Microsoft.EntityFrameworkCore;

namespace efcore_csharp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // API Explorer
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // DbContext
            builder.Services.AddDbContext<EFCoreDbContext>(opt =>
                opt.UseInMemoryDatabase("duel-db"));

            // Repositories
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();

            }

            app.UseHttpsRedirection();
            app.UseAuthorization();

            OrdersLegacy.Map(app);
            OrdersModern.Map(app);

            app.Run();
        }
    }
}
