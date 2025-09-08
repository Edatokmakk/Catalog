using Catalog.Application;
using Catalog.Domain.Entities;
using Catalog.Infrastructure;
using Catalog.Infrastructure.Persistence;
using Catalog.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddApplication();     // Application DI
builder.Services.AddInfrastructure(); // Infrastructure DI

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // E?er hiç ürün yoksa örnek veriler ekle
    if (!context.Products.Any())
    {
        context.Products.AddRange(
            new Product { Id = Guid.NewGuid(), Name = "Laptop", Price = 1500 },
            new Product { Id = Guid.NewGuid(), Name = "Mouse", Price = 25 },
            new Product { Id = Guid.NewGuid(), Name = "Keyboard", Price = 50 }
        );

        context.SaveChanges();
    }
}
app.Run();
