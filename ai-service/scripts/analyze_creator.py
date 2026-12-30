
import json
import os
from pathlib import Path

from dotenv import load_dotenv
from google import genai

BASE_DIR = Path(__file__).resolve().parents[1]
TRANSCRIPTS_DIR = BASE_DIR / "transcripts"
OUTPUT_DIR = BASE_DIR / "results"

load_dotenv(BASE_DIR / ".env")

api_key = os.getenv("GEMINI_API_KEY")

if not api_key:
    raise ValueError("GEMINI_API_KEY is missing. Check your .env file.")

client = genai.Client(api_key=api_key)

MODEL = "gemini-3.8-flash"


def load_transcripts():
    all_videos = []

    for file_path in sorted(TRANSCRIPTS_DIR.glob("*.json")):
        data = json.loads(file_path.read_text(encoding="utf-8"))

        segments = []

        for segment in data.get("segments", []):
            segments.append(
                f"[{segment['start']}s - {segment['end']}s] "
                f"{segment['text']}"
            )

        all_videos.append(
            f"VIDEO: {file_path.stem}\n" + "\n".join(segments)
        )

    if not all_videos:
        raise ValueError("No transcript JSON files found.")

    return "\n\n".join(all_videos)


def analyze_creator():
    transcripts = load_transcripts()

    prompt = f"""
You are an expert creator-content analyst.

Analyze the following videos from ONE creator.

Build a structured creator profile containing:

1. Main content topics and niches.
2. Communication style and tone.
3. Common video formats and structures.
4. Hook styles used at the beginning of videos.
5. Audience type, if there is enough evidence.
6. Demonstrated strengths based on the transcripts.
7. Specific useful content patterns.
8. Timestamped evidence for every important observation.

IMPORTANT RULES:
- Use evidence from the transcripts.
- Include video filename and timestamps.
- Do not invent visual details.
- Do not assume audience demographics without evidence.
- Distinguish repeated patterns from observations in only one video.
- Mention that this profile is based on a small sample.

TRANSCRIPTS:

{transcripts}
"""

    print("Analyzing creator videos with Gemini...")

    response = client.models.generate_content(
        model=MODEL,
        contents=prompt
    )

    if not response.text:
        raise RuntimeError("Gemini returned an empty response.")

    OUTPUT_DIR.mkdir(exist_ok=True)

    output_path = OUTPUT_DIR / "creator_profile.md"
    output_path.write_text(response.text, encoding="utf-8")

    print("\nCreator analysis completed!")
    print(f"Profile saved to: {output_path}")


if __name__ == "__main__":
    analyze_creator()
