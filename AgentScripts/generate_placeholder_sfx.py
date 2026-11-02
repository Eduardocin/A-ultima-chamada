"""UI02-SFX: synthesizes the provisional investigation sounds (no external assets, no license).

Run from the repository root:  python3 AgentScripts/generate_placeholder_sfx.py
Writes mono 16-bit 44.1 kHz WAVs to Assets/Audio/SFX/. Final sounds replace these in Sprint 6.
"""
import math
import os
import struct
import wave

RATE = 44100
OUT = os.path.join("Assets", "Audio", "SFX")


def tone(freqs, duration, volume=0.35, attack=0.01, decay=6.0):
    """Sum of sine partials with a short attack and exponential decay (soft bell/chime)."""
    samples = []
    for i in range(int(RATE * duration)):
        t = i / RATE
        env = min(1.0, t / attack) * math.exp(-decay * t)
        value = sum(math.sin(2 * math.pi * f * t) / (k + 1) for k, f in enumerate(freqs))
        samples.append(volume * env * value / len(freqs))
    return samples


def sequence(notes):
    out = []
    for freqs, duration in notes:
        out.extend(tone(freqs, duration))
    return out


def write(name, samples):
    path = os.path.join(OUT, name)
    with wave.open(path, "wb") as wav:
        wav.setnchannels(1)
        wav.setsampwidth(2)
        wav.setframerate(RATE)
        wav.writeframes(b"".join(struct.pack("<h", int(max(-1, min(1, s)) * 32767)) for s in samples))
    print("wrote", path)


if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    # Clue: short bright two-note chime (E6 -> B6).
    write("SFX_clue.wav", sequence([([1318.5, 2637.0], 0.12), ([1975.5, 3951.1], 0.35)]))
    # Memory found: rising arpeggio (A4, C#5, E5, A5).
    write("SFX_memory_found.wav", sequence([([440.0, 880.0], 0.14), ([554.4, 1108.7], 0.14),
                                            ([659.3, 1318.5], 0.14), ([880.0, 1760.0], 0.6)]))
    # Memory recovered: warm major chord swell (A3 + C#4 + E4 + A4), longer tail.
    write("SFX_memory_recovered.wav", tone([220.0, 277.2, 329.6, 440.0, 554.4], 1.6, volume=0.45, attack=0.15, decay=2.2))
