# MeuProjeto - Fullstack Starter (.NET 8 + React)

Template profissional fullstack com Clean Architecture, autenticação JWT, Identity, EF Core e frontend React + Vite.

## Estrutura de Pastas
```
backend/
  MeuProjeto.Api/            # Camada de apresentação (Controllers, Middlewares, Swagger, Auth)
  MeuProjeto.Application/    # Casos de uso, serviços, DTOs, validações, interfaces
  MeuProjeto.Domain/         # Entidades e regras de domínio
  MeuProjeto.Infrastructure/ # EF Core, Identity, Repositórios, Unit of Work
frontend/
  src/
    components/              # Componentes reutilizáveis (ex: ProtectedRoute)
    contexts/                # Contextos (Auth)
    hooks/                   # Hooks customizados
    layouts/                 # Layout base (Header + Sidebar)
    pages/                   # Páginas
    services/                # Serviços de API (axios)
    types/                   # Tipagens
```

## Backend (.NET 8)

### Rodar local
```
dotnet run --project backend/MeuProjeto.Api
```
A API sobe por padrão em `http://localhost:5098` (ver `backend/MeuProjeto.Api/Properties/launchSettings.json`).

### Migrations
```
dotnet ef migrations add InitialCreate \
  -p backend/MeuProjeto.Infrastructure \
  -s backend/MeuProjeto.Api \
  -o Persistence/Migrations

dotnet ef database update \
  -p backend/MeuProjeto.Infrastructure \
  -s backend/MeuProjeto.Api
```

### Auth inicial (seed)
- Admin padrão: `admin@admin.com` / `Admin@123`
- Roles: `Admin`, `User`

## Frontend (React + Vite)

### Rodar local
```
cd frontend
npm install
npm run dev
```

### Variáveis de ambiente
Arquivo `frontend/.env`:
```
VITE_API_BASE_URL=/api
```

O Vite já está configurado com proxy para `/api` -> `http://localhost:5098`.

## Docker
```
docker compose up --build
```
Serviços:
- API: `http://localhost:5098`
- Swagger: `http://localhost:5098/swagger`
- PostgreSQL: `localhost:5432`
- pgAdmin: `http://localhost:5050` (login: `admin@local` / `admin`)

## Configuração de JWT e banco
- A chave JWT vem de `Jwt__Key` (env) ou `Jwt:Key` em `appsettings.json`.
- Para desenvolvimento local, o valor padrão ainda é um placeholder. Troque por uma chave longa e segura antes de produção.
- Connection string padrão está em `backend/MeuProjeto.Api/appsettings.json` e é sobrescrita no `docker-compose.yml`.

## Camadas (Clean Architecture)
- **Domain**: entidades e regras puras do negócio (sem dependências externas).
- **Application**: casos de uso, serviços, DTOs, validações e interfaces.
- **Infrastructure**: EF Core, Identity, repositórios, Unit of Work, acesso a dados.
- **Api**: controllers, middlewares, autenticação, CORS, health checks e Swagger.

## Trocar banco (PostgreSQL -> SQL Server)
1) Substitua `UseNpgsql` por `UseSqlServer` em `backend/MeuProjeto.Infrastructure/DependencyInjection.cs`.
2) Ajuste `ConnectionStrings:DefaultConnection` em `appsettings.*.json`.

## Endpoints principais
- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/products`
- `POST /api/products`
- `PUT /api/products/{id}`
- `DELETE /api/products/{id}`
- `GET /health`
