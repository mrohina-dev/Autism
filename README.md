# Autisem AI SaaS Platform

Autisem is an AI-ready, enterprise SaaS blueprint for autism care services across families, therapists, clinics, schools, and healthcare administrators.

This repository contains a production-oriented starter architecture:

- `docs/`: business, architecture, AI, data, UX, security, roadmap, and API design
- `src/backend/`: ASP.NET Core Clean Architecture skeleton with CQRS, domain events, and multi-tenant boundaries
- `src/ai/`: Python FastAPI AI service skeleton for RAG, recommendations, and assessments
- `src/web/`: Next.js + React + TypeScript + Tailwind UI starter
- `infra/`: SQL Server, PostgreSQL + pgvector, Docker Compose, Kubernetes, and CI/CD examples

## Target Architecture

```mermaid
flowchart LR
  Users["Parents, Therapists, Clinics, Schools"] --> Web["Next.js Web App"]
  Users --> Mobile["Mobile App"]
  Web --> Gateway["API Gateway / BFF"]
  Mobile --> Gateway
  Gateway --> Core["ASP.NET Core Core API"]
  Gateway --> Telehealth["Telehealth Service"]
  Gateway --> Community["Community Service"]
  Core --> Sql["SQL Server"]
  Core --> Redis["Redis"]
  Core --> Bus["RabbitMQ Event Bus"]
  Bus --> AI["FastAPI AI Services"]
  AI --> PgVector["PostgreSQL + pgvector"]
  AI --> Search["Elasticsearch"]
  AI --> LLM["OpenAI / Model Gateway"]
  Core --> Blob["Secure Object Storage"]
  Core --> Observability["OpenTelemetry, Logs, Metrics"]
```

## Local Development

```bash
docker compose -f infra/docker/docker-compose.yml up --build
```

The scaffolds are intentionally compact so the platform can evolve into separate deployable services without starting as a fragile distributed system.

