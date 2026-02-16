# Sales Microservice

[English](README.md) | [Português](README.pt.md)

Microservices system for sales management, built with .NET and following Clean Architecture and Domain-Driven Design (DDD) principles.

## 📋 Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Technologies](#technologies)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [How to Run](#how-to-run)
- [Endpoints](#endpoints)
- [Messaging](#messaging)

## 🎯 Overview

**Sales Microservice** is a microservices-based application that manages products and shopping carts. The system consists of two main microservices that communicate asynchronously through messaging.

### Microservices

1. **Products.API** - Product Management
   - Full CRUD for products
   - Integration event publishing (creation, update, and deletion)
   - MongoDB persistence

2. **Cart.API** - Shopping Cart Management
   - Cart creation and management
   - Product addition/removal
   - Cart finalization
   - Local product cache (synchronized via events)
   - PostgreSQL persistence

## 🏗️ Architecture

The project follows **Clean Architecture** principles with the following layers:

```
                 ┌─────────────────────────┐
                 │       API Layer         │
                 │  (Controllers, DTOs)    │
                 └───────────┬─────────────┘
                             │
              ┌──────────────┴──────────────┐
              │                             │
              ▼                             ▼
┌─────────────────────────┐   ┌─────────────────────────┐
│   Application Layer     │   │  Infrastructure Layer   │
│ (Use Cases, Commands,   │   │ (Repositories, DbContext│
│  Queries, Validators)   │   │  Messaging, External)   │
└───────────┬─────────────┘   └───────────┬─────────────┘
            │                             │
            └──────────────┬──────────────┘
                           │
                           ▼
              ┌─────────────────────────┐
              │     Domain Layer        │
              │  (Entities, Interfaces, │
              │    Business Rules)      │
              └─────────────────────────┘
```

**Dependency Flow (Dependency Inversion Principle):**

- **Domain** is the core and has no dependencies
- **Application** depends only on Domain (defines use cases)
- **Infrastructure** depends only on Domain (implements interfaces)
- **API** depends on all layers and performs Dependency Injection

### Microservices Communication Diagram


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

### Event Flow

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

## 🚀 Technologies

### Backend

- **.NET 8.0** - Main framework
- **C# 12** - Programming language

### Architecture and Patterns

- **Clean Architecture** - Separation of concerns
- **CQRS** - Command Query Responsibility Segregation
- **MediatR** - Mediator Pattern implementation
- **FluentValidation** - Input data validation

### Persistence

- **MongoDB** - NoSQL database for products
- **PostgreSQL** - Relational database for carts
- **Entity Framework Core** - ORM for PostgreSQL

### Messaging

- **RabbitMQ** - Message broker
- **MassTransit** - Messaging framework

### Containerization

- **Docker** - Application containerization
- **Docker Compose** - Container orchestration

### Tools

- **Swagger/OpenAPI** - API documentation
- **Health Checks** - Service health monitoring

## 📁 Project Structure

```
SalesMicroService2/
│
├── BuildingBlocks.Contracts/          # Shared contracts
│   ├── Messaging/                     # Message contracts
│   │   └── MessageContracts.cs        # Queue names
│   └── Products/                      # Product events
│       ├── ProductCreatedIntegrationEvent.cs
│       ├── ProductUpdatedIntegrationEvent.cs
│       └── ProductDeletedIntegrationEvent.cs
│
├── Products.API/                      # Products API
│   ├── Controllers/
│   │   └── ProductsController.cs      # Product endpoints
│   ├── Program.cs                     # Application configuration
│   ├── appsettings.json              # Settings
│   └── Dockerfile                     # Docker image
│
├── Products.Application/              # Products use cases
│   └── Products/
│       ├── CreateProduct/            # Create product
│       ├── UpdateProduct/            # Update product
│       ├── DeleteProduct/            # Delete product
│       ├── GetProduct/               # Get product
│       └── GetAllProducts/           # List products
│
├── Products.Domain/                   # Products domain
│   ├── Entities/                     # Domain entities
│   └── Interfaces/                   # Repository interfaces
│
├── Products.Infrastructure/           # Products infrastructure
│   ├── Repositories/                 # Repository implementations
│   ├── Messaging/                    # Event publishers
│   ├── MongoContext.cs              # MongoDB context
│   └── MongoDbSettings.cs           # MongoDB settings
│
├── Cart.API/                         # Cart API
│   ├── Controllers/
│   │   └── CartController.cs         # Cart endpoints
│   ├── Program.cs                    # Application configuration
│   ├── appsettings.json             # Settings
│   └── Dockerfile                    # Docker image
│
├── Cart.Application/                 # Cart use cases
│   └── Carts/
│       ├── CreateCart/              # Create cart
│       ├── GetCart/                 # Get cart
│       ├── AddProductToCart/        # Add product
│       ├── RemoveProductFromCart/   # Remove product
│       ├── FinalizeCart/            # Finalize cart
│       └── DeleteCart/              # Delete cart
│
├── Cart.Domain/                      # Cart domain
│   ├── Entities/                    # Domain entities
│   ├── Interfaces/                  # Repository interfaces
│   └── Exception/                   # Domain exceptions
│
├── Cart.Infrastructure/              # Cart infrastructure
│   ├── Repositories/                # Repository implementations
│   ├── Messaging/                   # Event consumers
│   │   ├── ProductCreatedConsumer.cs
│   │   ├── ProductUpdatedConsumer.cs
│   │   └── ProductDeletedConsumer.cs
│   ├── Migrations/                  # EF Core migrations
│   └── CartDbContext.cs            # Entity Framework context
│
├── Gateway.API/                      # API Gateway (future)
│
├── docker-compose.yml               # Container orchestration
└── docker-compose.override.yml      # Development overrides
```

## 📋 Prerequisites

Before running the project, make sure you have installed:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)

## ▶️ How to Run

### Option 1: Using Docker Compose (Recommended)

1. Clone the repository:

```bash
git clone <repository-url>
cd SalesMicroService2
```

2. Start infrastructure services:

```bash
docker-compose up -d
```

This will start:

- **MongoDB** on port `27017`
- **PostgreSQL** on port `5432`
- **RabbitMQ** on port `5672` (Management UI on port `15672`)

3. Run Cart database migrations:

```bash
cd Cart.API
dotnet ef database update
```

4. Run the microservices:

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

### Option 2: Full Docker build

Uncomment the microservices sections in the `docker-compose.yml` file and run:

```bash
docker-compose up --build
```

### Accessing the applications

- **Products API**: http://localhost:5001
  - Swagger: http://localhost:5001/swagger
  - Health: http://localhost:5001/health

- **Cart API**: http://localhost:5002
  - Swagger: http://localhost:5002/swagger
  - Health: http://localhost:5002/health

- **RabbitMQ Management**: http://localhost:15672
  - Username: `guest`
  - Password: `guest`

## 📡 Endpoints

### Products API

| Method | Endpoint         | Description            |
| ------ | ---------------- | ---------------------- |
| POST   | `/products`      | Create a new product   |
| GET    | `/products`      | List all products      |
| GET    | `/products/{id}` | Get a specific product |
| PUT    | `/products/{id}` | Update a product       |
| DELETE | `/products/{id}` | Delete a product       |

**Product creation example:**

```json
POST /products
{
  "name": "Dell Notebook",
  "description": "Dell Inspiron 15 Notebook",
  "price": 3500.00,
  "stockQuantity": 10
}
```

### Cart API

| Method | Endpoint                              | Description              |
| ------ | ------------------------------------- | ------------------------ |
| POST   | `/cart`                               | Create a new cart        |
| GET    | `/cart/{cartId}`                      | Get a specific cart      |
| POST   | `/cart/{cartId}/products`             | Add product to cart      |
| DELETE | `/cart/{cartId}/products/{productId}` | Remove product from cart |
| POST   | `/cart/{cartId}/finalize`             | Finalize the cart        |
| DELETE | `/cart/{cartId}`                      | Delete a cart            |

**Add product to cart example:**

```json
POST /cart/{cartId}/products
{
  "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "quantity": 2
}
```

## 📨 Messaging

The system uses **RabbitMQ** with **MassTransit** for asynchronous communication between microservices.

### Queues and Events

| Queue                      | Event                            | Description               |
| -------------------------- | -------------------------------- | ------------------------- |
| `products.product-created` | `ProductCreatedIntegrationEvent` | Notifies product creation |
| `products.product-updated` | `ProductUpdatedIntegrationEvent` | Notifies product update   |
| `products.product-deleted` | `ProductDeletedIntegrationEvent` | Notifies product deletion |

### Event Flow

1. **Products API** publishes events when products are created, updated, or deleted
2. **Cart API** consumes these events and maintains a local cache of products
3. The cache allows Cart API to function even if Products API is unavailable

## 🔧 Configuration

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

## 🧪 Testing

### Testing the complete flow:

1. **Create a product** (Products API):

```bash
curl -X POST http://localhost:5001/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test Product",
    "description": "Product description",
    "price": 99.90,
    "stockQuantity": 10
  }'
```

2. **Check the event in RabbitMQ**:
   - Access http://localhost:15672
   - Check the queue `products.product-created`

3. **Create a cart** (Cart API):

```bash
curl -X POST http://localhost:5002/cart
```

4. **Add product to cart**:

```bash
curl -X POST http://localhost:5002/cart/{cartId}/products \
  -H "Content-Type: application/json" \
  -d '{
    "productId": "{productId}",
    "quantity": 2
  }'
```

## 🤝 Contributing

1. Fork the project
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is for demonstration purposes only.

## 👥 Authors

- Developed as a .NET microservices demostration project

---

**Important notes:**

- Make sure the necessary ports are available
- Docker containers must be running for proper functionality
- Check the logs if you encounter issues: `docker-compose logs -f`
