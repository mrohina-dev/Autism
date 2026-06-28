from pydantic import BaseModel, Field


class ChatRequest(BaseModel):
    tenant_id: str
    user_id: str
    role: str
    patient_id: str | None = None
    message: str = Field(min_length=1, max_length=4000)


class Citation(BaseModel):
    title: str
    source_uri: str
    chunk_id: str


class ChatResponse(BaseModel):
    answer: str
    citations: list[Citation]
    safety_flags: list[str] = Field(default_factory=list)


class RecommendationRequest(BaseModel):
    tenant_id: str
    patient_id: str
    context: dict[str, str | int | float | bool] = Field(default_factory=dict)


class RecommendationResponse(BaseModel):
    patient_id: str
    recommendations: list[dict[str, str | float]]


class AssessmentAnswer(BaseModel):
    question_id: str
    value: int = Field(ge=0, le=5)


class AssessmentAnalysisRequest(BaseModel):
    tenant_id: str
    patient_id: str
    assessment_id: str
    answers: list[AssessmentAnswer]


class AssessmentAnalysisResponse(BaseModel):
    assessment_id: str
    risk_score: int = Field(ge=0, le=100)
    summary: str
    suggested_next_steps: list[str]
