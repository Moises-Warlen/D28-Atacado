# D28 Atacado

Plataforma completa de comércio eletrônico atacadista da **D28 Atacado**, desenvolvida em **C# / ASP.NET Core (.NET 8)** com arquitetura **DDD + SOLID**, **PostgreSQL (Entity Framework Core)** e **React + TypeScript (Vite)**.

## Identidade Visual e Regra Comercial
- **Paleta oficial:** estritamente preto, branco e escala de cinza, com logotipo oficial D28.
- **Modalidade:** venda exclusivamente no atacado.
- **Pedido mínimo:** **R$ 150,00** em produtos (configurável pelo administrador; o frete não entra no cálculo do mínimo).
- **Aprovação de clientes:** preços e compras no atacado liberados somente para clientes aprovados.

## Estrutura do Projeto
- `backend/D28Atacado.sln`: solução .NET 8 contendo:
  - `backend/D28.Dominio`: entidades, agregados, objetos de valor (`Dinheiro`, `Email`, `DocumentoFiscal`, `Cep`, `Telefone`, `Slug`), exceções, eventos e contratos de domínio.
  - `backend/D28.Aplicacao`: casos de uso (`Catalogo`, `Clientes`, `Compras`, `Administracao`, `Sistema`), DTOs, opções tipadas e contratos de serviços externos.
  - `backend/D28.Infraestrutura`: `D28DbContext` (24 tabelas PostgreSQL), configurações EF Core (`snake_case`), migration inicial (`EstruturaInicialD28Atacado`), repositórios, segurança (PBKDF2-SHA512 + JWT) e integrações (ViaCEP + Gateway de Pagamento).
  - `backend/D28.API`: controllers REST, middlewares centralizados (RFC 7807 `ProblemDetails`, correlação, cabeçalhos de segurança), Swagger/OpenAPI, CORS, Rate Limiting e RBAC (`Administrador`, `Gerente`, `Operador`).
  - `backend/D28.Testes`: 28 testes automatizados unitários e de integração (xUnit).
- `frontend/`: loja virtual responsiva (`/`) e painel administrativo independente (`/admin`) em React + TypeScript + Vite.
- `render.yaml`, `backend/Dockerfile`, `frontend/vercel.json` e `docs/IMPLANTACAO.md`: artefatos e guia completo de publicação em produção.

## Ponto de Restauração
O estado original do repositório foi preservado no Git na tag anotada `ponto-de-restauracao-inicial`.

## Como Executar Localmente

### 1. Backend
1. Crie o banco PostgreSQL `d28_atacado`.
2. Configure `ConnectionStrings__PostgreSQL` (veja `backend/.env.example`) e aplique a migration:
   ```powershell
   cd backend
   dotnet ef database update --project D28.Infraestrutura --startup-project D28.API
   dotnet test D28Atacado.sln
   dotnet run --project D28.API
   ```
   Swagger disponível em desenvolvimento em `/swagger`.

### 2. Frontend
```powershell
cd frontend
npm install
npm run dev
```

## Progresso das Fases
- [x] **Fase 1 — Fundação:** estrutura DDD, solução `.sln`, projeto de testes, EF Core + PostgreSQL, middlewares, Swagger/CORS/Rate Limit, frontend modular.
- [x] **Fase 2 — Banco e Domínio:** 24 tabelas PostgreSQL, objetos de valor, regras de domínio, migration inicial e repositórios EF Core.
- [x] **Fase 3 — Loja Virtual:** vitrine, categorias configuráveis, busca, paginação, detalhe com variações, proteção de preços atacado, `/sitemap.xml` e identidade visual com logo oficial D28.
- [x] **Fase 4 — Clientes e Segurança:** hash PBKDF2-SHA512, JWT, RBAC, cadastro PF/PJ configurável, recuperação/redefinição de senha, aprovação e área do cliente.
- [x] **Fase 5 — Compras:** carrinho persistido, barra e trava de pedido mínimo R$ 150,00 (sem frete), cupons, checkout completo e pedidos com isolamento por cliente.
- [x] **Fase 6 — Integrações:** adaptador de gateway de pagamento (sem simulação de aprovação), webhook HMAC idempotente, consulta real ViaCEP, regras de frete configuráveis e rastreamento.
- [x] **Fase 7 — Painel Administrativo:** área independente `/admin` com login administrativo, dashboard executivo, gestão de produtos/categorias, aprovação de clientes, pedidos/rastreamento e configurações comerciais.
- [x] **Fase 8 — Segurança, Auditoria, LGPD e Testes:** política LGPD, logs de auditoria, proteção contra acesso a pedidos de terceiros, proteção PCI-DSS de cartão e 28 testes automatizados passando.
- [x] **Fase 9 — Publicação:** `Dockerfile`, `render.yaml`, `frontend/vercel.json` e guia operacional em `docs/IMPLANTACAO.md`.
