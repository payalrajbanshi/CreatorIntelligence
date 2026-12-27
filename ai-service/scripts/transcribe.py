
from faster_whisper import WhisperModel
from pathlib import Path
import json
import sys

MODEL_SIZE = "base"

def transcribe_video(video_path: str):

    video_path = Path(video_path)

    if not video_path.exists():
        raise FileNotFoundError(f"Video not found: {video_path}")

    print("Loading Whisper model...")

    model = WhisperModel(
        MODEL_SIZE,
        device="cpu",
        compute_type="int8"
    )

    print("Transcribing video...")

    segments, info = model.transcribe(
        str(video_path),
        beam_size=5,
        word_timestamps=True
    )

    transcript = []

    for segment in segments:
        transcript.append({
            "start": round(segment.start, 2),
            "end": round(segment.end, 2),
            "text": segment.text.strip(),
            "words": [
                {
                    "start": round(word.start, 2),
                    "end": round(word.end, 2),
                    "word": word.word
                }
                for word in (segment.words or [])
            ]
        })

    result = {
        "language": info.language,
        "duration": info.duration,
        "segments": transcript
    }

    output_dir = Path("transcripts")
    output_dir.mkdir(exist_ok=True)

    output_path = output_dir / f"{video_path.stem}.json"

    output_path.write_text(
        json.dumps(result, indent=4, ensure_ascii=False),
        encoding="utf-8"
    )

    print(f"\nTranscription complete!")
    print(f"Output saved to: {output_path.resolve()}")

    return result


if __name__ == "__main__":

    if len(sys.argv) < 2:
        print("Usage: python scripts/transcribe.py <video_path>")
        sys.exit(1)

    transcribe_video(sys.argv[1])
