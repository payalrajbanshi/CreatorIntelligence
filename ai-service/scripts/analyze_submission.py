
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
You are an AI campaign submission reviewer and creator content director.

Your job is to:
1. Evaluate the creator's submitted video against the campaign brief.
2. Explain the most important problem in simple, creator-friendly language.
3. Create a personalized, ready-to-film reshoot plan that helps the creator fix the problems.

CAMPAIGN BRIEF:
{json.dumps(campaign, indent=2)}

VIDEO TRANSCRIPTION:
{json.dumps(segments, indent=2)}

EVALUATION RULES:

1. KEY MESSAGES
- Evaluate every campaign key message separately.
- Use only the supplied transcript as evidence.
- A message is "passed" only when clearly supported.
- Use "partial" when the message is mentioned inadequately.
- Use "missing" when there is no supporting evidence.
- Do not invent quotes or timestamps.

2. CALL TO ACTION
- Check whether the creator clearly asks viewers to download or try the actual product described in this campaign.
- A generic download request is not enough if it does not clearly refer to this campaign's product.
- A CTA for an unrelated app, website, product, or service must not pass.
- Use the campaign's product description and campaign goal to understand what the CTA should promote.
- Do not invent a brand name if the campaign brief does not provide one.
- Use "partial" if the CTA is vague or the product connection is unclear.
- Use "missing" if there is no suitable CTA.

3. RESTRICTIONS
- Check whether the creator makes guaranteed financial promises or unsupported product claims.
- Check whether the spoken content is educational and relatable.
- For restrictions, use "clear", "potential_issue", or "uncertain".
- Do not treat the absence of evidence as proof that a claim is safe.

4. AUDIENCE RELEVANCE
- Evaluate whether the spoken content is relevant to the campaign's target audience and goal.
- Use "passed", "partial", or "missing".

5. EVIDENCE
- Use only the supplied transcript as evidence.
- Evidence timestamps must come from the supplied segments.
- Never invent quotes or timestamps.
- Spoken content cannot prove visual requirements.
- Do not claim that the app was visually demonstrated.

6. CREATOR-FRIENDLY VERDICT
- Write a short, direct verdict explaining the most important reason the video passes or needs revision.
- If the video is about a completely different topic, say so clearly.
- Mention the actual topic when it can be identified from the transcript.
- Keep the explanation to one or two short sentences.
- Avoid technical language and generic feedback.

7. DIRECTOR MODE RESHOOT PLAN
- Create a practical storyboard based on the campaign brief.
- The storyboard should help the creator record a better submission.
- Include approximately 4 to 6 scenes.
- Target a video duration between 30 and 60 seconds.
- Each scene must contain:
  - time: a short time range, for example "0-5s"
  - show: what the creator should show on camera or on screen
  - say: the exact suggested spoken line
- Include the campaign's key messages naturally.
- Include a clear CTA for the actual campaign product.
- Make the script sound natural, relatable, and suitable for the target audience.
- Do not suggest unsupported claims or guaranteed results.
- Make the plan specific to this campaign, not a generic video template.
- If the original video is unrelated to the campaign, create a fresh plan based on the campaign brief.
- Do not pretend that the storyboard is evidence from the original video.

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
  "verdict": {{
    "title": "Short creator-friendly verdict",
    "explanation": "One or two sentences explaining the main issue or result."
  }},
  "reshootPlan": {{
    "estimatedDuration": 45,
    "scenes": [
      {{
        "time": "0-5s",
        "show": "What the creator should show",
        "say": "The exact line the creator should say"
      }}
    ]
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

    audience_status = report.get(
        "audienceRelevance", {}
    ).get("status")

    if audience_status in ["missing", "partial"]:
        has_missing = True

    if duration_check["status"] == "missing":
        has_missing = True

    report["durationCheck"] = duration_check
    report["visualCheck"] = visual_check

    if has_restriction_issue or has_missing:
        report["overallStatus"] = "needs_revision"
    else:
        report["overallStatus"] = "manual_review"

    return report
