using BACKEND.DTO;
using BACKEND.Models;
using BACKEND.Services;
using BACKEND.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IOrderService, OrderService>();  

//Entity Framework

builder.Services.AddDbContext<ElgueroContext>(
    options => {
        options.UseSqlServer(builder.Configuration.GetConnectionString("ElgueroConnection"));
    });

// Validators

builder.Services.AddScoped<IValidator<OrderInsertDTO>, OrderInsertValidator>();
builder.Services.AddScoped<IValidator<OrderUpdateDTO>, OrderUpdateValidator>();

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

app.Run();
