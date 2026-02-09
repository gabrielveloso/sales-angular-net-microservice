using Cart.Infrastructure;
using Cart.Domain.Interfaces;
using Cart.Infrastructure.Repositories;
using BuildingBlocks.Contracts.Messaging;
using Microsoft.EntityFrameworkCore;
using MediatR;
using FluentValidation;
using Cart.Application.Carts.CreateCart;
using Cart.Application.Carts.DeleteCart;
using Cart.Application.Carts.AddProductToCart;
using Cart.Application.Carts.RemoveProductFromCart;
using Cart.Application.Carts.FinalizeCart;
using Cart.Application.Carts.GetCart;
using Cart.Infrastructure.Messaging;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

// Database Configuration
builder.Services.AddDbContext<CartDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository Registration
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IProductCacheRepository, ProductCacheRepository>();

// MediatR Registration
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateCartHandler).Assembly));

// FluentValidation Registration
builder.Services.AddScoped<IValidator<CreateCartCommand>, CreateCartValidator>();
builder.Services.AddScoped<IValidator<DeleteCartCommand>, DeleteCartValidator>();
builder.Services.AddScoped<IValidator<AddProductToCartCommand>, AddProductToCartValidator>();
builder.Services.AddScoped<IValidator<RemoveProductFromCartCommand>, RemoveProductFromCartValidator>();
builder.Services.AddScoped<IValidator<FinalizeCartCommand>, FinalizeCartValidator>();
builder.Services.AddScoped<IValidator<GetCartQuery>, GetCartValidator>();

// MassTransit Configuration
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ProductCreatedConsumer>();
    x.AddConsumer<ProductUpdatedConsumer>();
    x.AddConsumer<ProductDeletedConsumer>();
    x.SetKebabCaseEndpointNameFormatter();

    x.UsingRabbitMq((context, cfg) =>
    {
        var host = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
        var virtualHost = builder.Configuration["RabbitMQ:VirtualHost"] ?? "/";
        var username = builder.Configuration["RabbitMQ:Username"] ?? "guest";
        var password = builder.Configuration["RabbitMQ:Password"] ?? "guest";
        
        Console.WriteLine($"[RabbitMQ] Connecting to: {username}@{host}:5672{virtualHost}");

        cfg.Host(host, virtualHost, h =>
        {
            h.Username(username);
            h.Password(password);
        });

        cfg.ReceiveEndpoint(MessageContracts.ProductCreatedQueue, e =>
        {
            e.ConfigureConsumer<ProductCreatedConsumer>(context);
        });

        cfg.ReceiveEndpoint(MessageContracts.ProductUpdatedQueue, e =>
        {
            e.ConfigureConsumer<ProductUpdatedConsumer>(context);
        });

        cfg.ReceiveEndpoint(MessageContracts.ProductDeletedQueue, e =>
        {
            e.ConfigureConsumer<ProductDeletedConsumer>(context);
        });
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
