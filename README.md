# 💰 FinanceFlow — Sistema de Controle Financeiro

Sistema completo de finanças pessoais com backend .NET 9 e frontend Vue 3.

## Stack
- **Frontend:** Vue 3 + Vite + Pinia + Tailwind CSS + Chart.js
- **Backend:** .NET 9 Web API (Clean Architecture)
- **Banco:** SQL Server via Docker + Entity Framework Core 9
- **Auth:** JWT Bearer Token
- **Infra:** Docker Compose + Nginx

## Pré-requisitos
- Docker + Docker Compose
- (Desenvolvimento local): Node 18+, .NET SDK 9, SQL Server

## Rodando com Docker (recomendado)

```bash
# 1. Clone o repositório
git clone <repo-url>
cd financeflow

# 2. Configure as variáveis de ambiente
cp .env.example .env
# Edite .env com suas senhas

# 3. Suba os containers
docker compose up -d

# 4. Acesse
# Frontend: http://localhost
# API/Swagger: http://localhost:5000/swagger
```

## Desenvolvimento local

### Backend
```bash
cd backend

# Configurar connection string em appsettings.json ou variável de ambiente
export DB_CONNECTION="Server=localhost;Database=FinanceFlow;User Id=sa;Password=SuaSenha123!;TrustServerCertificate=True"
export JWT_SECRET="chave-super-secreta-com-pelo-menos-32-caracteres"

dotnet run --project FinanceFlow.API
# API disponível em: http://localhost:5000
# Swagger: http://localhost:5000/swagger
```

### Frontend
```bash
cd frontend
npm install
npm run dev
# Disponível em: http://localhost:5173
```

## Deploy em VM Linux

```bash
# Na VM com Docker instalado:
git clone <repo-url>
cd financeflow
chmod +x deploy.sh
./deploy.sh
```

## Endpoints da API

| Método | Rota | Descrição |
|--------|------|-----------|
| POST | /api/auth/login | Login |
| POST | /api/auth/cadastro | Cadastrar usuário |
| GET | /api/dashboard | Dados do dashboard |
| GET/POST/PUT/DELETE | /api/contas | Gestão de contas |
| GET/POST/PUT/DELETE | /api/transacoes | Gestão de transações |
| GET/POST/PUT/DELETE | /api/categorias | Gestão de categorias |
| GET/POST/PUT/DELETE | /api/cartoes | Gestão de cartões |
| GET | /api/cartoes/{id}/fatura-atual | Fatura atual |
| GET | /api/cartoes/{id}/faturas | Histórico de faturas |
| POST | /api/cartoes/lancamento | Adicionar lançamento |
| POST | /api/cartoes/pagar-fatura | Pagar fatura |
| GET/POST/DELETE | /api/notas-fiscais | Notas fiscais |

## Estrutura do projeto

```
financeflow/
├── backend/
│   ├── FinanceFlow.Domain/      # Entidades e Enums
│   ├── FinanceFlow.Application/ # DTOs e Interfaces
│   ├── FinanceFlow.Infrastructure/ # DbContext, Migrations e Services
│   └── FinanceFlow.API/         # Controllers e configuração
└── frontend/
    └── src/
        ├── components/          # Componentes reutilizáveis
        ├── pages/               # Telas da aplicação
        ├── stores/              # Estado global (Pinia)
        ├── router/              # Rotas Vue Router
        └── services/            # Axios API client
```
