# DeveloperStore

API REST para gerenciamento de e-commerce com funcionalidades de produtos, vendas, carrinho de compras e autenticação.

## Tecnologias

- **.NET 8.0**
- **PostgreSQL** (banco de dados principal)
- **MongoDB** (read model para vendas)
- **Entity Framework Core**
- **JWT** (autenticação)
- **MediatR** (CQRS)
- **AutoMapper** (mapeamento)
- **FluentValidation** (validação)
- **Rebus** (mensageria/eventos)
- **Swagger** (documentação)

## Como rodar

### Pré-requisitos

- .NET 8.0 SDK
- PostgreSQL (ou Docker)
- Docker e Docker Compose (opcional)

### Localmente

1. Configure a connection string no `appsettings.json` ou variáveis de ambiente:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=developerstore;Username=dev;Password=dev"
  },
  "Jwt": {
    "Issuer": "developerstore-api",
    "Audience": "developerstore-clients",
    "SecretKey": "docker-secret-key-32bytes-long-!!!!",
    "ExpirationMinutes": 60
  },
  "Mongo": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "developerstore"
  }
}
```

**Nota:** As credenciais padrão (`dev/dev`) correspondem às configurações do `docker-compose.yml`. Para produção, altere as credenciais e a chave secreta do JWT.

2. Restaure as dependências:

```bash
dotnet restore
```

3. Compile o projeto:

```bash
dotnet build
```

4. Execute a aplicação:

```bash
cd src/Api
dotnet run
```

A API estará disponível em:
- HTTP: `http://localhost:5106`
- HTTPS: `https://localhost:7028`
- Swagger: `https://localhost:7028/swagger`

### Com Docker

```bash
docker-compose up -d
```

A API estará disponível em `http://localhost:5285`. As migrations são aplicadas automaticamente na inicialização.

## Testes

Execute todos os testes:

```bash
dotnet test
```

Para executar apenas testes unitários ou de integração, filtre por namespace ou use o filtro do xUnit:

```bash
dotnet test --filter "FullyQualifiedName~UnitTests"
dotnet test --filter "FullyQualifiedName~IntegrationTests"
```

## Migrations

O projeto não utiliza migrations tradicionais do EF Core. O banco é criado automaticamente via `db.Database.Migrate()` quando executado em Docker, ou através de `EnsureCreated()` nos testes.

Para criar migrations manualmente (se necessário):

```bash
cd src/Infrastructure
dotnet ef migrations add NomeDaMigration --startup-project ../Api
dotnet ef database update --startup-project ../Api
```

## Arquitetura

Arquitetura em camadas seguindo princípios de DDD e Clean Architecture:

- **Domain**: Entidades, value objects, eventos de domínio e interfaces de repositórios
- **Application**: Casos de uso (Commands/Queries via MediatR), DTOs, validações e mapeamentos
- **Infrastructure**: Implementações de repositórios, persistência (EF Core + MongoDB), autenticação e mensageria (Rebus)
- **Api**: Controllers, middlewares e configuração da aplicação

## Endpoints

- `/auth` - Autenticação (login)
- `/products` - CRUD de produtos, listagem por categoria
- `/sales` - CRUD de vendas, cancelamento (requer autenticação)
- `/carts` - CRUD de carrinhos de compras
- `/users` - CRUD de usuários

Todos os endpoints suportam paginação via query parameters `_page`, `_size` e `_order`.

## Observações técnicas

- Eventos de domínio são publicados via Rebus em produção e processados síncronamente em testes
- MongoDB é usado como read model para consultas de vendas (CQRS)
- Validações são feitas via FluentValidation nos handlers do MediatR
- Middleware global trata erros e retorna respostas padronizadas

