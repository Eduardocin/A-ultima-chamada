#!/bin/zsh
# UI10-CLIPS: Theo's two silent MP4s plus the approved soundtracks, as WebM (VP8 + Vorbis, 1280x720; see BUG-022),
# written over Assets/Video/*.webm. The .meta files (GUIDs) stay, so no scene changes.
# Needs uv and ffmpeg with libvpx. The Vorbis track comes from libsndfile: Homebrew's ffmpeg has no libvorbis.
# UI14 adds the Música and final videos. Each argument is track=file, so one video can be redone alone.
# Usage: zsh AgentScripts/convert_videos.sh intro=intro.mp4 amizade=friendship.mp4 musica=music.mp4 final=final.mp4
set -euo pipefail
typeset -A files
for arg in "$@"; do files[${arg%%=*}]=${arg#*=}; files[${arg%%=*}]=${files[${arg%%=*}]:A}; done
cd "${0:A:h}/.."
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
python() { uv run -q --no-project --with numpy --with scipy --with soundfile python "$@" }
python AgentScripts/generate_video_soundtracks.py . "$work" ${(k)files}

convert() {
    local video=$1 track=$2 name=$3 rate=$4
    local loudness=$(ffmpeg -nostdin -hide_banner -i "$work/${track}_raw.wav" -af ebur128 -f null - 2>&1 \
        | awk '/^ +I:/ {print $2}' | tail -1)
    ffmpeg -nostdin -v error -i "$work/${track}_raw.wav" -af "volume=$((-21.0 - loudness))dB" -ar 48000 \
        -c:a pcm_s24le "$work/$track.wav"
    python - "$work/$track.wav" "$work/$track.ogg" <<'PY'
import sys
import soundfile as sf
data, rate = sf.read(sys.argv[1])
with sf.SoundFile(sys.argv[2], "w", rate, 2, format="OGG", subtype="VORBIS", compression_level=0.4) as out:
    for i in range(0, len(data), 4096):  # in blocks: long single Vorbis writes are fragile
        out.write(data[i:i + 4096])
PY
    ffmpeg -nostdin -v error -y -i "$video" -i "$work/$track.ogg" -map 0:v:0 -map 1:a -vf scale=1280:720 \
        -pix_fmt yuv420p -c:v libvpx -b:v "$rate" -crf 8 -deadline good -cpu-used 2 -threads 8 -c:a copy \
        "Assets/Video/$name.webm"
    echo "Assets/Video/$name.webm"
}

typeset -A names rates
names=(intro VID_intro amizade VID_memory_friendship musica VID_memory_music final VID_memory_final)
rates=(intro 3000k amizade 4000k musica 4000k final 4000k)
for track in ${(k)files}; do convert "${files[$track]}" $track ${names[$track]} ${rates[$track]}; done
