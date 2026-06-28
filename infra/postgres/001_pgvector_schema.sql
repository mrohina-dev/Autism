CREATE EXTENSION IF NOT EXISTS vector;

CREATE TABLE IF NOT EXISTS ai_documents (
    id UUID PRIMARY KEY,
    tenant_id UUID NOT NULL,
    title TEXT NOT NULL,
    source_uri TEXT NOT NULL,
    content_type TEXT NOT NULL,
    consent_scope TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS ai_document_chunks (
    id UUID PRIMARY KEY,
    document_id UUID NOT NULL REFERENCES ai_documents(id) ON DELETE CASCADE,
    tenant_id UUID NOT NULL,
    chunk_index INT NOT NULL,
    content TEXT NOT NULL,
    metadata JSONB NOT NULL DEFAULT '{}'::jsonb,
    embedding vector(1536) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_ai_documents_tenant ON ai_documents (tenant_id, created_at DESC);
CREATE INDEX IF NOT EXISTS ix_ai_chunks_tenant_document ON ai_document_chunks (tenant_id, document_id);
CREATE INDEX IF NOT EXISTS ix_ai_chunks_embedding_hnsw ON ai_document_chunks USING hnsw (embedding vector_cosine_ops);

CREATE TABLE IF NOT EXISTS ai_recommendation_memory (
    id UUID PRIMARY KEY,
    tenant_id UUID NOT NULL,
    patient_profile_id UUID NOT NULL,
    recommendation_type TEXT NOT NULL,
    recommendation JSONB NOT NULL,
    model_name TEXT NOT NULL,
    confidence NUMERIC(5, 4) NOT NULL,
    reviewed_by_user_id UUID NULL,
    reviewed_at TIMESTAMPTZ NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_ai_memory_patient ON ai_recommendation_memory
    (tenant_id, patient_profile_id, created_at DESC);

