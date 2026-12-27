
from pathlib import Path

from fastapi import FastAPI, HTTPException
from fastapi.responses import JSONResponse
import json

BASE_DIR = Path(__file__).resolve().parents[1]

RESULTS_DIR = BASE_DIR / "results"

app = FastAPI(
    title="Creator Intelligence AI Service",
    description="AI-powered creator analysis and campaign intelligence",
    version="1.0.0"
)


@app.get("/")
def home():
    return {
        "message": "Creator Intelligence AI Service is running",
        "status": "healthy"
    }


@app.get("/creator/profile")
def get_creator_profile():
    profile_path = RESULTS_DIR / "creator_profile.md"

    if not profile_path.exists():
        raise HTTPException(
            status_code=404,
            detail="Creator profile not found"
        )

    return {
        "profile": profile_path.read_text(encoding="utf-8")
    }


@app.get("/campaign/ideas")
def get_campaign_ideas():
    ideas_path = RESULTS_DIR / "campaign_ideas.md"

    if not ideas_path.exists():
        raise HTTPException(
            status_code=404,
            detail="Campaign ideas not found"
        )

    return {
        "ideas": ideas_path.read_text(encoding="utf-8")
    }


@app.get("/campaign/evidence")
def get_campaign_evidence():
    evidence_path = RESULTS_DIR / "evidence.json"

    if not evidence_path.exists():
        raise HTTPException(
            status_code=404,
            detail="Campaign evidence not found"
        )

    with open(evidence_path, "r", encoding="utf-8") as file:
        evidence = json.load(file)

    return evidence
