# Autisem Enterprise Architecture

## 1. Business Analysis

Autisem serves six primary segments:

| Segment | Core Needs | Platform Capabilities |
| --- | --- | --- |
| Parents and caregivers | Guidance, exercises, appointments, progress visibility | AI assistant, home programs, telehealth, progress dashboards |
| Autistic children, teens, and adults | Predictable, accessible, low-stress digital experience | Autism-friendly UI, personalized plans, sensory-aware settings |
| Therapists | Caseload management, assessment, care plans, clinical documentation | Therapist cockpit, session notes, prescriptions, AI copilot |
| Clinics and centers | Multi-provider operations, scheduling, billing, reporting | Multi-tenant admin, RBAC, payments, BI |
| Schools and educators | Collaboration and intervention tracking | Care team access, goals, reports, exercises |
| System administrators | Governance, compliance, uptime, security | Audit trails, tenant policy, monitoring, feature flags |

## 2. SaaS Tenancy Model

Autisem uses a shared application with tenant-scoped data. The default data isolation model is shared database with `TenantId` filters for MVP and early scale. Enterprise tenants can later move to isolated SQL databases through the same repository abstractions.

Tenant types:

- Individual family tenant
- Clinic tenant
- School tenant
- Enterprise healthcare network tenant

Tenant guarantees:

- Every transactional aggregate includes `TenantId`
- Authorization policies combine role, tenant, and care-team relationship
- Audit logs include tenant, actor, patient subject, action, IP/device, and correlation ID
- Background jobs and AI pipelines propagate tenant context

## 3. Software Architecture

The backend follows Clean Architecture:

```mermaid
flowchart TB
  Api["Autisem.Api\nControllers, Auth, OpenAPI"]
  App["Autisem.Application\nCQRS, DTOs, Validation, Use Cases"]
  Domain["Autisem.Domain\nAggregates, Value Objects, Domain Events"]
  Infra["Autisem.Infrastructure\nEF Core, Repositories, Event Bus, Files, Integrations"]

  Api --> App
  App --> Domain
  Infra --> App
  Infra --> Domain
  Api --> Infra
```

Core patterns:

- DDD aggregates for patient profile, assessment, care plan, appointment, therapy session, course, product order
- CQRS via MediatR
- Repository and Unit of Work over EF Core
- Domain events for clinical and operational workflows
- Integration events over RabbitMQ
- API versioning and OpenAPI-first contracts
- gRPC-ready internal service contracts for AI, telehealth, and analytics

## 4. Microservices Boundary Design

Start as a modular monolith for core clinical operations, with explicit module boundaries. Extract services when scaling or team ownership justifies it.

| Service | Responsibility | Primary Store |
| --- | --- | --- |
| Identity & Tenancy | Auth, RBAC, tenant policy, invitations | SQL Server |
| Clinical Core | profiles, assessments, care plans, sessions | SQL Server |
| Scheduling | appointments, availability, reminders | SQL Server + Redis |
| Billing | invoices, payments, subscriptions | SQL Server |
| LMS | courses, exercises, certificates | SQL Server + Blob |
| Community | posts, Q&A, moderation | SQL Server + Elasticsearch |
| AI Platform | embeddings, RAG, recommendations, model orchestration | PostgreSQL + pgvector |
| Analytics | events, KPIs, reporting, prediction features | Elasticsearch + warehouse |
| Telehealth | sessions, video rooms, chat, recordings metadata | SQL Server + Object Storage |

## 5. Event-driven Architecture

```mermaid
flowchart LR
  Core["Clinical Core"] -->|AssessmentCompleted| Bus["RabbitMQ"]
  Scheduling["Scheduling"] -->|AppointmentBooked| Bus
  LMS["LMS"] -->|ExerciseCompleted| Bus
  Bus --> AI["AI Feature Builder"]
  Bus --> Analytics["Analytics Projector"]
  Bus --> Notifications["Notification Worker"]
  AI -->|RecommendationGenerated| Bus
  Bus --> Core
```

Key events:

- `PatientProfileCreated`
- `AssessmentCompleted`
- `BehaviorObservationRecorded`
- `TherapySessionCompleted`
- `CarePlanUpdated`
- `ExerciseAssigned`
- `ExerciseCompleted`
- `AppointmentBooked`
- `PaymentSucceeded`
- `AiRecommendationGenerated`

## 6. AI Architecture

```mermaid
flowchart TB
  Inputs["Assessments, notes, behavior logs, speech files, LMS activity"] --> Ingestion["AI Ingestion Pipeline"]
  Ingestion --> Pii["PII Redaction and Consent Check"]
  Pii --> Embed["Embedding Worker"]
  Embed --> Vectors["PostgreSQL + pgvector"]
  Pii --> Features["Feature Store Tables"]
  Vectors --> RAG["RAG Orchestrator"]
  Knowledge["Clinical Knowledge Base"] --> RAG
  RAG --> Assistant["Parent Assistant / Therapist Copilot"]
  Features --> Reco["Recommendation Engine"]
  Features --> Predict["Predictive Analytics"]
  Reco --> Plans["Personalized Therapy Plans"]
```

AI components:

- Embedding pipeline for clinical notes, educational content, anonymized observations, and knowledge base documents
- RAG with tenant-aware retrieval and source citation
- Recommendation engine for exercises, content, and care plan adjustments
- Smart assessment scoring and risk detection
- NLP for session note summarization, goal extraction, and sentiment signals
- Speech pipeline for future prosody, pronunciation, and communication markers
- Behavioral pattern recognition from structured observations and time-series features

AI safety rules:

- Human-in-the-loop for clinical recommendations
- No autonomous diagnosis
- Source-grounded responses for clinical guidance
- Model output auditability
- Consent-aware data processing
- Prompt and retrieval isolation by tenant

## 7. Data Architecture

SQL Server is the source of truth for transactional clinical and SaaS data. PostgreSQL + pgvector stores AI retrieval and memory. Redis handles caching, rate limiting, sessions, and real-time presence. Elasticsearch powers search, analytics, and reporting projections.

### ERD

```mermaid
erDiagram
  Tenant ||--o{ User : owns
  Tenant ||--o{ PatientProfile : owns
  User ||--o{ UserRole : has
  Role ||--o{ UserRole : assigned
  PatientProfile ||--o{ Assessment : has
  PatientProfile ||--o{ BehaviorObservation : has
  PatientProfile ||--o{ CarePlan : has
  CarePlan ||--o{ TherapyGoal : contains
  CarePlan ||--o{ ExercisePrescription : assigns
  PatientProfile ||--o{ TherapySession : attends
  User ||--o{ TherapySession : therapist
  PatientProfile ||--o{ Appointment : books
  Course ||--o{ Lesson : contains
  Course ||--o{ Enrollment : has
  PatientProfile ||--o{ Enrollment : enrolls
  Product ||--o{ OrderItem : purchased
  Order ||--o{ OrderItem : includes
  PatientProfile ||--o{ AiRecommendation : receives
  PatientProfile ||--o{ AuditLog : subject
```

## 8. Security Architecture

Controls:

- JWT access token with refresh token rotation
- OAuth2/OIDC providers for enterprise SSO
- RBAC plus relationship-based authorization
- Tenant isolation middleware and EF Core query filters
- Rate limiting by tenant, user, IP, and endpoint class
- Encryption at rest for databases and object storage
- TLS everywhere
- Field-level encryption for sensitive notes where required
- Secure file storage with malware scanning, signed URLs, and retention policy
- OWASP ASVS-aligned controls
- HIPAA-like safeguards: minimum necessary access, auditability, breach detection, retention controls, BAA-ready infrastructure posture

## 9. UI/UX Principles

Autism-friendly design rules:

- Calm color palette with low visual noise
- Predictable layout and navigation
- Avoid flashing, sudden motion, and sensory overload
- User-controlled density, contrast, and motion preferences
- Plain language for families
- Professional clinical terminology for therapists where appropriate
- WCAG 2.2 AA target
- Keyboard navigation and screen-reader semantic structure

Core product surfaces:

- Family home dashboard
- Therapist cockpit
- Clinic operations dashboard
- Patient timeline and progress view
- Smart assessment flow
- AI assistant
- LMS and exercise player
- Telehealth room
- Analytics and BI workbench

## 10. Mobile Design

Mobile app focus:

- Appointment reminders
- Home exercises
- Parent AI assistant
- Daily behavior observations
- Progress snapshots
- Secure messaging and telehealth

Offline-ready candidates:

- Exercise instructions
- Behavior logs
- Assessment drafts
- Uploaded media queue

## 11. MVP Plan

MVP scope:

1. Multi-tenant identity and RBAC
2. Patient profiles and autism care record
3. Assessment forms and scoring
4. Appointment scheduling
5. Therapist session reports and care plan
6. Parent dashboard
7. Basic LMS exercises
8. AI assistant with RAG over curated knowledge base
9. Audit logging and secure file upload
10. Dockerized local development

Out of MVP:

- Full video infrastructure
- Advanced speech analytics
- Insurance integrations
- Marketplace fulfillment automation
- Enterprise data warehouse

## 12. Roadmap

| Phase | Timeline | Outcomes |
| --- | --- | --- |
| Foundation | 0-3 months | Core SaaS, auth, patient record, assessments, scheduling |
| Clinical MVP | 3-6 months | Therapist cockpit, care plans, LMS, secure files |
| AI MVP | 6-9 months | RAG assistant, semantic search, recommendations v1 |
| Telehealth & BI | 9-12 months | Video sessions, dashboards, advanced reporting |
| Enterprise Scale | 12-18 months | service extraction, SSO, data warehouse, predictive models |

## 13. Enterprise Scaling Strategy

- Keep clinical core as modular monolith until module ownership or throughput requires extraction
- Use outbox pattern before relying on distributed transactions
- Partition high-volume behavior observations by tenant and date
- Move analytics to projections and warehouse-style stores
- Add read replicas for reporting workloads
- Use Kubernetes HPA and separate AI worker pools
- Model gateway abstracts OpenAI, Azure OpenAI, and self-hosted models
- Feature flags for AI rollout and tenant-specific compliance

