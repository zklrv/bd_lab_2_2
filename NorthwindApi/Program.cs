using Microsoft.EntityFrameworkCore;
using NorthwindApi.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("NorthwindDb")
    ?? throw new InvalidOperationException("Connection string 'NorthwindDb' is not configured.");

builder.Services.AddDbContext<NorthwindContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<NorthwindContext>();
    await context.Database.MigrateAsync();
    await NorthwindSeeder.SeedAsync(context);
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
