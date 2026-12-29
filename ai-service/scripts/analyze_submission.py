
import json
import os
import time

from pathlib import Path

from dotenv import load_dotenv
from google import genai
from google.genai import types


BASE_DIR = Path(__file__).resolve().parents[1]

load_dotenv(BASE_DIR / ".env")

client = genai.Client(
    api_key=os.getenv("GEMINI_API_KEY")
)

MODEL = "gemini-3.5-flash-lite"


def analyze_submission(transcription: dict, campaign: dict) -> dict:

    segments = transcription.get("segments", [])

    prompt = f"""
You are an AI campaign submission reviewer.

Evaluate the creator's submitted video against the campaign brief.

CAMPAIGN BRIEF:
{json.dumps(campaign, indent=2)}

VIDEO TRANSCRIPTION:
{json.dumps(segments, indent=2)}

Evaluate these areas:

1. Each campaign key message.
2. Whether a clear download/try-app call to action exists.
3. Whether the spoken content is educational and relatable.
4. Whether the creator makes guaranteed financial promises
   or unsupported product claims.
5. Whether the content appears relevant to the target audience.

Rules:
- Use only the supplied transcript as evidence.
- Do not invent quotes or timestamps.
- Evidence timestamps must come from the supplied segments.
- A message is "passed" only when clearly supported.
- Use "partial" when the message is mentioned inadequately.
- Use "missing" when there is no supporting evidence.
- For restrictions, use "clear", "potential_issue", or "uncertain".
- Do not claim that the app was visually demonstrated.
- Spoken content cannot prove visual requirements.
- Provide practical, specific feedback for the creator.

Return ONLY valid JSON in this exact structure:

{{
  "keyMessageChecks": [
    {{
      "requirement": "Campaign key message",
      "status": "passed | partial | missing",
      "explanation": "Reason",
      "evidence": [
        {{
          "start": 0.0,
          "end": 3.0,
          "quote": "Exact transcript text"
        }}
      ],
      "feedback": "Suggested improvement"
    }}
  ],
  "callToAction": {{
    "status": "passed | partial | missing",
    "explanation": "Reason",
    "evidence": [],
    "feedback": "Suggested improvement"
  }},
  "restrictionChecks": [
    {{
      "restriction": "Campaign restriction",
      "status": "clear | potential_issue | uncertain",
      "explanation": "Reason",
      "evidence": []
    }}
  ],
  "audienceRelevance": {{
    "status": "passed | partial | missing",
    "explanation": "Reason"
  }},
  "overallFeedback": [
    "Specific actionable suggestion"
  ]
}}
"""

    response = None

    # Call Gemini with retry handling
    for attempt in range(3):

        try:
            response = client.models.generate_content(
                model=MODEL,
                contents=prompt,
                config=types.GenerateContentConfig(
                    response_mime_type="application/json"
                )
            )

            break

        except Exception as error:

            error_message = str(error)

            if "503" not in error_message and "UNAVAILABLE" not in error_message:
                raise

            if attempt == 2:
                raise RuntimeError(
                    "Gemini is temporarily unavailable. Please try again later."
                ) from error

            time.sleep(2 ** (attempt + 1))

    # Validate Gemini response
    if not response or not response.text:
        raise RuntimeError("Gemini returned an empty compliance report.")

    try:
        report = json.loads(response.text)

    except json.JSONDecodeError as error:
        raise RuntimeError(
            "Gemini returned invalid JSON."
        ) from error

    # Check video duration
    duration = float(transcription.get("duration", 0))

    duration_check = {
        "requirement": "Video duration between 30 and 60 seconds",
        "status": "passed" if 30 <= duration <= 60 else "missing",
        "actualDuration": round(duration, 2),
        "explanation": (
            f"Video duration is {duration:.2f} seconds."
        )
    }

    # Visual requirements need human review
    visual_check = {
        "requirement": "Clear demonstration of the app",
        "status": "manual_review",
        "explanation": (
            "Transcript analysis cannot verify visual app demonstrations. "
            "A reviewer must inspect the video."
        )
    }

    # Calculate overall submission status
    all_checks = (
        report.get("keyMessageChecks", [])
        + [report.get("callToAction", {})]
    )

    has_missing = any(
        check.get("status") in ["missing", "partial"]
        for check in all_checks
    )

    has_restriction_issue = any(
        check.get("status") in ["potential_issue", "uncertain"]
        for check in report.get("restrictionChecks", [])
    )

    if duration_check["status"] == "missing":
        has_missing = True

    report["durationCheck"] = duration_check
    report["visualCheck"] = visual_check

    if has_restriction_issue or has_missing:
        report["overallStatus"] = "needs_revision"
    else:
        report["overallStatus"] = "manual_review"

    return report
