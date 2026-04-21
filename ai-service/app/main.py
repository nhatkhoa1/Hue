from fastapi import FastAPI
from pydantic import BaseModel, Field

from .classifier import HueResolveClassifier

app = FastAPI(title="Hue Resolve AI", version="0.1.0")
classifier = HueResolveClassifier()


class ClassificationRequest(BaseModel):
    description: str = Field(min_length=10, max_length=4000)


class ClassificationResponse(BaseModel):
    category: str
    confidence: float


@app.get("/health")
def health_check() -> dict[str, str]:
    return {"status": "ok"}


@app.post("/classify", response_model=ClassificationResponse)
def classify(payload: ClassificationRequest) -> ClassificationResponse:
    result = classifier.classify(payload.description)
    return ClassificationResponse(category=result.category, confidence=result.confidence)
