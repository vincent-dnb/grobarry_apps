using Microsoft.EntityFrameworkCore;
using Procurement.Application;
using Procurement.Application.Abstractions;
using Procurement.Api.Controllers;
using Procurement.Infrastructure.Persistence;
using Shared.Kernel;
using Host.Api;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantProvider, HttpTenantProvider>();
builder.Services.AddDbContext<ProcurementDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IProcurementStore, ProcurementStore>();
builder.Services.AddScoped<ProcurementService>();
builder.Services.AddControllers()
    .AddApplicationPart(typeof(MaterialsController).Assembly)
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularDevelopment", policy =>
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();
app.UseCors("AngularDevelopment");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ProcurementDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.MapControllers();
app.Run();
