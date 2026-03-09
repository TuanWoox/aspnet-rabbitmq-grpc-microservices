# ASP.NET Core Microservices Architecture

A production-ready microservices implementation built with ASP.NET Core 9.0, demonstrating modern cloud-native patterns including synchronous (HTTP/gRPC) and asynchronous (RabbitMQ) communication, containerization with Docker, and orchestration with Kubernetes.

## 🏗️ Architecture Overview

This project demonstrates a microservices architecture with two independent services:

```
┌─────────────────────────────────────────────────────────────────┐
│                         Kubernetes Cluster                       │
│                                                                   │
│  ┌──────────────────┐         ┌──────────────────┐              │
│  │ PlatformService  │◄───────►│ CommandsService  │              │
│  │    (MySQL)       │         │   (In-Memory)    │              │
│  └────────┬─────────┘         └─────────┬────────┘              │
│           │                              │                       │
│           │     ┌──────────────┐         │                       │
│           └────►│  RabbitMQ    │─────────┘                       │
│                 │ Message Bus  │                                 │
│                 └──────────────┘                                 │
│                                                                   │
│                 ┌──────────────┐                                 │
│                 │    Ingress   │                                 │
│                 │ (NGINX)      │                                 │
│                 └──────────────┘                                 │
└─────────────────────────────────────────────────────────────────┘
```

## 🚀 Services

### PlatformService
Manages platforms (e.g., .NET, Docker, Kubernetes) and acts as the data publisher.

**Features:**
- RESTful API for platform CRUD operations
- MySQL database persistence
- Publishes platform events via RabbitMQ
- HTTP synchronous communication to CommandsService
- gRPC server for platform data retrieval
- Entity Framework Core with migrations

**Endpoints:**
- `GET /api/platforms` - Get all platforms
- `GET /api/platforms/{id}` - Get platform by ID
- `POST /api/platforms` - Create new platform

### CommandsService
Manages commands associated with platforms (e.g., CLI commands for each platform).

**Features:**
- RESTful API for command CRUD operations
- In-memory database
- Subscribes to platform events from RabbitMQ
- gRPC client to fetch platform data on startup
- Maintains local platform cache

**Endpoints:**
- `GET /api/c/platforms` - Get all platforms (local cache)
- `GET /api/c/platforms/{platformId}/commands` - Get commands for platform
- `GET /api/c/platforms/{platformId}/commands/{commandId}` - Get specific command
- `POST /api/c/platforms/{platformId}/commands` - Create command for platform

## 🔄 Communication Patterns

### 1. **Synchronous HTTP**
PlatformService → CommandsService (on platform creation)
- Direct HTTP POST to notify CommandsService of new platforms
- Fallback mechanism if async messaging fails

### 2. **Asynchronous Messaging (RabbitMQ)**
PlatformService → RabbitMQ → CommandsService
- Event-driven architecture for platform events
- Decoupled communication
- Message persistence and reliability

### 3. **gRPC**
CommandsService → PlatformService
- High-performance binary protocol
- Used on CommandsService startup to fetch all platforms
- Efficient for internal service-to-service communication

## 🛠️ Technologies

### Backend
- **ASP.NET Core 9.0** - Web API framework
- **Entity Framework Core 9.0** - ORM
- **AutoMapper 8.1.1** - Object-to-object mapping
- **Scalar.AspNetCore** - API documentation (OpenAPI/Swagger)

### Databases
- **MySQL** (PlatformService) - Pomelo.EntityFrameworkCore.MySql 9.0.0
- **In-Memory Database** (CommandsService) - Microsoft.EntityFrameworkCore.InMemory 9.0.0

### Communication
- **RabbitMQ 7.2.1** - Message broker for async communication
- **gRPC** - Google.Protobuf 3.34.0, Grpc.AspNetCore 2.76.0

### Infrastructure
- **Docker** - Containerization
- **Kubernetes** - Container orchestration
- **NGINX Ingress Controller** - API Gateway/Reverse Proxy

## 📋 Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Kubernetes](https://kubernetes.io/) (Docker Desktop includes Kubernetes)
- [kubectl](https://kubernetes.io/docs/tasks/tools/) - Kubernetes CLI

## 🚦 Getting Started

### Local Development (Without Kubernetes)

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd MicroService
   ```

2. **Start PlatformService**
   ```bash
   cd PlatformService
   dotnet restore
   dotnet run
   ```
   Platform Service will run on `http://localhost:5000`

3. **Start CommandsService** (in a new terminal)
   ```bash
   cd CommandsService
   dotnet restore
   dotnet run
   ```
   Commands Service will run on `http://localhost:5001`

### Kubernetes Deployment

1. **Add host entry** (for Ingress)
   
   Windows: Edit `C:\Windows\System32\drivers\etc\hosts`
   ```
   127.0.0.1 tuanvuk8s.com
   ```

2. **Install NGINX Ingress Controller**
   ```bash
   kubectl apply -f https://raw.githubusercontent.com/kubernetes/ingress-nginx/controller-v1.8.1/deploy/static/provider/cloud/deploy.yaml
   ```

3. **Deploy services and infrastructure**
   ```bash
   cd K8S
   kubectl apply -f local-pvc.yaml
   kubectl apply -f mysql-plat-depl.yaml
   kubectl apply -f rabbitmq-depl.yaml
   kubectl apply -f platforms-depl.yaml
   kubectl apply -f platforms-np-srv.yaml
   kubectl apply -f commands-depl.yaml
   kubectl apply -f ingress-src.yaml
   ```

4. **Verify deployments**
   ```bash
   kubectl get deployments
   kubectl get services
   kubectl get pods
   ```

5. **Access the services**
   - PlatformService: `http://tuanvuk8s.com/api/platforms`
   - CommandsService: `http://tuanvuk8s.com/api/c/platforms`

## 📡 API Testing

### PlatformService Examples

**Get all platforms:**
```bash
GET http://tuanvuk8s.com/api/platforms
```

**Create a platform:**
```bash
POST http://tuanvuk8s.com/api/platforms
Content-Type: application/json

{
  "name": ".NET",
  "publisher": "Microsoft",
  "cost": "Free"
}
```

### CommandsService Examples

**Get all platforms (from local cache):**
```bash
GET http://tuanvuk8s.com/api/c/platforms
```

**Create a command:**
```bash
POST http://tuanvuk8s.com/api/c/platforms/1/commands
Content-Type: application/json

{
  "howTo": "Build a .NET project",
  "commandLine": "dotnet build"
}
```

**Get commands for a platform:**
```bash
GET http://tuanvuk8s.com/api/c/platforms/1/commands
```

## 📁 Project Structure

```
MicroService/
├── PlatformService/              # Platform microservice
│   ├── Controllers/              # API endpoints
│   ├── Data/                     # EF Core DbContext, repositories
│   ├── Dtos/                     # Data transfer objects
│   ├── Models/                   # Domain models
│   ├── Profiles/                 # AutoMapper profiles
│   ├── AsyncDataServices/        # RabbitMQ message publisher
│   ├── SyncDataServices/         # HTTP and gRPC clients
│   ├── Protos/                   # gRPC protocol definitions
│   ├── Migrations/               # EF Core migrations
│   └── Dockerfile                # Container definition
│
├── CommandsService/              # Commands microservice
│   ├── Controllers/              # API endpoints
│   ├── Data/                     # EF Core DbContext, repositories
│   ├── Dtos/                     # Data transfer objects
│   ├── Models/                   # Domain models
│   ├── Profiles/                 # AutoMapper profiles
│   ├── AsyncDataServices/        # RabbitMQ message subscriber
│   ├── SynDataServices/          # gRPC client
│   ├── EventProcessing/          # Event handlers
│   ├── Protos/                   # gRPC protocol definitions
│   └── Dockerfile                # Container definition
│
└── K8S/                          # Kubernetes manifests
    ├── platforms-depl.yaml       # PlatformService deployment
    ├── commands-depl.yaml        # CommandsService deployment
    ├── mysql-plat-depl.yaml      # MySQL deployment
    ├── rabbitmq-depl.yaml        # RabbitMQ deployment
    ├── platforms-np-srv.yaml     # NodePort service
    ├── ingress-src.yaml          # Ingress configuration
    └── local-pvc.yaml            # Persistent volume claim
```

## 🔑 Key Concepts Demonstrated

- **Microservices Architecture** - Independent, loosely coupled services
- **API Gateway Pattern** - NGINX Ingress as single entry point
- **Database per Service** - Each service owns its data
- **Event-Driven Architecture** - Asynchronous communication via message bus
- **Synchronous Messaging** - REST API and gRPC for direct communication
- **Service Discovery** - Kubernetes DNS-based service discovery
- **Containerization** - Docker for consistent environments
- **Orchestration** - Kubernetes for deployment and scaling
- **Repository Pattern** - Data access abstraction
- **DTO Pattern** - API request/response separation from domain models

## 🧪 Development Tools

Both services include `.http` files for testing endpoints:
- `PlatformService/PlatformService.http`
- `CommandsService/CommandsService.http`

Use with REST Client extension in VS Code or similar tools.

## 📊 Monitoring

View logs of running services:
```bash
# Platform Service logs
kubectl logs -l app=platformservice

# Commands Service logs
kubectl logs -l app=commandsservice

# RabbitMQ logs
kubectl logs -l app=rabbitmq
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is for educational purposes.

## 👤 Author

Built with ❤️ as a demonstration of modern microservices architecture patterns.

---

**Happy Coding!** 🚀
