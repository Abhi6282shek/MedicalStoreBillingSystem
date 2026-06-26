using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using System.IO;
using backend.Data;
using backend.Repository;
using backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure EF Core with Pomelo MySql Provider
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MedicalStoreDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Register Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IMedicineRepository, MedicineRepository>();
builder.Services.AddScoped<IBillRepository, BillRepository>();

// Register Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IMedicineService, MedicineService>();
builder.Services.AddScoped<IBillService, BillService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enable CORS
app.UseCors("AllowAll");

// Serve static files from the frontend directory
var frontendPath = Path.Combine(app.Environment.ContentRootPath, "..", "frontend");
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(frontendPath),
    RequestPath = ""
});

// Auto-run migration or database check
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MedicalStoreDbContext>();
    context.Database.EnsureCreated();

    bool hasChanges = false;
    if (!context.Users.Any(u => u.Username == "admin"))
    {
        context.Users.Add(new backend.Models.User
        {
            Username = "admin",
            Password = "1234",
            Role = "Admin",
            CreatedAt = System.DateTime.UtcNow
        });
        hasChanges = true;
    }

    if (!context.Users.Any(u => u.Username == "employee"))
    {
        context.Users.Add(new backend.Models.User
        {
            Username = "employee",
            Password = "1234",
            Role = "Employee",
            CreatedAt = System.DateTime.UtcNow
        });
        hasChanges = true;
    }

    if (hasChanges)
    {
        context.SaveChanges();
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
