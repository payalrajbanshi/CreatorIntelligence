
import json
import re
from pathlib import Path

BASE_DIR = Path(__file__).resolve().parents[1]

IDEAS_FILE = BASE_DIR / "results" / "campaign_ideas.md"
TRANSCRIPTS_DIR = BASE_DIR / "transcripts"
UPLOADS_DIR = BASE_DIR / "uploads"
OUTPUT_DIR = BASE_DIR / "results"

# Matches references such as:
# video1 ([29.04s - 36.38s])
REFERENCE_PATTERN = re.compile(
    r"\b(video[\w-]*)\b[^\n]*?"
    r"\[\s*(\d+(?:\.\d+)?)s\s*-\s*"
    r"(\d+(?:\.\d+)?)s\s*\]",
    re.IGNORECASE
)


def read_references():
    if not IDEAS_FILE.exists():
        raise FileNotFoundError(
            f"Campaign ideas file not found: {IDEAS_FILE}"
        )

    content = IDEAS_FILE.read_text(encoding="utf-8")

    references = []
    seen = set()

    for line in content.splitlines():
        matches = REFERENCE_PATTERN.findall(line)

        for video_name, start, end in matches:
            reference = {
                "video": video_name,
                "start": float(start),
                "end": float(end)
            }

            key = (
                reference["video"].lower(),
                reference["start"],
                reference["end"]
            )

            if key not in seen:
                references.append(reference)
                seen.add(key)

    return references


def find_video(video_name):
    matches = list(
        UPLOADS_DIR.glob(video_name + ".*")
    )

    return matches[0] if matches else None


def extract_segments(transcript, start, end):
    matching_segments = []

    for segment in transcript.get("segments", []):
        segment_start = float(segment["start"])
        segment_end = float(segment["end"])

        # Include segments that overlap the requested interval.
        if segment_start < end and segment_end > start:
            matching_segments.append({
                "start": segment_start,
                "end": segment_end,
                "text": segment["text"]
            })

    return matching_segments


def process_reference(reference):
    video_name = reference["video"]
    start = reference["start"]
    end = reference["end"]

    result = {
        "video": video_name,
        "requested_start": start,
        "requested_end": end,
        "status": "invalid",
        "validation_errors": [],
        "transcript_segments": []
    }

    if start < 0 or end <= start:
        result["validation_errors"].append(
            "Invalid timestamp range."
        )
        return result

    video_path = find_video(video_name)

    if video_path is None:
        result["validation_errors"].append(
            "Original video file not found."
        )
    else:
        result["video_file"] = video_path.name

    transcript_path = TRANSCRIPTS_DIR / f"{video_name}.json"

    if not transcript_path.exists():
        result["validation_errors"].append(
            "Transcript JSON file not found."
        )
        return result

    transcript = json.loads(
        transcript_path.read_text(encoding="utf-8")
    )

    duration = float(transcript.get("duration", 0))
    result["video_duration"] = duration

    if duration <= 0:
        result["validation_errors"].append(
            "Transcript has no valid video duration."
        )
    elif end > duration:
        result["validation_errors"].append(
            f"Requested end time {end}s exceeds "
            f"transcript duration {duration}s."
        )

    if not result["validation_errors"]:
        segments = extract_segments(transcript, start, end)

        if not segments:
            result["validation_errors"].append(
                "No transcript segments found in this time range."
            )
        else:
            result["transcript_segments"] = segments
            result["status"] = "verified"

    return result


def main():
    print("Reading campaign evidence references...")

    references = read_references()

    if not references:
        raise ValueError(
            "No video timestamp references found in campaign_ideas.md"
        )

    print(f"Found {len(references)} unique references.")

    evidence_results = []

    for reference in references:
        print(
            f"Checking {reference['video']}: "
            f"{reference['start']}s - {reference['end']}s"
        )

        evidence_results.append(
            process_reference(reference)
        )

    OUTPUT_DIR.mkdir(exist_ok=True)

    output = {
        "total_references": len(evidence_results),
        "verified_references": sum(
            item["status"] == "verified"
            for item in evidence_results
        ),
        "failed_references": sum(
            item["status"] != "verified"
            for item in evidence_results
        ),
        "evidence": evidence_results
    }

    output_path = OUTPUT_DIR / "evidence.json"

    output_path.write_text(
        json.dumps(output, indent=4, ensure_ascii=False),
        encoding="utf-8"
    )

    print("\nEvidence extraction completed!")
    print(f"Total references: {output['total_references']}")
    print(f"Verified: {output['verified_references']}")
    print(f"Failed: {output['failed_references']}")
    print(f"Saved to: {output_path}")


if __name__ == "__main__":
    main()
