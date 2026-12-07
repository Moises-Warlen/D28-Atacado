# Guia de Implantação em Produção — D28 Atacado

Este guia cobre a publicação segura da plataforma **D28 Atacado** com:
- **Backend (.NET 8 + DDD):** Render (`render.yaml` + `backend/Dockerfile`)
- **Banco de Dados:** PostgreSQL gerenciado (Render PostgreSQL ou equivalente)
- **Frontend (React + TypeScript + Vite):** Vercel (`frontend/vercel.json`)

---

## 1. Variáveis de Ambiente Obrigatórias (Backend / Render)

Nunca armazene segredos no código-fonte. Configure no painel do Render:

| Variável | Descrição |
| :--- | :--- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__PostgreSQL` | String de conexão do PostgreSQL gerenciado (SSL habilitado) |
| `Jwt__ChaveSecreta` | Chave aleatória segura com no mínimo 32 caracteres |
| `Jwt__Emissor` | `D28.Atacado.API` |
| `Jwt__Audiencia` | `D28.Atacado.Clientes` |
| `Cors__OrigensPermitidas__0` | URL oficial do frontend (ex.: `https://d28atacado.com.br`) |
| `Pagamento__Provedor` | Nome do provedor configurado (ex.: `MercadoPago`) |
| `Pagamento__AccessToken` | Credencial secreta do gateway de pagamento |
| `Pagamento__WebhookSecret` | Segredo HMAC para validação de assinatura dos webhooks |
| `D28_ADMIN_INICIAL_EMAIL` | E-mail do primeiro administrador (remova após o 1º acesso se desejar) |
| `D28_ADMIN_INICIAL_SENHA` | Senha forte do primeiro administrador |

---

## 2. Aplicação de Migrations em Produção (PostgreSQL)

Execute as migrations versionadas do Entity Framework Core apontando para o PostgreSQL de destino:

```powershell
$env:ConnectionStrings__PostgreSQL = "Host=...;Port=5432;Database=d28_atacado;Username=...;Password=...;SSL Mode=Require"
cd backend
dotnet ef database update --project D28.Infraestrutura --startup-project D28.API
```

Ou gere um script SQL idempotente para execução controlada em janela de manutenção:

```powershell
dotnet ef migrations script --idempotent --project D28.Infraestrutura --startup-project D28.API -o migracao-producao.sql
```

---

## 3. Publicação do Frontend (Vercel)

1. Conecte o repositório na Vercel com **Root Directory** = `frontend`.
2. Framework Preset: **Vite** (`npm run build`, saída `dist`).
3. Configure a variável de ambiente:
   - `VITE_API_URL=https://api.seu-dominio.com.br` (ou URL do serviço Render).
4. Configure o domínio próprio e ative HTTPS automático (TLS/Let's Encrypt gerenciado pela Vercel).

---

## 4. Backup e Recuperação do PostgreSQL

### Backup lógico diário (`pg_dump`)
```bash
pg_dump "$DATABASE_URL" --format=custom --no-owner --file="backup-d28-$(date +%F).dump"
```

### Restauração (`pg_restore`)
```bash
pg_restore --clean --if-exists --no-owner --dbname="$DATABASE_URL" backup-d28-AAAA-MM-DD.dump
```

---

## 5. Checklist de Verificação Pós-Publicação
1. `GET https://api.seu-dominio.com.br/api/saude` retorna `situacao: "operacional"` e `bancoDeDados: "conectado"`.
2. `GET https://api.seu-dominio.com.br/api/regras-comerciais` retorna `pedidoMinimo: 150.00`.
3. `GET https://api.seu-dominio.com.br/sitemap.xml` retorna XML válido.
4. Cadastro de cliente entra como `AguardandoAprovacao` e mantém preços ocultos até aprovação no `/admin`.
5. Webhook de pagamento rejeita assinatura inválida (`401`) e processa eventos assinados de forma idempotente.
