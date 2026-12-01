#!/bin/zsh
# UI10-TEST: the short silent video the tests play (VP8 WebM 1280x720, dark card fading in and out). It was the
# provisional intro of UI04. The delivered videos of Assets/Video come from convert_videos.sh; this never writes there.
# Needs Xcode's swift (text rendering) and ffmpeg with libvpx.
# Usage: zsh AgentScripts/generate_placeholder_videos.sh
set -euo pipefail
cd "${0:A:h}/.."
out=Assets/Tests/Fixtures
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
mkdir -p "$out"

cat > "$work/card.swift" <<'SWIFT'
import AppKit
let args = CommandLine.arguments
let (title, subtitle, path) = (args[1], args[2], args[3])
let size = NSSize(width: 1280, height: 720)
let image = NSImage(size: size)
image.lockFocus()
NSColor(red: 0.07, green: 0.06, blue: 0.10, alpha: 1).setFill()
NSRect(origin: .zero, size: size).fill()
let style = NSMutableParagraphStyle()
style.alignment = .center
func draw(_ text: String, _ font: NSFont, _ color: NSColor, _ y: CGFloat) {
    let attributes: [NSAttributedString.Key: Any] = [.font: font, .foregroundColor: color, .paragraphStyle: style]
    NSString(string: text).draw(in: NSRect(x: 0, y: y, width: size.width, height: font.pointSize * 1.4), withAttributes: attributes)
}
draw(title, NSFont.systemFont(ofSize: 64, weight: .semibold), NSColor(red: 0.88, green: 0.71, blue: 0.35, alpha: 1), 360)
draw(subtitle, NSFont.systemFont(ofSize: 28), NSColor(white: 0.75, alpha: 1), 300)
image.unlockFocus()
let bitmap = NSBitmapImageRep(data: image.tiffRepresentation!)!
try! bitmap.representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: path))
SWIFT

card() {
    local name=$1 title=$2 subtitle=$3 seconds=$4
    xcrun swift "$work/card.swift" "$title" "$subtitle" "$work/$name.png"
    ffmpeg -loglevel error -y -loop 1 -i "$work/$name.png" -t "$seconds" -r 30 \
        -vf "scale=1280:720,fade=in:0:15,fade=out:st=$((seconds - 1)):d=0.8,format=yuv420p" \
        -c:v libvpx -b:v 1M -crf 10 -auto-alt-ref 0 -an -fflags +bitexact -flags:v +bitexact \
        "$out/$name.webm"
    echo "$out/$name.webm"
}

card VID_test "Última Chamada" "Vídeo de teste" 4
