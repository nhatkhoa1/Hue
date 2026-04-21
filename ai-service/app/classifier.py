from __future__ import annotations

from dataclasses import dataclass
from typing import Dict
import os


@dataclass(frozen=True)
class ClassificationResult:
    category: str
    confidence: float


class HueResolveClassifier:
    def __init__(self) -> None:
        self.model_name = os.getenv("MODEL_NAME", "vinai/phobert-base")
        self.enable_transformer = os.getenv("ENABLE_TRANSFORMER", "false").lower() == "true"
        self._pipeline = None

        if self.enable_transformer:
            try:
                from transformers import pipeline

                self._pipeline = pipeline(
                    task="text-classification",
                    model=self.model_name,
                    tokenizer=self.model_name,
                    truncation=True,
                )
            except Exception:
                self._pipeline = None

    def classify(self, text: str) -> ClassificationResult:
        if self._pipeline:
            prediction = self._pipeline(text)[0]
            label = self._normalize_label(prediction["label"])
            confidence = float(prediction["score"])
            return ClassificationResult(category=label, confidence=confidence)

        return self._rule_based_classify(text)

    def _rule_based_classify(self, text: str) -> ClassificationResult:
        normalized = text.lower()
        scores: Dict[str, int] = {
            "GiaoThong": 0,
            "MoiTruong": 0,
            "HaTang": 0,
            "AnNinh": 0,
            "Khac": 0,
        }

        keywords = {
            "GiaoThong": ["đèn giao thông", "kẹt xe", "tai nạn", "đường", "vạch kẻ", "xe tải"],
            "MoiTruong": ["rác", "mùi hôi", "nước thải", "ô nhiễm", "cống", "ngập"],
            "HaTang": ["điện", "cột", "ổ gà", "vỉa hè", "nứt", "hư hỏng"],
            "AnNinh": ["đánh nhau", "trộm", "tụ tập", "an ninh", "phá hoại"],
        }

        for category, words in keywords.items():
            scores[category] = sum(1 for word in words if word in normalized)

        top_category = max(scores, key=scores.get)
        top_score = scores[top_category]
        if top_score == 0:
            return ClassificationResult(category="Khac", confidence=0.42)

        confidence = min(0.58 + (top_score * 0.11), 0.96)
        return ClassificationResult(category=top_category, confidence=confidence)

    @staticmethod
    def _normalize_label(label: str) -> str:
        mapping = {
            "LABEL_0": "GiaoThong",
            "LABEL_1": "MoiTruong",
            "LABEL_2": "HaTang",
            "LABEL_3": "AnNinh",
            "LABEL_4": "Khac",
        }
        return mapping.get(label, label)
