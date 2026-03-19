# CleanCommerce

Uma API REST de e-commerce construída do zero com .NET 8, seguindo os princípios da Clean Architecture. O projeto nasceu como um exercício prático para consolidar conhecimentos em arquitetura de software, CQRS, autenticação com JWT e boas práticas de desenvolvimento com C#.

---

## O que foi construído

A aplicação cobre o ciclo completo de um e-commerce básico: cadastro e autenticação de usuários, gerenciamento de produtos, carrinho de compras e pedidos. Tudo isso organizado em camadas bem definidas, onde cada parte do sistema tem uma responsabilidade clara e não depende de nada que não deveria.

O backend expõe uma API documentada via Swagger, protegida por JWT e com cache em Redis para reduzir consultas repetidas ao banco.

---

## O que foi aprendido

**Clean Architecture na prática** — separar o domínio das dependências externas não é só teoria. Quando o banco foi trocado de SQL Server para MySQL no meio do projeto, apenas a camada de infraestrutura precisou ser alterada. O domínio e a aplicação não souberam que algo mudou.

**CQRS com MediatR** — dividir as operações entre Commands (escrita) e Queries (leitura) torna o código muito mais fácil de navegar e testar. Cada handler tem uma única razão para existir.

**Pipeline de validação** — usar `IPipelineBehavior` do MediatR para interceptar todas as requisições e validar com FluentValidation antes de chegar no handler elimina código repetitivo e garante consistência.

**Resiliência de infraestrutura** — o Redis não estar disponível não deve derrubar a aplicação. Aprendemos a configurar `AbortOnConnectFail = false` e tratar `RedisConnectionException` para que o cache seja opcional, não um ponto de falha.

**JWT e Claims** — o token carrega as informações do usuário (id, email, nome, role). Subir o token errado ou esquecer o prefixo `Bearer` são erros comuns no início — e agora já sabemos onde olhar quando um 401 aparece.

---

## Tecnologias

| Tecnologia | Uso |
|---|---|
| .NET 8 / ASP.NET Core | Framework principal |
| Entity Framework Core 8 + Pomelo MySQL | ORM e banco de dados |
| MediatR 14 | Implementação do padrão CQRS |
| FluentValidation | Validação de comandos e queries |
| BCrypt.Net-Next | Hash de senhas |
| JWT Bearer | Autenticação e autorização |
| StackExchange.Redis | Cache distribuído |
| Swashbuckle | Documentação via Swagger |

---

## Arquitetura

```
src/
  CleanCommerce.Domain/           # Entidades, enums e interfaces
  CleanCommerce.Application/      # Casos de uso, DTOs, validações
  CleanCommerce.Infrastructure/   # EF Core, repositórios, JWT, Redis
  CleanCommerce.API/              # Controllers, middleware, Program.cs
```

A dependência flui sempre de fora para dentro: a API conhece a Application, a Infrastructure implementa contratos do Domain. O Domain não conhece ninguém.

---

## Pré-requisitos

- .NET 8 SDK
- MySQL 8.0 rodando em `localhost:3306`
- Redis (opcional — a aplicação funciona sem ele, apenas sem cache)

---

## Como rodar

**1. Clone o repositório**
```bash
git clone <url-do-repositorio>
cd dotnet_cleancommerce
```

**2. Configure a conexão com o banco**

Edite `src/CleanCommerce.API/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=CleanCommerceDb;Uid=SEU_USER;Pwd=SUA_SENHA;",
  "Redis": "localhost:6379"
},
"JwtSettings": {
  "Secret": "TROQUE_POR_UMA_CHAVE_FORTE_COM_PELO_MENOS_32_CARACTERES"
}
```

**3. Aplique as migrations**
```bash
dotnet ef database update --project src/CleanCommerce.Infrastructure --startup-project src/CleanCommerce.API
```

**4. Suba a API**
```bash
dotnet run --project src/CleanCommerce.API
```

Acesse `http://localhost:5020/swagger` para ver a documentação interativa.

---

## Fluxo de uso

### Autenticação

Registre um usuário:
```http
POST /api/auth/register
{
  "name": "João Silva",
  "email": "joao@email.com",
  "password": "123456"
}
```

Faça login para obter o token:
```http
POST /api/auth/login
{
  "email": "joao@email.com",
  "password": "123456"
}
```

Use o token retornado no header de todas as requisições autenticadas:
```
Authorization: Bearer SEU_TOKEN_AQUI
```

No Swagger, clique em **Authorize** e insira `Bearer SEU_TOKEN_AQUI`.

---

### Produtos

Listar produtos (público):
```http
GET /api/Products
GET /api/Products?category=Calçados
```

Criar produto (requer role Admin):
```http
POST /api/Products
{
  "name": "Tênis Nike Air",
  "description": "Tênis esportivo confortável",
  "price": 299.90,
  "stock": 50,
  "category": "Calçados"
}
```

Para promover um usuário a Admin, execute no MySQL:
```sql
UPDATE Users SET Role = 2 WHERE Email = 'joao@email.com';
```
Depois faça login novamente para obter um token com a nova role.

---

### Carrinho

```http
POST /api/Cart
{ "productId": "ID_DO_PRODUTO", "quantity": 2 }

GET /api/Cart

DELETE /api/Cart/{productId}

DELETE /api/Cart
```

---

### Pedidos

Crie um pedido a partir dos itens do carrinho ou passando os itens diretamente:
```http
POST /api/Orders
{
  "shippingAddress": "Rua das Flores, 123 - São Paulo/SP",
  "items": [
    { "productId": "ID_DO_PRODUTO", "quantity": 2 }
  ]
}
```

Ao criar um pedido, o estoque dos produtos é deduzido automaticamente e o carrinho é limpo.

Listar pedidos do usuário logado:
```http
GET /api/Orders
```

Atualizar status (requer role Admin):
```http
PATCH /api/Orders/{id}/status
{ "status": 2 }
```

| Valor | Status |
|---|---|
| 1 | Pending |
| 2 | Processing |
| 3 | Shipped |
| 4 | Delivered |
| 5 | Cancelled |

---

## Estrutura dos commits

```
chore: initial solution scaffold with 4-layer Clean Architecture
feat(domain): add entities, enums, and repository interfaces
feat(application): add CQRS handlers, validators, DTOs, and DI setup
feat(infrastructure): add EF Core DbContext, repositories, JWT and Redis services
feat(api): add controllers, exception middleware, Program.cs, and initial EF migration
chore: switch database provider from SQL Server to MySQL (Pomelo)
fix(infrastructure): make CacheService resilient to Redis connection failures
```
