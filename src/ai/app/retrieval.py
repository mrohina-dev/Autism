from dataclasses import dataclass


@dataclass(frozen=True)
class RetrievedChunk:
    chunk_id: str
    title: str
    source_uri: str
    content: str
    similarity: float


class TenantAwareRetriever:
    def __init__(self, connection_string: str) -> None:
        self.connection_string = connection_string

    async def search(self, tenant_id: str, query: str, limit: int = 8) -> list[RetrievedChunk]:
        # Replace with pgvector query:
        # SELECT ... WHERE tenant_id = $1 ORDER BY embedding <=> $2 LIMIT $3
        _ = (tenant_id, query, limit)
        return []

