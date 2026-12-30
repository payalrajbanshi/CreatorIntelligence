
from pathlib import Path
import json
import shutil
import uuid

from fastapi import FastAPI, HTTPException, UploadFile, File

from scripts.transcribe import transcribe_video
from scripts.analyze_submission import analyze_submission

BASE_DIR = Path(__file__).resolve().parents[1]
RESULTS_DIR = BASE_DIR / "results"
TRANSCRIPTS_DIR = BASE_DIR / "transcripts"
SUBMISSIONS_DIR = BASE_DIR / "uploads" / "submissions"

SUBMISSIONS_DIR.mkdir(parents=True, exist_ok=True)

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
        raise HTTPException(status_code=404, detail="Creator profile not found")

    return {"profile": profile_path.read_text(encoding="utf-8")}


@app.get("/campaign/ideas")
def get_campaign_ideas():
    ideas_path = RESULTS_DIR / "campaign_ideas.md"

    if not ideas_path.exists():
        raise HTTPException(status_code=404, detail="Campaign ideas not found")

    return {"ideas": ideas_path.read_text(encoding="utf-8")}


@app.get("/campaign/evidence")
def get_campaign_evidence():
    evidence_path = RESULTS_DIR / "evidence.json"

    if not evidence_path.exists():
        raise HTTPException(status_code=404, detail="Campaign evidence not found")

    with evidence_path.open("r", encoding="utf-8") as file:
        return json.load(file)


@app.post("/submission/transcribe")
def transcribe_submission(file: UploadFile = File(...)):
    if not file.filename:
        raise HTTPException(status_code=400, detail="No filename provided")

    if Path(file.filename).suffix.lower() != ".mp4":
        raise HTTPException(
            status_code=400,
            detail="Only MP4 video files are supported."
        )

    submission_id = str(uuid.uuid4())
    video_path = SUBMISSIONS_DIR / f"{submission_id}.mp4"

    try:
        with video_path.open("wb") as destination:
            shutil.copyfileobj(file.file, destination)

        if video_path.stat().st_size > 100 * 1024 * 1024:
            video_path.unlink(missing_ok=True)
            raise HTTPException(
                status_code=413,
                detail="Video must be smaller than 100 MB."
            )

        transcript = transcribe_video(str(video_path))

        return {
            "submissionId": submission_id,
            "originalFilename": file.filename,
            "videoFile": video_path.name,
            "transcription": transcript,
            "message": "Video transcribed successfully. Ready for compliance analysis."
        }

    except HTTPException:
        raise

    except Exception as error:
        video_path.unlink(missing_ok=True)
        raise HTTPException(
            status_code=500,
            detail=f"Video transcription failed: {str(error)}"
        ) from error

    finally:
        file.file.close()


@app.post("/submission/analyze/{submission_id}")
def analyze_saved_submission(submission_id: str):
    transcript_path = TRANSCRIPTS_DIR / f"{submission_id}.json"

    if not transcript_path.exists():
        raise HTTPException(
            status_code=404,
            detail="Transcript not found. Transcribe the video first."
        )

    campaign_path = BASE_DIR / "campaigns" / "student_budgeting_app.json"

    try:
        with transcript_path.open("r", encoding="utf-8") as file:
            transcript = json.load(file)

        with campaign_path.open("r", encoding="utf-8") as file:
            campaign = json.load(file)

        report = analyze_submission(transcript, campaign)

        return {
            "submissionId": submission_id,
            "complianceReport": report
        }

    except Exception as error:
        raise HTTPException(
            status_code=500,
            detail=f"Submission analysis failed: {str(error)}"
        ) from error
