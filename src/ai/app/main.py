from fastapi import FastAPI

from app.schemas import (
    AssessmentAnalysisRequest,
    AssessmentAnalysisResponse,
    ChatRequest,
    ChatResponse,
    RecommendationRequest,
    RecommendationResponse,
)

app = FastAPI(
    title="Autisem AI Service",
    version="0.1.0",
    description="Tenant-aware AI APIs for RAG, recommendations, and smart assessment.",
)


@app.get("/health")
def health() -> dict[str, str]:
    return {"status": "ok"}


@app.post("/v1/chat", response_model=ChatResponse)
async def chat(request: ChatRequest) -> ChatResponse:
    # Production flow: consent check -> retrieval -> grounded prompt -> model gateway -> safety filter.
    return ChatResponse(
        answer=(
            "این پاسخ نمونه است. در نسخه production پاسخ بر اساس منابع تاییدشده، "
            "زمینه tenant و سطح دسترسی کاربر تولید می‌شود."
        ),
        citations=[],
        safety_flags=["human_review_recommended"],
    )


@app.post("/v1/recommendations", response_model=RecommendationResponse)
async def recommendations(request: RecommendationRequest) -> RecommendationResponse:
    return RecommendationResponse(
        patient_id=request.patient_id,
        recommendations=[
            {
                "type": "home_exercise",
                "title": "تمرین روتین دیداری روزانه",
                "rationale": "برای افزایش پیش‌بینی‌پذیری و کاهش اضطراب انتقال بین فعالیت‌ها.",
                "confidence": 0.72,
            }
        ],
    )


@app.post("/v1/assessments/analyze", response_model=AssessmentAnalysisResponse)
async def analyze_assessment(request: AssessmentAnalysisRequest) -> AssessmentAnalysisResponse:
    risk_score = min(100, sum(answer.value for answer in request.answers) * 5)
    return AssessmentAnalysisResponse(
        assessment_id=request.assessment_id,
        risk_score=risk_score,
        summary="الگوی پاسخ‌ها نیازمند بررسی تخصصی درمانگر است.",
        suggested_next_steps=["بازبینی توسط متخصص", "ثبت مشاهده رفتاری طی دو هفته آینده"],
    )

