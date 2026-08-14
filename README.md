# FinanceFlow

Aplicação web de controle financeiro pessoal: contas, transações, cartões de crédito (com faturas), categorias, notas fiscais e relatórios, com dashboard e suporte a mobile.

## Stack

**Backend**
- .NET 9 / ASP.NET Core Web API
- Entity Framework Core 9 (SQL Server)
- Autenticação JWT
- BCrypt para hash de senha

**Frontend**
- Vue 3 (Composition API) + Vite
- Vue Router, Pinia
- Tailwind CSS
- Chart.js

**Infra**
- Docker / Docker Compose (SQL Server + backend + frontend com Nginx)

## Funcionalidades

- Cadastro/login com JWT
- Contas bancárias com saldo calculado a partir das transações
- Transações (entrada/saída) com filtros, paginação e anexo de comprovante
- Cartões de crédito com fatura mensal, lançamentos e pagamento de fatura
- Categorias de receita/despesa (com categorias padrão)
- Notas fiscais vinculadas a transações
- Dashboard com saldo, resumo do mês, gráfico dos últimos 6 meses e despesas por categoria
- Relatórios com exportação em CSV
- Layout responsivo (sidebar no desktop, drawer + FAB de lançamento rápido no mobile)

## Como rodar

### Com Docker (recomendado)

Pré-requisitos: Docker e Docker Compose.

```bash
cp .env.example .env
# edite o .env com valores próprios (senha do SQL Server, JWT_SECRET, etc.)

docker compose up -d --build
```

- Frontend: http://localhost:8090
- API: http://localhost:5000/swagger

Ou use o script de deploy (`git pull` + rebuild + restart):

```bash
./deploy.sh
```

### Localmente, sem Docker

**Backend** (requer .NET 9 SDK e um SQL Server acessível):

```bash
cd backend
export DB_CONNECTION="Server=localhost;Database=FinanceFlow;User Id=sa;Password=SuaSenha123!;TrustServerCertificate=True"
export JWT_SECRET="chave-com-pelo-menos-32-caracteres"
dotnet run --project FinanceFlow.API
```
As migrations do EF Core são aplicadas automaticamente ao iniciar.

**Frontend** (requer Node 20+):

```bash
cd frontend
npm install
npm run dev
```

## Variáveis de ambiente

Ver `.env.example`.

| Variável | Descrição |
|---|---|
| `DB_CONNECTION` | Connection string do SQL Server |
| `JWT_SECRET` | Chave usada para assinar os tokens JWT (mín. 32 caracteres) |
| `JWT_EXPIRY_HOURS` | Validade do token em horas |
| `SA_PASSWORD` | Senha do usuário `sa` do container do SQL Server |
| `VITE_API_URL` | URL base da API usada pelo frontend em build/dev |

## Estrutura do projeto

```
backend/
  FinanceFlow.API/            # Controllers, middleware, configuração (Program.cs)
  FinanceFlow.Application/    # DTOs e interfaces dos serviços
  FinanceFlow.Domain/         # Entidades e enums
  FinanceFlow.Infrastructure/ # EF Core (DbContext, migrations) e implementação dos serviços

frontend/
  src/
    pages/         # Uma página por rota (Dashboard, Contas, Transações, ...)
    components/    # Componentes reutilizáveis (tabela, modal, sidebar, drawer, toast, ...)
    composables/   # Lógica reutilizável entre componentes
    stores/        # Estado global (Pinia)
    utils/         # Helpers (formatação de moeda/data, etc.)
    services/      # Cliente HTTP (Axios)
```
