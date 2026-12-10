# Urbanify – Vehicle Rental System

## 📖 Overview

Urbanify is an innovative **nano vehicle rental solution**, allowing drivers to rent vehicles and pay according to usage time (minutes, hours, or days) with full flexibility.

The system is built with **.NET 11** and orchestrated with **.NET Aspire**, which manages all dependencies, configuration, and service discovery automatically.
This eliminates the need for manual environment variable configuration or external service setup.

---

## 🏗 Architecture

The architecture is documented using the **C4 Model**.

- **Context Diagram**: Shows how the Rental System interacts with its main actor (Driver).
- **Container Diagram**: Details the main containers of the system, including Rides.API, Vehicles.API, Redis (distributed lock), and their supporting libraries.
The project architecture is documented using the **C4 Model**, covering the **Context** and **Container** views.

## 📊 Architecture Diagrams

The project architecture is documented using the **C4 Model**, covering the **Context** and **Container** views.

### Context Diagram

![Context Diagram](docs/diagrams/images/urbanify-c4-context-en-us.jpg)

### Container Diagram

![Container Diagram](docs/diagrams/images/urbanify-c4-container-en-us.jpg)
---

## ⚙️ Technologies

- **.NET 11**
- **.NET Aspire** (distributed application model)
- **ASP.NET Core Web API**
- **SQL Server** (started and orchestrated automatically by Aspire)
- **Redis** (used for distributed locking)

---

## 📋 Prerequisites

- .NET 11 SDK (11.0.100 or later)
- Docker Desktop (or Podman), running
- Optionally, the Aspire CLI

---

## 🚀 Running the Project

From the root folder, run the Aspire AppHost:

```bash
dotnet run --project src/Platform/Rotamo.AppHost
```

It starts the local infrastructure, runs `Rotamo.Setup` once (databases, logins and migrations) and then the services:

| Service | Address |
|---|---|
| Fleet API (formerly Vehicles) | http://localhost:5102 |
| Rides API | http://localhost:5103 |

Each API has an `.http` file with example requests. The first run asks for a few secret parameters in the dashboard;
see [docs/runbook/local-dev.md](docs/runbook/local-dev.md).

---

## 📂 Project Structure

```
/src
  /Platform        # AppHost, ServiceDefaults and the one-shot Setup
  /BuildingBlocks  # shared technical libraries
  /Services/Fleet  # vehicles: Domain, Application, Infrastructure.Data, API and tests
  /Services/Rides  # rides: Domain, Application, Infrastructure.Data, API and tests
/infra             # Keycloak and OpenBao images
/docs              # runbook and C4 diagrams
```

---

## 📜 License

This project is licensed under the MIT License.
