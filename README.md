# 🛒 OrderService Microservice — Clean Architecture (.NET 8)

This repository hosts a cleanly architected **OrderService** microservice using **.NET 8**, showcasing domain-driven design principles with modern microservice patterns and integrations like **Redis**, **Kafka**, **MediatR**, and **Polly**.

---

## ✨ Key Features

- ✅ RESTful APIs using ASP.NET Core (.NET 8)
- ✅ Clean Architecture with strict separation of concerns
- ✅ CQRS implementation using **MediatR**
- ✅ Asynchronous messaging using **Kafka**
- ✅ Distributed caching with **Redis**
- ✅ Resilient HTTP communication using **Polly**
- ✅ Docker‑based local development
- ✅ Cloud‑ready (AWS‑friendly architecture)

---

## 🧱 Architecture Overview

The solution follows **Clean Architecture**, ensuring independence between business logic and external frameworks.

```
├── WebAPI/                # API Layer
│   ├── Controllers/       # REST Controllers
│   └── Program.cs         # Application bootstrap & middleware

├── Application/           # Application Layer
│   ├── Commands/          # CQRS Commands
│   ├── Queries/           # CQRS Queries
│   ├── Handlers/          # MediatR Handlers
│   ├── DTOs/              # Data Transfer Objects
│   └── Interfaces/        # Abstractions for infrastructure

├── Core/                  # Domain Layer
│   └── Entities/          # Domain entities (Order, OrderItem)

├── Infrastructure/        # Infrastructure Layer
│   ├── Repositories/      # EF Core persistence
│   ├── Messaging/         # Kafka producer
│   └── Services/          # External integrations (Notification, Cache)
```

### 🧠 Why Clean Architecture?
- Business rules are independent of frameworks
- High testability
- Easy to replace infrastructure components
- Scales well in large enterprise systems

---

## 🔧 Technology Stack

| Technology | Purpose |
|-----------|--------|
| **ASP.NET Core (.NET 8)** | REST API framework |
| **MediatR** | CQRS & request handling |
| **EF Core** | Data access (In‑Memory / SQL ready) |
| **Kafka (Confluent.Kafka)** | Event‑driven communication |
| **Redis** | Distributed caching |
| **Polly** | Retry & resilience policies |
| **Docker / Docker Compose** | Local orchestration |
| **Swagger (OpenAPI)** | API documentation |

---

## 🔄 Integration Flow

### Order Creation (POST /orders)

1. Client submits order request
2. Command handled via MediatR
3. Order persisted via EF Core
4. Event published to **Kafka** (`orders.created`)
5. NotificationService invoked via HTTP (with Polly retry)
6. Order status updated accordingly

### Order Retrieval (GET /orders/{id})

1. Check Redis cache
2. If cache miss → fetch from database
3. Cache response for **5 minutes**
4. Return order details

---

## 🚀 Getting Started

### Prerequisites

- .NET 8 SDK
- Docker Desktop
- Git

---

### ▶️ Run Locally with Docker

```bash
docker-compose up -d
```

Once running:

- Swagger UI:  
  `https://localhost:8080/swagger`

---

## ☁️ AWS Deployment (High‑Level)

```
Client
  |
Route 53
  |
Application Load Balancer
  |
ECS (Fargate)
  |
--------------------------------------------------
|            |                |                 |
ElastiCache  MSK (Kafka)   CloudWatch Logs   Secrets Manager
(Redis)
```

### AWS Services Used

- **ECS (Fargate)** – container orchestration
- **Amazon MSK** – managed Kafka
- **ElastiCache (Redis)** – caching
- **CloudWatch** – logging & metrics
- **SSM / Secrets Manager** – configuration & secrets

---
