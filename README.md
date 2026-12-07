# D28 Atacado

Base inicial da loja virtual D28, com identidade preto/branco/cinza, arquitetura em camadas inspirada em DDD e princípios SOLID, ASP.NET Core, React + TypeScript e PostgreSQL.

## Regra comercial já definida
- Loja exclusivamente atacadista.
- Pedido mínimo: R$ 150,00 (valor dos produtos, antes do frete).
- A API deve validar o mínimo; a validação no navegador é apenas informativa.

## Estrutura
- `backend/D28.Dominio`: entidades e regras de negócio.
- `backend/D28.Aplicacao`: casos de uso e contratos.
- `backend/D28.Infraestrutura`: persistência PostgreSQL com EF Core.
- `backend/D28.API`: aplicação HTTP.
- `frontend`: vitrine inicial responsiva em React + TypeScript.

## Requisitos para executar
- .NET 8 SDK
- Node.js 20+
- PostgreSQL 15+

## Configuração
1. Crie um banco PostgreSQL chamado `d28_atacado`.
2. Configure `ConnectionStrings__PostgreSQL` com a conexão do banco.
3. Na pasta `backend`, execute `dotnet restore` e `dotnet run --project D28.API`.
4. Na pasta `frontend`, execute `npm install` e `npm run dev`.

A conexão padrão local está documentada em `backend/D28.API/appsettings.Development.json`.
Altere usuário e senha antes de qualquer publicação. Não publique segredos no Git.

## Situação desta entrega
Esta é a fundação do projeto e uma primeira vitrine visual. Ainda não inclui integração real de pagamento, cálculo de frete, autenticação completa, painel administrativo conectado ao banco, upload de imagens ou emissão de pedidos persistidos. Esses módulos devem ser implementados e testados antes de abrir a loja ao público.
