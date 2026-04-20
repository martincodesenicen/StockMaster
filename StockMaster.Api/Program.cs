using Microsoft.EntityFrameworkCore;
using StockMaster.Infrastructure.Persistence;
using StockMaster.Domain.Interfaces;
using StockMaster.Application.Validators;
using StockMaster.Infrastructure.Repositories;
using FluentValidation;
using FluentValidation.AspNetCore;
using StockMaster.Application.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger (La interfaz visual)
builder.Services.AddSwaggerGen(); 

// builder.Services.AddOpenApi(); 
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(StockMaster.Application.DTOs.ProductReadDto).Assembly));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddAutoMapper(typeof(StockMaster.Application.Mappings.MappingProfile));
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<ProductCreateDto>();

var app = builder.Build();

app.UseMiddleware<StockMaster.Api.Middleware.ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configurar el pipeline (Orden de ejecución)
if (app.Environment.IsDevelopment())
{
    // Usamos Swagger en desarrollo
    app.UseSwagger();
    app.UseSwaggerUI(); 
    
    // app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();