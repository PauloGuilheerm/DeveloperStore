using System.Reflection;
using System.Text;
using DeveloperStore.Api.Middlewares;
using DeveloperStore.Application.Common.Mapping;
using DeveloperStore.Domain.Auth;
using DeveloperStore.Domain.Repositories;
using DeveloperStore.Infrastructure.Auth;
using DeveloperStore.Domain.Events;
using DeveloperStore.Infrastructure.Messaging;
using DeveloperStore.Infrastructure.Persistence;
using DeveloperStore.Infrastructure.Persistence.Mongo;
using DeveloperStore.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using Rebus.Config;
using Rebus.ServiceProvider;
using Rebus.Transport.InMem;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();

// Auth / JWT
var jwtSection = builder.Configuration.GetSection("Jwt");
builder.Services.Configure<JwtSettings>(jwtSection);
builder.Services.AddScoped<IAuthService, AuthService>();

var jwtSettings = jwtSection.Get<JwtSettings>();
if (jwtSettings == null || string.IsNullOrWhiteSpace(jwtSettings.SecretKey))
{
    // Valor de desenvolvimento / teste; em produção deve vir de configuração segura
    jwtSettings = new JwtSettings
    {
        Issuer = "dev-issuer",
        Audience = "dev-audience",
        SecretKey = "dev-secret-key-change-in-prod",
        ExpirationMinutes = 60
    };
}
var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        
        // Usar IOptions para obter configurações dinamicamente
        var settings = jwtSettings;
        var settingsKey = Encoding.UTF8.GetBytes(settings.SecretKey);
        
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = settings.Issuer,
            ValidAudience = settings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(settingsKey)
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();

                if (!context.Response.HasStarted)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";

                    var error = new DeveloperStore.Api.Common.ErrorResponse(
                        "AuthenticationError",
                        "Invalid authentication token",
                        context.ErrorDescription ?? "The provided authentication token has expired or is invalid");

                    return context.Response.WriteAsJsonAsync(error);
                }

                return Task.CompletedTask;
            }
        };
    });


builder.Services.AddAuthorization();

// MongoDB Settings for Sales read model
builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("Mongo"));
builder.Services.AddSingleton<ISalesReadRepository>(sp =>
{
    var settings = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<MongoSettings>>().Value;
    // Se ConnectionString estiver vazia ou for "in-memory", usar implementação in-memory
    if (string.IsNullOrWhiteSpace(settings.ConnectionString) || 
        settings.ConnectionString.Equals("in-memory", StringComparison.OrdinalIgnoreCase))
    {
        return new InMemorySalesReadRepository();
    }
    return new SalesReadRepository(settings);
});

// Domain Events: usar síncrono em testes, Rebus em produção
if (builder.Environment.IsEnvironment("Testing"))
{
    // Modo de teste: eventos síncronos
    builder.Services.AddSingleton<IDomainEventDispatcher, DeveloperStore.Infrastructure.Messaging.InMemoryDomainEventDispatcher>();
    builder.Services.AddSingleton<IEventPublisher, SyncTestEventPublisher>();
    
    // Registrar handlers para o dispatcher síncrono (como tipos concretos e como interfaces)
    builder.Services.AddTransient<SaleCreatedEventHandler>();
    builder.Services.AddTransient<IDomainEventHandler<SaleCreatedEvent>>(sp => sp.GetRequiredService<SaleCreatedEventHandler>());
    
    builder.Services.AddTransient<SaleModifiedEventHandler>();
    builder.Services.AddTransient<IDomainEventHandler<SaleModifiedEvent>>(sp => sp.GetRequiredService<SaleModifiedEventHandler>());
    
    builder.Services.AddTransient<SaleCancelledEventHandler>();
    builder.Services.AddTransient<IDomainEventHandler<SaleCancelledEvent>>(sp => sp.GetRequiredService<SaleCancelledEventHandler>());
    
    builder.Services.AddTransient<SaleDeletedEventHandler>();
    builder.Services.AddTransient<IDomainEventHandler<SaleDeletedEvent>>(sp => sp.GetRequiredService<SaleDeletedEventHandler>());
    
    builder.Services.AddTransient<ItemCancelledEventHandler>();
    builder.Services.AddTransient<IDomainEventHandler<ItemCancelledEvent>>(sp => sp.GetRequiredService<ItemCancelledEventHandler>());
}
else
{
    // Modo produção: Rebus
    var inMemNetwork = new InMemNetwork();
    builder.Services.AddRebus(configure => configure
        .Logging(l => l.None())
        .Transport(t => t.UseInMemoryTransport(inMemNetwork, "developerstore-sales"))
        .Options(o => {
            o.SetNumberOfWorkers(1);
            o.SetMaxParallelism(1);
        }));

    builder.Services.AutoRegisterHandlersFromAssemblyOf<SaleCreatedEventHandler>();
    
    // Registrar handlers também para Rebus
    builder.Services.AddTransient<SaleCreatedEventHandler>();
    builder.Services.AddTransient<SaleModifiedEventHandler>();
    builder.Services.AddTransient<SaleCancelledEventHandler>();
    builder.Services.AddTransient<SaleDeletedEventHandler>();
    builder.Services.AddTransient<ItemCancelledEventHandler>();
    
    builder.Services.AddSingleton<IEventPublisher, RebusEventPublisher>();
}

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(DomainToDtoProfile).Assembly));

// AutoMapper
builder.Services.AddAutoMapper(typeof(DomainToDtoProfile).Assembly);

// FluentValidation
builder.Services.AddValidatorsFromAssembly(Assembly.Load("DeveloperStore.Application"));

var app = builder.Build();

// Create database automatically when running in Docker
if (app.Configuration["DOTNET_ENVIRONMENT"] == "Docker")
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Middleware de erros global
app.UseMiddleware<ErrorHandlingMiddleware>();

// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Start Rebus apenas se não estiver em modo de teste
if (!app.Environment.IsEnvironment("Testing"))
{
    _ = app.Services.GetRequiredService<Rebus.Bus.IBus>();
}

app.MapControllers();

app.Run();

public partial class Program;
