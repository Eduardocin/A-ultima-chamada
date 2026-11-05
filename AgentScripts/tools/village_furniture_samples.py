"""Authorized PixelLab art trials only; writes previews outside Unity Assets."""
import base64
import io
import json
import pathlib
import sys
from PIL import Image
from pixellab_mcp import PixelLabMcp

folder = pathlib.Path("docs/evidence/village-furniture")
folder.mkdir(parents=True, exist_ok=True)
ledger_path = folder / "generation-ledger.json"
ledger = json.loads(ledger_path.read_text()) if ledger_path.exists() else {"priorObjectGenerations": 1, "objectLimit": 20, "characterReserve": 20, "entries": []}
kind = sys.argv[1]
client = PixelLabMcp()

if kind == "submit":
    family = sys.argv[2]
    if any(e["family"] == family for e in ledger["entries"]):
        raise RuntimeError("Existing trial preserved; inspect its recorded job, never auto-resubmit")
    paths = {"Bench": "Assets/Art/Environment/Plaza/Props/PlazaBenchBefore.png", "Wall": "Assets/Art/Environment/Plaza/Structures/PlazaStoneWallBefore.png"}
    prompts = {
        "Bench": "Restore and refine this exact bench for a cozy fantasy village plaza. Rich honey-brown wooden slats, elegant dark wrought-iron curved arms and legs, subtle brass details, careful highlights and craftsmanship. Match detailed warm pixel art of a blossom town. Keep frontal top-down camera, silhouette, size, feet and ground contact exactly aligned. Remove decay, dirt, dead leaves and clutter. One isolated complete bench, transparent background. No flowers covering the seat, no floor, no glow.",
        "Wall": "Restore and refine this exact low stone garden wall for a cozy blossom village. Beautiful warm pale-grey masonry, crisp individual stone blocks, thick clean capstones and small square stone end posts. Detailed warm fantasy pixel art, subtle age, carefully crafted rather than ruined. Keep top-down frontal camera, low height, width, silhouette and ground contact aligned. One isolated horizontal wall segment, transparent background. No floor, no fence, no plants, no glow, no neighboring objects."
    }
    image = Image.open(paths[family]).convert("RGBA")
    width, height = (image.width + 3) // 4 * 4, (image.height + 3) // 4 * 4
    padded = Image.new("RGBA", (width, height)); padded.paste(image, (0, height - image.height))
    stream = io.BytesIO(); padded.save(stream, format="PNG")
    before = client.call("get_balance", {})
    (folder / (family + "-balance-before.json")).write_text(json.dumps(before, indent=2))
    balance_text = "\n".join(c.get("text", "") for c in before.get("content", []))
    import re
    match = re.search(r"generations_remaining:\s*(\d+)", balance_text)
    if not match or int(match.group(1)) < 21:
        raise RuntimeError("Cannot confirm character reserve")
    if 1 + sum(max(e.get("reserved", 0), e.get("debit", 0)) for e in ledger["entries"]) >= 20:
        raise RuntimeError("Objects limit exhausted")
    entry = {"id": "OBJ-00" + str(2 + len(ledger["entries"])), "family": family, "source": paths[family], "prompt": prompts[family], "width": width, "height": height, "tool": "edit_image_pixen", "reserved": 1, "debit": 0, "status": "reserved", "balanceBefore": int(match.group(1))}
    ledger["entries"].append(entry); ledger_path.write_text(json.dumps(ledger, indent=2))
    result = client.call("edit_image_pixen", {"description": prompts[family], "image_base64": base64.b64encode(stream.getvalue()).decode(), "width": width, "height": height, "no_background": True, "seed": 271027 + len(ledger["entries"])})
    (folder / (family + "-submit.json")).write_text(json.dumps(result, indent=2))
    reply = "\n".join(c.get("text", "") for c in result.get("content", []))
    job = re.search(r"job_id:\s*([a-f0-9-]+)", reply)
    entry["status"] = "submitted" if job else "inspect-response-before-any-retry"
    if job: entry["job_id"] = job.group(1)
    ledger_path.write_text(json.dumps(ledger, indent=2)); print(reply)
elif kind == "get":
    entry = next(e for e in ledger["entries"] if e["family"] == sys.argv[2])
    result = client.call("get_image", {"job_id": entry["job_id"]})
    images = [c for c in result.get("content", []) if c.get("type") == "image"]
    text = "\n".join(c.get("text", "") for c in result.get("content", []) if c.get("type") == "text")
    if images:
        path = folder / (entry["family"] + "After-trial.png"); path.write_bytes(base64.b64decode(images[0]["data"]))
        entry.update(status="generated-not-integrated", reserved=0, debit=1, preview=str(path)); ledger_path.write_text(json.dumps(ledger, indent=2))
        (folder / (entry["family"] + "-result.txt")).write_text(text)
        print("Native MCP preview saved:", path)
    else:
        print(text)
else:
    raise ValueError("submit or get")
