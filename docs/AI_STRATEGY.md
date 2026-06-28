# AI Integration Strategy

## Model Gateway

The AI service should call models through a model gateway abstraction:

- OpenAI API
- Azure OpenAI
- Self-hosted models
- Future specialist speech/vision models

## RAG Flow

```mermaid
sequenceDiagram
  participant User
  participant API as Core API
  participant AI as AI Service
  participant VDB as pgvector
  participant LLM as Model Gateway

  User->>API: Ask clinical support question
  API->>AI: tenant, role, patient context, question
  AI->>VDB: tenant-aware semantic retrieval
  VDB-->>AI: top documents with citations
  AI->>LLM: grounded prompt
  LLM-->>AI: drafted answer
  AI-->>API: answer, citations, safety flags
  API-->>User: response
```

## AI Risk Controls

- The assistant provides educational guidance and workflow support, not autonomous diagnosis
- Therapist approval required for care plan changes
- Answers include citations when grounded in knowledge base material
- Sensitive patient context is minimized before model calls
- All model requests are logged with tenant, purpose, model, latency, token count, and safety flags

