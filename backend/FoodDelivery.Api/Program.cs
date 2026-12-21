using System.Text.Json;
using System.Text.Json.Serialization;
using FoodDelivery.Api.Dtos;
using FoodDelivery.Database;
using FoodDelivery.Database.Repositories;
using FoodDelivery.Service;
using FoodDelivery.Service.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter<DeliveryType>(JsonNamingPolicy.CamelCase, allowIntegerValues: false)))
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = _ =>
            new BadRequestObjectResult(new ErrorDto("invalid_request", "Check the required fields and their types."));
    });
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<FoodDeliveryDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("FoodDelivery")));
builder.Services.AddScoped<IMenuRepository, MenuRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IDeliveryPolicy, DeliveryPolicy>();
builder.Services.AddScoped<ICheckoutService, CheckoutService>();

var app = builder.Build();

app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapControllers();
app.Run();
