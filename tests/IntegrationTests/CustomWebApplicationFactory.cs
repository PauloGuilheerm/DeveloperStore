using DeveloperStore.Infrastructure.Persistence;
using DeveloperStore.Infrastructure.Persistence.Mongo;
using DeveloperStore.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DeveloperStore.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Definir environment como Testing para usar eventos síncronos
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Configurar JWT para o AuthService funcionar (endpoint de login precisa gerar tokens)
            // Mas fazer o TestAuthHandler ser usado para [Authorize]
            services.Configure<DeveloperStore.Infrastructure.Auth.JwtSettings>(options =>
            {
                options.Issuer = "test-issuer";
                options.Audience = "test-audience";
                options.SecretKey = "integration-tests-secret-key-32bytes!!";
                options.ExpirationMinutes = 60;
            });

            // Adicionar o TestAuthHandler como esquema de autenticação padrão
            // Isso faz com que [Authorize] use o TestAuthHandler em vez do JWT
            services.AddAuthentication(TestAuthHandler.TestScheme)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    TestAuthHandler.TestScheme,
                    options => { });

            // Garantir que o esquema padrão seja o Test usando PostConfigure
            // PostConfigure executa DEPOIS de todas as outras configurações do Program.cs
            services.PostConfigure<AuthenticationOptions>(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.TestScheme;
                options.DefaultChallengeScheme = TestAuthHandler.TestScheme;
                options.DefaultScheme = TestAuthHandler.TestScheme;
            });

            // Substitui o AppDbContext por InMemory para testes
            var dbContextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

            if (dbContextDescriptor is not null)
            {
                services.Remove(dbContextDescriptor);
            }

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("DeveloperStore_IntegrationTests"));

            // Substitui ISalesReadRepository por implementação in-memory para testes
            // IMPORTANTE: Singleton para garantir mesma instância entre handler e teste
            var mongoDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(ISalesReadRepository));
            if (mongoDescriptor is not null)
            {
                services.Remove(mongoDescriptor);
            }
            services.AddSingleton<ISalesReadRepository, InMemorySalesReadRepository>();

            // Remover todos os serviços do Rebus
            var rebusDescriptors = services.Where(d => 
                d.ServiceType.FullName?.Contains("Rebus") == true ||
                d.ImplementationType?.FullName?.Contains("Rebus") == true ||
                d.ImplementationInstance?.GetType().FullName?.Contains("Rebus") == true).ToList();
            
            foreach (var descriptor in rebusDescriptors)
            {
                services.Remove(descriptor);
            }

            // Remover IBus se existir
            var busDescriptor = services.SingleOrDefault(d => d.ServiceType.Name == "IBus");
            if (busDescriptor is not null)
            {
                services.Remove(busDescriptor);
            }
        });

        builder.ConfigureServices(services =>
        {
            // Seed de dados básicos para Products
            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            db.Database.EnsureCreated();

            if (!db.Products.Any())
            {
                db.Products.Add(new DeveloperStore.Domain.Entities.Product(
                    "Produto de teste",
                    100,
                    "Descrição",
                    "categoria-teste",
                    "https://example.com/img.png",
                    new DeveloperStore.Domain.ValueObjects.Rating(4.5, 10)));

                db.SaveChanges();
            }
        });
    }
}
