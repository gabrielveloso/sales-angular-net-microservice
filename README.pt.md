# Sales Microservice

[English](README.md) | [Português](README.pt.md)

Sistema de microserviços para gerenciamento de vendas, construído com .NET e seguindo os princípios de Clean Architecture e Domain-Driven Design (DDD).

## 📋 Índice

- [Visão Geral](#visão-geral)
- [Arquitetura](#arquitetura)
- [Tecnologias Utilizadas](#tecnologias-utilizadas)
- [Estrutura do Projeto](#estrutura-do-projeto)
- [Pré-requisitos](#pré-requisitos)
- [Como Executar](#como-executar)
- [Endpoints](#endpoints)
- [Mensageria](#mensageria)

## 🎯 Visão Geral

O **Sales Microservice** é uma aplicação baseada em microserviços que gerencia produtos e carrinhos de compras. O sistema é composto por dois microserviços principais que se comunicam de forma assíncrona através de mensageria.

### Microserviços

1. **Products.API** - Gerenciamento de produtos
   - CRUD completo de produtos
   - Publicação de eventos de integração (criação, atualização e exclusão)
   - Persistência em MongoDB

2. **Cart.API** - Gerenciamento de carrinhos de compras
   - Criação e gerenciamento de carrinhos
   - Adição/remoção de produtos
   - Finalização de carrinhos
   - Cache local de produtos (sincronizado via eventos)
   - Persistência em PostgreSQL

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture** com as seguintes camadas:

```
                 ┌─────────────────────────┐
                 │     Camada API        │
                 │  (Controllers, DTOs)    │
                 └───────────┬─────────────┘
                             │
              ┌──────────────┴──────────────┐
              │                             │
              ▼                             ▼
┌─────────────────────────┐   ┌─────────────────────────┐
│  Camada Application      │   │ Camada Infrastructure   │
│ (Casos de Uso, Comandos,│   │ (Repositórios, DbContext│
│  Consultas, Validadores) │   │  Mensageria, Externos)   │
└───────────┬─────────────┘   └───────────┬─────────────┘
            │                             │
            └──────────────┬──────────────┘
                           │
                           ▼
              ┌─────────────────────────┐
              │   Camada Domain        │
              │  (Entidades, Interfaces,│
              │    Regras de Negócio)   │
              └─────────────────────────┘
```

**Fluxo de Dependências (Princípio da Inversão de Dependência):**

- **Domain** é o núcleo e não tem dependências
- **Application** depende apenas do Domain (define casos de uso)
- **Infrastructure** depende apenas do Domain (implementa interfaces)
- **API** depende de todas as camadas e realiza a Injeção de Dependência

### Diagrama de Comunicação entre Microserviços

```mermaid
graph TB
    subgraph "Products Microservice"
        PA[Products.API]
        PP[Products.Application]
        PD[Products.Domain]
        PI[Products.Infrastructure]
        MongoDB[(MongoDB)]

        PA --> PP
        PA --> PI
        PP --> PD
        PI --> PD
        PI --> MongoDB
    end

    subgraph "Cart Microservice"
        CA[Cart.API]
        CP[Cart.Application]
        CD[Cart.Domain]
        CI[Cart.Infrastructure]
        PostgreSQL[(PostgreSQL)]

        CA --> CP
        CA --> CI
        CP --> CD
        CI --> CD
        CI --> PostgreSQL
    end

    subgraph "Message Broker"
        RMQ[RabbitMQ]
    end

    subgraph "Shared"
        BBC[BuildingBlocks.Contracts]
    end

    PI -->|Publish Events| RMQ
    RMQ -->|Consume Events| CI

    PA -.->|Uses| BBC
    CA -.->|Uses| BBC

    style PA fill:#4CAF50
    style CA fill:#2196F3
    style RMQ fill:#FF9800
    style MongoDB fill:#47A248
    style PostgreSQL fill:#336791
    style BBC fill:#9C27B0
```

### Fluxo de Eventos

```mermaid
sequenceDiagram
    participant Client
    participant ProductsAPI
    participant RabbitMQ
    participant CartAPI
    participant MongoDB
    participant PostgreSQL

    Client->>ProductsAPI: POST /products (Create Product)
    ProductsAPI->>MongoDB: Save Product
    MongoDB-->>ProductsAPI: Product Saved
    ProductsAPI->>RabbitMQ: Publish ProductCreatedEvent
    ProductsAPI-->>Client: 201 Created

    RabbitMQ->>CartAPI: Consume ProductCreatedEvent
    CartAPI->>PostgreSQL: Cache Product Info
    PostgreSQL-->>CartAPI: Product Cached

    Client->>CartAPI: POST /cart (Create Cart)
    CartAPI->>PostgreSQL: Create Cart
    PostgreSQL-->>CartAPI: Cart Created
    CartAPI-->>Client: 200 OK

    Client->>CartAPI: POST /cart/{id}/products (Add Product)
    CartAPI->>PostgreSQL: Add Product to Cart
    PostgreSQL-->>CartAPI: Product Added
    CartAPI-->>Client: 200 OK
```

## 🚀 Tecnologias Utilizadas

### Backend

- **.NET 8.0** - Framework principal
- **C# 12** - Linguagem de programação

### Arquitetura e Padrões

- **Clean Architecture** - Separação de responsabilidades
- **CQRS** - Segregação de comandos e consultas
- **MediatR** - Implementação de Mediator Pattern
- **FluentValidation** - Validação de entrada de dados

### Persistência

- **MongoDB** - Banco de dados NoSQL para produtos
- **PostgreSQL** - Banco de dados relacional para carrinhos
- **Entity Framework Core** - ORM para PostgreSQL

### Mensageria

- **RabbitMQ** - Message broker
- **MassTransit** - Framework de mensageria

### Containerização

- **Docker** - Containerização das aplicações
- **Docker Compose** - Orquestração de containers

### Ferramentas

- **Swagger/OpenAPI** - Documentação de APIs
- **Health Checks** - Monitoramento de saúde dos serviços

## 📁 Estrutura do Projeto

```
SalesMicroService2/
│
├── BuildingBlocks.Contracts/          # Contratos compartilhados
│   ├── Messaging/                     # Contratos de mensagens
│   │   └── MessageContracts.cs        # Nomes das filas
│   └── Products/                      # Eventos de produtos
│       ├── ProductCreatedIntegrationEvent.cs
│       ├── ProductUpdatedIntegrationEvent.cs
│       └── ProductDeletedIntegrationEvent.cs
│
├── Products.API/                      # API de Produtos
│   ├── Controllers/
│   │   └── ProductsController.cs      # Endpoints de produtos
│   ├── Program.cs                     # Configuração da aplicação
│   ├── appsettings.json              # Configurações
│   └── Dockerfile                     # Imagem Docker
│
├── Products.Application/              # Casos de uso de Produtos
│   └── Products/
│       ├── CreateProduct/            # Criar produto
│       ├── UpdateProduct/            # Atualizar produto
│       ├── DeleteProduct/            # Deletar produto
│       ├── GetProduct/               # Obter produto
│       └── GetAllProducts/           # Listar produtos
│
├── Products.Domain/                   # Domínio de Produtos
│   ├── Entities/                     # Entidades de domínio
│   └── Interfaces/                   # Interfaces de repositórios
│
├── Products.Infrastructure/           # Infraestrutura de Produtos
│   ├── Repositories/                 # Implementação de repositórios
│   ├── Messaging/                    # Publishers de eventos
│   ├── MongoContext.cs              # Contexto do MongoDB
│   └── MongoDbSettings.cs           # Configurações do MongoDB
│
├── Cart.API/                         # API de Carrinho
│   ├── Controllers/
│   │   └── CartController.cs         # Endpoints de carrinho
│   ├── Program.cs                    # Configuração da aplicação
│   ├── appsettings.json             # Configurações
│   └── Dockerfile                    # Imagem Docker
│
├── Cart.Application/                 # Casos de uso de Carrinho
│   └── Carts/
│       ├── CreateCart/              # Criar carrinho
│       ├── GetCart/                 # Obter carrinho
│       ├── AddProductToCart/        # Adicionar produto
│       ├── RemoveProductFromCart/   # Remover produto
│       ├── FinalizeCart/            # Finalizar carrinho
│       └── DeleteCart/              # Deletar carrinho
│
├── Cart.Domain/                      # Domínio de Carrinho
│   ├── Entities/                    # Entidades de domínio
│   ├── Interfaces/                  # Interfaces de repositórios
│   └── Exception/                   # Exceções de domínio
│
├── Cart.Infrastructure/              # Infraestrutura de Carrinho
│   ├── Repositories/                # Implementação de repositórios
│   ├── Messaging/                   # Consumers de eventos
│   │   ├── ProductCreatedConsumer.cs
│   │   ├── ProductUpdatedConsumer.cs
│   │   └── ProductDeletedConsumer.cs
│   ├── Migrations/                  # Migrações EF Core
│   └── CartDbContext.cs            # Contexto do Entity Framework
│
├── Gateway.API/                      # API Gateway (futuro)
│
├── docker-compose.yml               # Orquestração de containers
└── docker-compose.override.yml      # Overrides para desenvolvimento
```

## 📋 Pré-requisitos

Antes de executar o projeto, certifique-se de ter instalado:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [Visual Studio Code](https://code.visualstudio.com/)

## ▶️ Como Executar

### Opção 1: Usando Docker Compose (Recomendado)

1. Clone o repositório:

```bash
git clone <url-do-repositorio>
cd SalesMicroService2
```

2. Inicie os serviços de infraestrutura:

```bash
docker-compose up -d
```

Isso iniciará:

- **MongoDB** na porta `27017`
- **PostgreSQL** na porta `5432`
- **RabbitMQ** na porta `5672` (Management UI na porta `15672`)

3. Execute as migrações do banco de dados do Cart:

```bash
cd Cart.API
dotnet ef database update
```

4. Execute os microserviços:

**Terminal 1 - Products API:**

```bash
cd Products.API
dotnet run
```

**Terminal 2 - Cart API:**

```bash
cd Cart.API
dotnet run
```

### Opção 2: Build completo com Docker

Descomente as seções dos microserviços no arquivo `docker-compose.yml` e execute:

```bash
docker-compose up --build
```

### Acessando as aplicações

- **Products API**: http://localhost:5001
  - Swagger: http://localhost:5001/swagger
  - Health: http://localhost:5001/health

- **Cart API**: http://localhost:5002
  - Swagger: http://localhost:5002/swagger
  - Health: http://localhost:5002/health

- **RabbitMQ Management**: http://localhost:15672
  - Usuário: `guest`
  - Senha: `guest`

## 📡 Endpoints

### Products API

| Método | Endpoint         | Descrição                   |
| ------ | ---------------- | --------------------------- |
| POST   | `/products`      | Cria um novo produto        |
| GET    | `/products`      | Lista todos os produtos     |
| GET    | `/products/{id}` | Obtém um produto específico |
| PUT    | `/products/{id}` | Atualiza um produto         |
| DELETE | `/products/{id}` | Deleta um produto           |

**Exemplo de criação de produto:**

```json
POST /products
{
  "name": "Notebook Dell",
  "description": "Notebook Dell Inspiron 15",
  "price": 3500.00,
  "stockQuantity": 10
}
```

### Cart API

| Método | Endpoint                              | Descrição                    |
| ------ | ------------------------------------- | ---------------------------- |
| POST   | `/cart`                               | Cria um novo carrinho        |
| GET    | `/cart/{cartId}`                      | Obtém um carrinho específico |
| POST   | `/cart/{cartId}/products`             | Adiciona produto ao carrinho |
| DELETE | `/cart/{cartId}/products/{productId}` | Remove produto do carrinho   |
| POST   | `/cart/{cartId}/finalize`             | Finaliza o carrinho          |
| DELETE | `/cart/{cartId}`                      | Deleta um carrinho           |

**Exemplo de adição de produto ao carrinho:**

```json
POST /cart/{cartId}/products
{
  "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "quantity": 2
}
```

## 📨 Mensageria

O sistema utiliza **RabbitMQ** com **MassTransit** para comunicação assíncrona entre microserviços.

### Filas e Eventos

| Fila                       | Evento                           | Descrição                       |
| -------------------------- | -------------------------------- | ------------------------------- |
| `products.product-created` | `ProductCreatedIntegrationEvent` | Notifica criação de produto     |
| `products.product-updated` | `ProductUpdatedIntegrationEvent` | Notifica atualização de produto |
| `products.product-deleted` | `ProductDeletedIntegrationEvent` | Notifica exclusão de produto    |

### Fluxo de Eventos

1. **Products API** publica eventos quando produtos são criados, atualizados ou deletados
2. **Cart API** consome esses eventos e mantém um cache local dos produtos
3. O cache permite que o Cart API funcione mesmo se o Products API estiver indisponível

## 🔧 Configuração

### MongoDB (Products)

```json
"MongoDbSettings": {
  "ConnectionString": "mongodb://root:example@localhost:27017",
  "DatabaseName": "ProductsDb"
}
```

### PostgreSQL (Cart)

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=cartdb;Username=postgres;Password=example"
}
```

### RabbitMQ

```json
"RabbitMQ": {
  "Host": "localhost"
}
```

## 🧪 Testes

### Testando o fluxo completo:

1. **Criar um produto** (Products API):

```bash
curl -X POST http://localhost:5001/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Produto Teste",
    "description": "Descrição do produto",
    "price": 99.90,
    "stockQuantity": 10
  }'
```

2. **Verificar o evento no RabbitMQ**:
   - Acesse http://localhost:15672
   - Verifique a fila `products.product-created`

3. **Criar um carrinho** (Cart API):

```bash
curl -X POST http://localhost:5002/cart
```

4. **Adicionar produto ao carrinho**:

```bash
curl -X POST http://localhost:5002/cart/{cartId}/products \
  -H "Content-Type: application/json" \
  -d '{
    "productId": "{productId}",
    "quantity": 2
  }'
```

## 🤝 Contribuindo

1. Faça um fork do projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## 📝 Licença

Este projeto é apenas para fins demostrativos.

## 👥 Autores

- Desenvolvido como projeto de demostração de microserviços com .NET

---

**Observações importantes:**

- Certifique-se de que as portas necessárias estão disponíveis
- Os containers Docker precisam estar em execução para o funcionamento correto
- Verifique os logs em caso de problemas: `docker-compose logs -f`
