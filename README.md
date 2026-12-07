# D28 Atacado

Plataforma completa de comércio eletrônico atacadista da **D28 Atacado**, desenvolvida em **C# / ASP.NET Core (.NET 8)** com arquitetura **DDD + SOLID**, **PostgreSQL (Entity Framework Core)** e **React + TypeScript (Vite)**.

## Identidade Visual e Regra Comercial
- **Paleta oficial:** estritamente preto, branco e escala de cinza, com logotipo oficial D28.
- **Modalidade:** venda exclusivamente no atacado.
- **Pedido mínimo:** **R$ 150,00** em produtos (configurável pelo administrador; o frete não entra no cálculo do mínimo).
- **Aprovação de clientes:** preços e compras no atacado liberados somente para clientes aprovados.

## Estrutura do Projeto
- `backend/D28Atacado.sln`: solução .NET 8 contendo:
  - `backend/D28.Dominio`: entidades, agregados, objetos de valor, exceções, eventos e contratos de domínio.
  - `backend/D28.Aplicacao`: casos de uso, DTOs, opções fortemente tipadas e contratos de aplicação.
  - `backend/D28.Infraestrutura`: `D28DbContext`, configurações EF Core (`snake_case`), repositórios, unidade de trabalho e serviços externos.
  - `backend/D28.API`: controllers REST, middlewares centralizados (RFC 7807 `ProblemDetails`, correlação, cabeçalhos de segurança), Swagger/OpenAPI, CORS e Rate Limiting.
  - `backend/D28.Testes`: testes automatizados unitários e de integração (xUnit).
- `frontend/`: aplicação React + TypeScript + Vite organizada em `componentes`, `paginas`, `rotas`, `servicos`, `estados`, `hooks`, `tipagens`, `utilitarios`, `estilos` e `recursos`, com loja virtual (`/`) e painel administrativo independente (`/admin`).

## Ponto de Restauração
O estado original do repositório foi preservado no Git na tag anotada `ponto-de-restauracao-inicial`.

## Como Executar Localmente

### 1. Backend
1. Crie o banco PostgreSQL `d28_atacado`.
2. Defina a variável de ambiente `ConnectionStrings__PostgreSQL` (veja `backend/.env.example`) — nunca versione senhas reais.
3. Na pasta `backend`:
   ```powershell
   dotnet restore D28Atacado.sln
   dotnet test D28Atacado.sln
   dotnet run --project D28.API
   ```
   Swagger disponível em desenvolvimento em `/swagger`.

### 2. Frontend
1. Opcionalmente configure `frontend/.env` a partir de `frontend/.env.example`.
2. Na pasta `frontend`:
   ```powershell
   npm install
   npm run dev
   ```

## Progresso das Fases
- [x] **Fase 1 — Fundação:** estrutura DDD, solução `.sln`, projeto de testes, configuração EF Core + PostgreSQL, middlewares centralizados, Swagger/CORS/Rate Limit, frontend modular com roteamento e identidade D28.
- [x] **Fase 2 — Banco e Domínio:** modelagem completa das 24 tabelas PostgreSQL, objetos de valor (`Dinheiro`, `Email`, `DocumentoFiscal`, `Cep`, `Telefone`, `Slug`), regras de negócio, migration inicial (`EstruturaInicialD28Atacado`), repositórios EF Core e 26 testes automatizados.
- [x] **Fase 3 — Loja Virtual:** API de vitrine, categorias configuráveis, produtos, busca, paginação, detalhe com variações, proteção de preços atacado, `/sitemap.xml`, páginas React responsivas com logo oficial D28.
- [x] **Fase 4 — Clientes e Segurança:** hash PBKDF2-SHA512, autenticação JWT, RBAC (`Administrador`, `Gerente`, `Operador`), cadastro PF/PJ configurável, recuperação/redefinição de senha, fluxo de aprovação e área do cliente (`/minha-conta`).
- [ ] **Fase 5 — Compras (Carrinho, Pedido Mínimo e Checkout)**
- [ ] **Fase 6 — Integrações (Pagamentos, Webhooks, Frete e Rastreamento)**
- [ ] **Fase 7 — Painel Administrativo**
- [ ] **Fase 8 — Segurança, Auditoria, LGPD e Testes**
- [ ] **Fase 9 — Publicação (Render, Vercel e PostgreSQL)**
