#!/usr/bin/env python3
"""Generate original, dependency-free prototype audio loops and effects."""

import math
import random
import struct
import wave
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
AUDIO_DIR = ROOT / "Assets" / "Resources" / "Audio"
SAMPLE_RATE = 22050


def save_wav(name, samples):
    peak = max((abs(sample) for sample in samples), default=1.0) or 1.0
    scale = min(0.92 / peak, 1.0)
    path = AUDIO_DIR / name
    with wave.open(str(path), "wb") as output:
        output.setnchannels(1)
        output.setsampwidth(2)
        output.setframerate(SAMPLE_RATE)
        output.writeframes(
            b"".join(
                struct.pack("<h", int(max(-1.0, min(1.0, sample * scale)) * 32767))
                for sample in samples
            )
        )


def engine_loop():
    duration = 3.0
    count = int(SAMPLE_RATE * duration)
    samples = []
    for index in range(count):
        time = index / SAMPLE_RATE
        phase = 2.0 * math.pi * (
            72.0 * time + 27.0 * (1.0 - math.cos(2.0 * math.pi * time / duration))
        )
        value = (
            0.62 * math.sin(phase)
            + 0.24 * math.sin(2.0 * phase + 0.2)
            + 0.1 * math.sin(3.0 * phase + 0.5)
            + 0.04 * math.sin(5.0 * phase)
        )
        samples.append(value)
    save_wav("engine_loop.wav", samples)


def boost_whoosh():
    random.seed(418)
    duration = 1.25
    count = int(SAMPLE_RATE * duration)
    samples = []
    for index in range(count):
        time = index / SAMPLE_RATE
        progress = time / duration
        envelope = math.sin(math.pi * progress) ** 1.6
        frequency = 90.0 + 300.0 * progress
        tone = math.sin(2.0 * math.pi * frequency * time)
        noise = random.uniform(-1.0, 1.0)
        samples.append(envelope * (0.46 * noise + 0.54 * tone))
    save_wav("boost_whoosh.wav", samples)


def tire_skid():
    random.seed(902)
    duration = 0.9
    count = int(SAMPLE_RATE * duration)
    samples = []
    for index in range(count):
        time = index / SAMPLE_RATE
        progress = time / duration
        envelope = min(1.0, progress * 12.0, (1.0 - progress) * 8.0)
        squeal = math.sin(2.0 * math.pi * (620.0 + 90.0 * progress) * time)
        noise = random.uniform(-1.0, 1.0)
        samples.append(envelope * (0.55 * noise + 0.45 * squeal))
    save_wav("tire_skid.wav", samples)


def city_theme():
    notes = (110.0, 164.81, 220.0, 164.81)
    duration = 8.0
    count = int(SAMPLE_RATE * duration)
    samples = []
    for index in range(count):
        time = index / SAMPLE_RATE
        section = int(time // 2.0)
        local_time = time % 2.0
        envelope = min(1.0, local_time * 4.0, (2.0 - local_time) * 4.0)
        root = notes[section]
        chord = root * (1.0 + 0.25 * math.sin(2.0 * math.pi * time / 8.0))
        bass = math.sin(2.0 * math.pi * (root * 0.5) * time)
        pad = (
            math.sin(2.0 * math.pi * chord * time)
            + 0.45 * math.sin(2.0 * math.pi * chord * 1.5 * time + 0.3)
            + 0.25 * math.sin(2.0 * math.pi * chord * 2.0 * time + 0.6)
        )
        samples.append(envelope * (0.28 * bass + 0.14 * pad))
    save_wav("vesper_theme.wav", samples)


def main():
    AUDIO_DIR.mkdir(parents=True, exist_ok=True)
    engine_loop()
    boost_whoosh()
    tire_skid()
    city_theme()
    for audio_file in sorted(AUDIO_DIR.glob("*.wav")):
        print(f"{audio_file.relative_to(ROOT)} ({audio_file.stat().st_size} bytes)")


if __name__ == "__main__":
    main()
