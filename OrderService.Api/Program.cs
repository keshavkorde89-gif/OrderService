using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using MediatR;
using OrderService.Application.Interfaces;
using OrderService.Infrastructure.Messaging;
using OrderService.Infrastructure.Repositories;
using StackExchange.Redis;
using System;
using OrderService.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("OrdersDb")); // or UseSqlServer(...)

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(OrderService.Application.Commands.CreateOrderCommand).Assembly));

// Redis
var redisConfig = builder.Configuration.GetValue<string>("Redis:ConnectionString") ?? "localhost";

builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConfig));

// Kafka
var kafkaServers = builder.Configuration.GetValue<string>("Kafka:BootstrapServers") ?? "localhost:9092";
builder.Services.AddSingleton<IKafkaProducer>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<KafkaProducer>>();
    var config = new ProducerConfig { BootstrapServers = kafkaServers };
    return new KafkaProducer(new ProducerBuilder<Null, string>(config).Build(), logger);
});


// Infrastructure
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddHttpClient("notification", c =>
{
    // Points to local app's mock controller by default; adjust when running externally
    c.BaseAddress = new Uri(builder.Configuration["Notification:BaseUrl"] ?? "http://localhost:8080/");
});

// memory cache
builder.Services.AddMemoryCache();

// Register notification client
builder.Services.AddSingleton<OrderService.Application.Interfaces.INotificationService, NotificationService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
