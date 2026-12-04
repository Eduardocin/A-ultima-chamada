"""UI02-SFX / UI03: synthesizes the provisional sounds and music (no external assets, no license).

Run from the repository root:  python3 AgentScripts/generate_placeholder_sfx.py [cafe|tower|door]
Writes mono 16-bit 44.1 kHz WAVs to Assets/Audio/{SFX,Music,Ambience}/. Final audio replaces these in Sprint 6.
Deterministic (fixed seeds), so rerunning produces identical files.
"""
import math
import os
import random
import struct
import wave

RATE = 44100
OUT = os.path.join("Assets", "Audio", "SFX")
MUSIC = os.path.join("Assets", "Audio", "Music")
AMBIENCE = os.path.join("Assets", "Audio", "Ambience")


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


def write(name, samples, folder=OUT):
    path = os.path.join(folder, name)
    with wave.open(path, "wb") as wav:
        wav.setnchannels(1)
        wav.setsampwidth(2)
        wav.setframerate(RATE)
        wav.writeframes(b"".join(struct.pack("<h", int(max(-1, min(1, s)) * 32767)) for s in samples))
    print("wrote", path)


def lowpass(samples, cutoff):
    """One-pole low-pass filter."""
    a = 1.0 - math.exp(-2 * math.pi * cutoff / RATE)
    out, y = [], 0.0
    for x in samples:
        y += a * (x - y)
        out.append(y)
    return out


def lowpass_loop(samples, cutoff):
    """UI11-LOOP: low-pass of a looping buffer. The second lap starts with the filter already settled, so the end
    meets the start without a jump."""
    return lowpass(samples + samples, cutoff)[len(samples):]


def footstep(seed, thump_hz, cutoff):
    """UI03-SFX: muffled step, a filtered noise scuff over a short low thump."""
    rng = random.Random(seed)
    n = int(RATE * 0.14)
    noise = lowpass([rng.uniform(-1, 1) for _ in range(n)], cutoff)
    out = []
    for i in range(n):
        t = i / RATE
        env = min(1.0, t / 0.004) * math.exp(-38 * t)
        out.append(0.45 * env * (1.6 * noise[i] + 0.5 * math.sin(2 * math.pi * thump_hz * t)))
    return out


def gate_creak():
    """UI03-SFX: low creak (bowed, wobbling pitch) ending with a soft thunk."""
    rng = random.Random(7)
    n = int(RATE * 1.3)
    out, phase = [], 0.0
    for i in range(n):
        t = i / RATE
        freq = 150 - 30 * t / 1.3 + 9 * math.sin(2 * math.pi * 5.5 * t)
        phase += 2 * math.pi * freq / RATE
        saw = sum(math.sin(k * phase) / k for k in range(1, 7))
        grain = 0.6 + 0.4 * rng.random()
        env = min(1.0, t / 0.08) * (1.0 if t < 1.0 else math.exp(-12 * (t - 1.0)))
        out.append(0.22 * env * grain * saw)
    out = lowpass(out, 1800)
    thunk = tone([70.0, 140.0], 0.35, volume=0.5, attack=0.003, decay=14.0)
    start = int(RATE * 1.05)
    for i, v in enumerate(thunk):
        if start + i < len(out):
            out[start + i] += v
    return out


def door_pass():
    """S6-MA-03 (door): a short wooden creak, higher and quicker than the gate, then a latch click (~0.55 s)."""
    rng = random.Random(17)
    n = int(RATE * 0.55)
    out, phase = [], 0.0
    for i in range(n):
        t = i / RATE
        freq = 260 + 60 * t / 0.35 + 14 * math.sin(2 * math.pi * 9 * t)
        phase += 2 * math.pi * freq / RATE
        saw = sum(math.sin(k * phase) / k for k in range(1, 6))
        grain = 0.55 + 0.45 * rng.random()
        env = min(1.0, t / 0.03) * (1.0 if t < 0.3 else math.exp(-25 * (t - 0.3)))
        out.append(0.16 * env * grain * saw)
    out = lowpass(out, 2400)
    click = tone([1900.0, 3100.0], 0.08, volume=0.35, attack=0.001, decay=70.0)
    thunk = tone([110.0, 220.0], 0.15, volume=0.35, attack=0.002, decay=30.0)
    start = int(RATE * 0.38)
    for i, v in enumerate(click):
        if start + i < n:
            out[start + i] += v
    for i, v in enumerate(thunk):
        if start + i < n:
            out[start + i] += v
    return out


def bell_toll():
    """UI03-ALIGN: one distant bell toll on A ("quando o sino tocar"), long inharmonic decay."""
    n = int(RATE * 4.5)
    # (ratio, amplitude, decay) partials of a church-like bell: hum, prime, minor third, fifth, nominal.
    partials = [(0.5, 0.5, 0.9), (1.0, 1.0, 1.3), (1.19, 0.45, 1.8), (1.5, 0.3, 2.4), (2.0, 0.35, 2.0), (2.66, 0.15, 3.5)]
    base = 220.0
    out = []
    for i in range(n):
        t = i / RATE
        strike = min(1.0, t / 0.004)
        value = sum(a * math.exp(-d * t) * math.sin(2 * math.pi * base * r * t) for r, a, d in partials)
        out.append(0.3 * strike * value)
    return lowpass(out, 3000)  # distance


def loop_noise(seed, length, fade, make):
    """Renders length+fade samples with make(rng, count) and crossfades the tail into the head (seamless loop)."""
    raw = make(random.Random(seed), length + fade)
    out = raw[:length]
    for i in range(fade):
        k = i / fade
        out[i] = out[i] * k + raw[length + i] * (1 - k)
    return out


def fountain_raw(rng, count):
    """Running water: band-limited noise with a trembling level, plus sparse small bubbles."""
    white = [rng.uniform(-1, 1) for _ in range(count)]
    low = lowpass(white, 900)
    band = lowpass([w - l for w, l in zip(white, low)], 4500)
    out, level = [], 0.6
    for i in range(count):
        level += 0.002 * (rng.uniform(0.35, 1.0) - level)
        out.append(band[i] * level)
    for _ in range(int(count / RATE * 9)):
        start, freq = rng.randrange(count), rng.uniform(500, 1400)
        for j in range(int(RATE * 0.03)):
            if start + j >= count:
                break
            t = j / RATE
            out[start + j] += 0.25 * math.exp(-120 * t) * math.sin(2 * math.pi * freq * (1 + 6 * t) * t)
    return out


def fountain():
    out = loop_noise(5, int(RATE * 12), int(RATE * 1.5), fountain_raw)
    peak = max(abs(v) for v in out)
    return [0.35 * v / peak for v in out]


# UI03-MUSIC: 8 bars at 72 BPM in A minor (about 26.7 s), looped.
BPM = 72.0
BEAT = 60.0 / BPM
BAR = 4 * BEAT
CHORDS = [  # (bass root, pad notes) in Hz
    (110.00, [220.00, 261.63, 329.63]),  # Am
    (87.31, [174.61, 220.00, 261.63]),   # F
    (130.81, [196.00, 261.63, 329.63]),  # C
    (98.00, [196.00, 246.94, 293.66]),   # G
    (110.00, [220.00, 261.63, 329.63]),  # Am
    (87.31, [174.61, 220.00, 261.63]),   # F
    (73.42, [174.61, 220.00, 293.66]),   # Dm
    (82.41, [207.65, 246.94, 329.63]),   # E
]
LOOP = int(RATE * BAR * len(CHORDS))


def add_note(buffer, start, duration, freq, volume, attack, release, partials):
    """Adds a note into a looping buffer; the tail past the end wraps to the start (seamless loop)."""
    total = int(RATE * (duration + release))
    begin = int(RATE * start)
    for i in range(total):
        t = i / RATE
        if t < attack:
            env = t / attack
        elif t < duration:
            env = 1.0
        else:
            env = math.exp(-5.0 * (t - duration) / release)
        value = sum(a * math.sin(2 * math.pi * freq * r * t) for r, a in partials)
        buffer[(begin + i) % len(buffer)] += volume * env * value


def music_layers():
    base = [0.0] * LOOP
    layer = [0.0] * LOOP
    pad = [(1.0, 1.0), (2.0, 0.18), (3.0, 0.06)]
    bass = [(1.0, 1.0), (2.0, 0.3)]
    bell = [(1.0, 1.0), (2.76, 0.25), (5.4, 0.08)]
    for bar, (root, notes) in enumerate(CHORDS):
        start = bar * BAR
        for note in notes:
            add_note(base, start, BAR * 0.9, note, 0.09, 0.9, 1.4, pad)
        for beat in (0, 2):
            add_note(base, start + beat * BEAT, BEAT * 1.6, root, 0.16, 0.03, 0.5, bass)
        # Recovered layer: upper-octave arpeggio in eighth notes, like distant bells.
        arpeggio = [notes[0] * 2, notes[1] * 2, notes[2] * 2, notes[1] * 4]
        for step in range(8):
            freq = arpeggio[step % 4] if step < 4 else arpeggio[(7 - step) % 4]
            add_note(layer, start + step * BEAT / 2, 0.05, freq, 0.16, 0.005, 1.1, bell)
    return base, layer


def wind():
    """UI03-MUSIC: soft wind bed, brown noise with slow swells, 12 s loop (ends crossfaded)."""
    rng = random.Random(3)
    length, fade = int(RATE * 12), int(RATE * 1.5)
    raw, y = [], 0.0
    for i in range(length + fade):
        y = 0.995 * y + 0.06 * rng.uniform(-1, 1)
        t = i / RATE
        swell = 0.55 + 0.25 * math.sin(2 * math.pi * t / 6.0) + 0.2 * math.sin(2 * math.pi * t / 4.0)
        raw.append(y * swell)
    raw = lowpass(raw, 700)
    out = raw[:length]
    for i in range(fade):
        k = i / fade
        out[i] = out[i] * k + raw[length + i] * (1 - k)
    peak = max(abs(v) for v in out)
    return [0.5 * v / peak for v in out]


# UI05-MUSIC (S4-MA-02): the Cafeteria. A quiet room ("A casa anda quieta"), the same room with a record
# crackling, and the gramophone tune Dona Marta never finishes ("sobe, sobe... e some"), here with its ending.
CAFE_LOOP = int(RATE * 12)


def cafe_room():
    """Quiet interior: soft fridge-like hum plus a wall clock ticking once a second (12 s loop)."""
    rng = random.Random(21)
    out = [0.0] * CAFE_LOOP
    for i in range(CAFE_LOOP):
        t = i / RATE
        out[i] = 0.025 * math.sin(2 * math.pi * 58 * t) + 0.012 * math.sin(2 * math.pi * 116 * t)
    hiss = lowpass([rng.uniform(-1, 1) for _ in range(CAFE_LOOP)], 500)
    for i in range(CAFE_LOOP):
        out[i] += 0.05 * hiss[i]
    for second in range(12):
        tick = tone([2100.0, 3400.0], 0.05, volume=0.12 if second % 2 == 0 else 0.09, attack=0.001, decay=90.0)
        start = second * RATE
        for j, v in enumerate(tick):
            out[(start + j) % CAFE_LOOP] += v
    return out


def crackle(seed, count, rate_per_second):
    """Record surface: faint hiss and sparse clicks."""
    rng = random.Random(seed)
    out = [0.012 * v for v in lowpass([rng.uniform(-1, 1) for _ in range(count)], 2500)]
    for _ in range(int(count / RATE * rate_per_second)):
        start, size = rng.randrange(count), rng.uniform(0.05, 0.2)
        for j in range(int(RATE * 0.002)):
            out[(start + j) % count] += size * (1 - j / (RATE * 0.002)) * rng.choice((-1, 1))
    return out


def gramophone():
    """Waltz in C at 96 BPM, 8 bars of 3/4 (15 s), band-limited like an old record, over crackle."""
    beat = 60.0 / 96
    bar = 3 * beat
    buffer = [0.0] * int(RATE * bar * 8)
    c4, d4, e4, f4, g4, a4, b4 = 261.63, 293.66, 329.63, 349.23, 392.00, 440.00, 493.88
    c5, d5, e5 = 523.25, 587.33, 659.25
    # Rises, rises... and this time resolves on the last bar.
    melody = [[c4, e4, g4], [a4, g4, e4], [f4, a4, c5], [b4, g4, None],
              [c4, e4, g4], [a4, c5, e5], [d5, b4, g4], [c5, None, None]]
    chords = [(130.81, [c4, e4, g4]), (174.61, [f4, a4, c5]), (174.61, [f4, a4, c5]), (196.00, [g4, b4, d5]),
              (130.81, [c4, e4, g4]), (174.61, [f4, a4, c5]), (196.00, [g4, b4, d5]), (130.81, [c4, e4, g4])]
    voice = [(1.0, 1.0), (2.0, 0.35), (3.0, 0.15)]
    pad = [(1.0, 1.0), (2.0, 0.12)]
    for index, (notes, (root, chord)) in enumerate(zip(melody, chords)):
        start = index * bar
        for step, note in enumerate(notes):
            if note is not None:
                length = beat * (3 if index == 7 else 0.9)
                add_note(buffer, start + step * beat, length, note, 0.16, 0.02, 0.6, voice)
        add_note(buffer, start, beat * 0.8, root / 2, 0.14, 0.01, 0.3, pad)
        for step in (1, 2):
            for note in chord:
                add_note(buffer, start + step * beat, beat * 0.5, note / 2, 0.035, 0.01, 0.2, pad)
    highpassed = [x - y for x, y in zip(buffer, lowpass_loop(buffer, 280))]
    record = lowpass_loop(highpassed, 3200)
    surface = crackle(31, len(record), 6)
    mixed = [r + c for r, c in zip(record, surface)]
    peak = max(abs(v) for v in mixed)
    return [0.8 * v / peak for v in mixed]


CAFE_GAIN = 10 ** (10 / 20)  # UI11-CAFE: +10 dB, the same on both ambiences so they still crossfade in place


def write_cafe():
    room = cafe_room()
    write("AMB_cafe.wav", [CAFE_GAIN * r for r in room], AMBIENCE)
    # Same room sample for sample, plus the crackle of a record, so it crossfades in place.
    write("AMB_cafe_recovered.wav", [CAFE_GAIN * (r + c) for r, c in zip(room, crackle(41, CAFE_LOOP, 4))], AMBIENCE)
    write("MUS_cafe_gramophone.wav", gramophone(), MUSIC)


# UI06 (S5-MA-02): the Tower. Strong wind high up over the hum of a structure without power; once the final
# memory returns, the same wind with the living city below, and the final theme joining the plaza and the café.
TOWER_LOOP = int(RATE * 12)


def tower_wind():
    """Strong wind with gusts (brown noise, brighter than the plaza's) over a low beating hum. 12 s loop."""
    rng = random.Random(51)
    fade = int(RATE * 1.5)
    raw, y = [], 0.0
    for i in range(TOWER_LOOP + fade):
        y = 0.99 * y + 0.08 * rng.uniform(-1, 1)
        t = i / RATE
        gust = 0.5 + 0.3 * math.sin(2 * math.pi * t / 3.0) + 0.2 * math.sin(2 * math.pi * t / 1.7)
        raw.append(y * gust)
    raw = lowpass(raw, 1400)
    out = raw[:TOWER_LOOP]
    for i in range(fade):
        k = i / fade
        out[i] = out[i] * k + raw[TOWER_LOOP + i] * (1 - k)
    peak = max(abs(v) for v in out)
    out = [0.5 * v / peak for v in out]
    for i in range(TOWER_LOOP):  # 45 Hz and 46 Hz beat once a second, so the hum loops cleanly
        t = i / RATE
        out[i] += 0.05 * (math.sin(2 * math.pi * 45 * t) + math.sin(2 * math.pi * 46 * t))
    return out


def city_below():
    """The living city far below: a soft murmur and a distant bell twice per loop."""
    rng = random.Random(61)
    white = [rng.uniform(-1, 1) for _ in range(TOWER_LOOP)]
    low = lowpass(white, 300)
    murmur = lowpass([w - l for w, l in zip(white, low)], 1200)
    out = []
    for i in range(TOWER_LOOP):
        t = i / RATE
        out.append(0.06 * murmur[i] * (0.7 + 0.3 * math.sin(2 * math.pi * t / 4.0)))
    for start in (2.0, 8.0):
        bell = lowpass(tone([440.0, 660.0, 880.0], 3.5, volume=0.05, attack=0.004, decay=1.2), 1500)
        begin = int(RATE * start)
        for j, v in enumerate(bell):
            out[(begin + j) % TOWER_LOOP] += v
    return out


def final_theme():
    """16 bars of 3/4 at 80 BPM (36 s). Bars 1-8: the plaza progression with its bell arpeggio. Bars 9-16:
    Helena's waltz from the gramophone, whole, over its chords and the same bells."""
    beat = 60.0 / 80
    bar = 3 * beat
    buffer = [0.0] * int(RATE * bar * 16)
    c4, d4, e4, f4, g4, a4, b4 = 261.63, 293.66, 329.63, 349.23, 392.00, 440.00, 493.88
    c5, d5, e5 = 523.25, 587.33, 659.25
    plaza = CHORDS  # (bass root, pad notes) from the plaza music
    waltz = [(130.81, [c4, e4, g4]), (174.61, [f4, a4, c5]), (174.61, [f4, a4, c5]), (196.00, [g4, b4, d5]),
             (130.81, [c4, e4, g4]), (174.61, [f4, a4, c5]), (196.00, [g4, b4, d5]), (130.81, [c4, e4, g4])]
    melody = [[c4, e4, g4], [a4, g4, e4], [f4, a4, c5], [b4, g4, None],
              [c4, e4, g4], [a4, c5, e5], [d5, b4, g4], [c5, None, None]]
    pad = [(1.0, 1.0), (2.0, 0.18), (3.0, 0.06)]
    bass = [(1.0, 1.0), (2.0, 0.3)]
    bell = [(1.0, 1.0), (2.76, 0.25), (5.4, 0.08)]
    voice = [(1.0, 1.0), (2.0, 0.35), (3.0, 0.15)]
    for index, (root, notes) in enumerate(plaza + waltz):
        start = index * bar
        for note in notes:
            add_note(buffer, start, bar * 0.9, note, 0.07, 0.6, 1.2, pad)
        add_note(buffer, start, beat * 1.6, root / 2 if root > 120 else root, 0.14, 0.03, 0.5, bass)
        arpeggio = [notes[0] * 2, notes[1] * 2, notes[2] * 2]
        for step in range(6):  # eighth notes up and back down
            freq = arpeggio[step] if step < 3 else arpeggio[5 - step]
            add_note(buffer, start + step * beat / 2, 0.05, freq, 0.09 if index >= 8 else 0.13, 0.005, 1.0, bell)
        if index >= 8:
            for step, note in enumerate(melody[index - 8]):
                if note is not None:
                    length = beat * (3 if index == 15 else 0.9)
                    add_note(buffer, start + step * beat, length, note, 0.15, 0.03, 0.7, voice)
    peak = max(abs(v) for v in buffer)
    return [0.85 * v / peak for v in buffer]


def write_tower():
    wind_loop = tower_wind()
    write("AMB_tower.wav", wind_loop, AMBIENCE)
    # Same wind sample for sample, plus the city, so it crossfades in place.
    write("AMB_tower_recovered.wav", [w + c for w, c in zip(wind_loop, city_below())], AMBIENCE)
    write("MUS_final.wav", final_theme(), MUSIC)


if __name__ == "__main__":
    import sys
    if sys.argv[1:] == ["cafe"]:  # UI05: only the Cafeteria files, leaving the plaza ones untouched
        write_cafe()
        sys.exit(0)
    if sys.argv[1:] == ["tower"]:  # UI06: only the Tower and final files
        write_tower()
        sys.exit(0)
    if sys.argv[1:] == ["door"]:  # S6-MA-03: only the door sound
        write("SFX_door.wav", door_pass())
        sys.exit(0)
    os.makedirs(OUT, exist_ok=True)
    # Clue: short bright two-note chime (E6 -> B6).
    write("SFX_clue.wav", sequence([([1318.5, 2637.0], 0.12), ([1975.5, 3951.1], 0.35)]))
    # Memory found: rising arpeggio (A4, C#5, E5, A5).
    write("SFX_memory_found.wav", sequence([([440.0, 880.0], 0.14), ([554.4, 1108.7], 0.14),
                                            ([659.3, 1318.5], 0.14), ([880.0, 1760.0], 0.6)]))
    # Memory recovered: warm major chord swell (A3 + C#4 + E4 + A4), longer tail.
    write("SFX_memory_recovered.wav", tone([220.0, 277.2, 329.6, 440.0, 554.4], 1.6, volume=0.45, attack=0.15, decay=2.2))
    # UI03-SFX: steps (pitch variation baked into each file), interaction click, gate creak.
    write("SFX_step_1.wav", footstep(11, 95.0, 1400))
    write("SFX_step_2.wav", footstep(12, 110.0, 1700))
    # UI11-CLICK: 1.0 (it was 0.5) so it is heard over the music.
    write("SFX_interact.wav", tone([1180.0, 2360.0], 0.09, volume=1.0, attack=0.002, decay=45.0))
    write("SFX_gate_open.wav", gate_creak())
    write("SFX_door.wav", door_pass())

    # UI03-MUSIC: same gain for both tracks, so the base is sample-identical in each and a linear
    # crossfade keeps it constant while only the bell layer fades in.
    os.makedirs(MUSIC, exist_ok=True)
    os.makedirs(AMBIENCE, exist_ok=True)
    base, layer = music_layers()
    full = [b + l for b, l in zip(base, layer)]
    gain = 0.85 / max(max(abs(v) for v in full), max(abs(v) for v in base))
    write("MUS_plaza_base.wav", [gain * v for v in base], MUSIC)
    write("MUS_plaza_recovered.wav", [gain * v for v in full], MUSIC)
    write("AMB_plaza.wav", wind(), AMBIENCE)

    # UI03-ALIGN (Narrativa S2): "a fonte voltou a correr" and "quando o sino tocar". The recovered
    # ambience is the same wind, sample for sample, plus the fountain, so it crossfades in place.
    write("AMB_plaza_recovered.wav", [w + f for w, f in zip(wind(), fountain())], AMBIENCE)
    write("SFX_bell_toll.wav", bell_toll())
    write_cafe()
    write_tower()
