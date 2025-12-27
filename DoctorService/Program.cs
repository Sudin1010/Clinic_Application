using DoctorService.Data;
using DoctorService.Repository;
using DoctorService.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using DoctorService.Services;
using DoctorService.Services.Interfaces;
using DoctorService.Services;
using DoctorService.Mappings;
using DoctorService.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Shared.Redis;


var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------

// DbContext
builder.Services.AddDbContext<DoctorDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// Controllers
builder.Services.AddControllers();
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "HospitalApp_"; 
});
builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();
// DI: Repository
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();

// DI: Service
builder.Services.AddScoped<IDoctorService, DoctorServices>();
builder.Services.AddScoped<IDoctorService, DoctorServices>();
builder.Services.AddAutoMapper(typeof(DoctorProfile));

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    // Add other policies if needed, e.g. DoctorPolicy
});


// Swagger (optional but recommended)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---------- Middleware ----------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
