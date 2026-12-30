
import json
import os
from pathlib import Path

from dotenv import load_dotenv
from google import genai

BASE_DIR = Path(__file__).resolve().parents[1]

load_dotenv(BASE_DIR / ".env")

client = genai.Client(
    api_key=os.getenv("GEMINI_API_KEY")
)

MODEL = "gemini-3.8-flash"


def load_json(path):
    with open(path, "r", encoding="utf-8") as file:
        return json.load(file)


def generate_ideas():

    creator_profile_path = BASE_DIR / "results" / "creator_profile.md"

    campaign_path = (
        BASE_DIR / "campaigns" / "student_budgeting_app.json"
    )

    creator_profile = creator_profile_path.read_text(
        encoding="utf-8"
    )

    campaign = load_json(campaign_path)

    prompt = f"""
You are an AI Creator Intelligence system.

Your task is to generate personalized campaign video concepts.

CAMPAIGN BRIEF:
{json.dumps(campaign, indent=2)}

CREATOR PROFILE:
{creator_profile}

Generate exactly THREE distinct video concepts.

For each concept include:

1. Concept title.
2. Main creative idea.
3. Opening hook (first 3 seconds).
4. Video structure with timestamps.
5. Key talking points.
6. How the creator should demonstrate the product.
7. Call to action.
8. Why this concept matches the creator's established style.
9. Historical evidence from the creator's previous videos.

IMPORTANT:
- Personalize ideas using the creator's actual content patterns.
- Use exact historical video filenames and timestamps.
- Never invent historical evidence.
- Do not assume product capabilities that are not explicitly
  mentioned in the campaign brief.
- Do not invent app screens, buttons, dashboards, automation,
  integrations, or workflows.
- If a product demonstration requires an unconfirmed feature,
  label it as "Feature requiring verification".
- Separate confirmed campaign facts from creative suggestions.
- Do not promise financial results.
- Do not copy previous videos word for word.

For each concept, include:
1. Creator-style evidence.
2. Confirmed product capabilities used.
3. Suggested product demonstration.
4. Any unverified product assumptions.

Return the result in clear Markdown.
"""

    print("Generating personalized campaign concepts...")

    response = client.models.generate_content(
        model=MODEL,
        contents=prompt
    )

    if not response.text:
        raise RuntimeError("Gemini returned an empty response.")

    output_dir = BASE_DIR / "results"
    output_dir.mkdir(exist_ok=True)

    output_path = output_dir / "campaign_ideas.md"

    output_path.write_text(
        response.text,
        encoding="utf-8"
    )

    print("\nThree campaign concepts generated!")
    print(f"Saved to: {output_path}")


if __name__ == "__main__":
    generate_ideas()
