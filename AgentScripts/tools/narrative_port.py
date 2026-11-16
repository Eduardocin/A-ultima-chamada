"""Import selected files from the fixed narrative revision, without checkout or network."""
import hashlib
import json
from pathlib import Path
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[2]
SOURCE = "5cdc0b7a332f7044798100a7617eb6fe6afd3c49"
EVIDENCE = ROOT / "docs/evidence/aurora-narrative-integration"
WORK = ROOT / ".superpowers/sdd/2026-10-28-aurora-narrative-integration"

def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT)

def port(path, replace=False):
    data = git("show", f"{SOURCE}:{path}")
    if data.startswith(b"version https://git-lfs.github.com/spec/v1"):
        oid = next(line.split(b":", 1)[1].decode() for line in data.splitlines() if line.startswith(b"oid sha256:"))
        common = Path(git("rev-parse", "--git-common-dir").decode().strip())
        if not common.is_absolute():
            common = ROOT / common
        blob = common / "lfs/objects" / oid[:2] / oid[2:4] / oid
        data = blob.read_bytes()
        assert hashlib.sha256(data).hexdigest() == oid, path
    dest = ROOT / path
    dest.parent.mkdir(parents=True, exist_ok=True)
    if dest.exists() and dest.read_bytes() != data:
        if not replace:
            raise RuntimeError(f"Refusing to replace existing file: {path}")
        saved = WORK / "before" / path
        if not saved.exists():
            saved.parent.mkdir(parents=True, exist_ok=True)
            saved.write_bytes(dest.read_bytes())
    dest.write_bytes(data)
    return {"path": path, "source": SOURCE, "sha256": hashlib.sha256(data).hexdigest()}

def groups(folder, names):
    return [f"{folder}/{name}.cs" for name in names.split()]

def main(stage):
    WORK.mkdir(parents=True, exist_ok=True)
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    files = []
    if stage == "dialogue":
        files += groups("Assets/Scripts/Dialogue", "DialogueData DialogueController")
        files += groups("Assets/Scripts/Interaction", "IInteractable PlayerInteraction InspectableObject")
        files += groups("Assets/Scripts/UI", "DialogueView InteractionPromptView")
        files += groups("Assets/Scripts/NPC", "NpcInteractable")
        files += groups("Assets/Tests/EditMode", "DialogueControllerTests")
        files += groups("Assets/Tests/PlayMode", "PlayerInteractionTests DialogueInputRoutingTests DialoguePresentationTests InteractionPresentationTests InteractionTestTarget")
    elif stage == "investigation":
        files += groups("Assets/Scripts/Investigation", "ClueData MemoryData InvestigationState ClueInteractable InvestigationNpc InvestigationHudView InvestigationObjective NotificationQueue NotificationView MemoryGate")
        files += groups("Assets/Tests/EditMode", "InvestigationStateTests")
        files += [p for p in git("ls-tree", "-r", "--name-only", SOURCE, "--", "Assets/ScriptableObjects/Investigation").decode().splitlines() if p.endswith(".asset")]
        files += ["Assets/Art/Characters/Caio.png", "Assets/Art/Items/Carta_Normal.png", "Assets/Art/Items/Foto_Normal.png"]
    else:
        raise RuntimeError(stage)
    results = []
    for path in files:
        results.append(port(path))
        results.append(port(path + ".meta"))
    if stage == "dialogue":
        results.append(port("Assets/Scripts/Player/FoundationInputRouter.cs", replace=True))
        for path in ["Assets/Scripts/UltimaChamada.Runtime.asmdef", "Assets/Tests/PlayMode/UltimaChamada.PlayMode.Tests.asmdef"]:
            target = ROOT / path
            saved = WORK / "before" / path
            if not saved.exists():
                saved.parent.mkdir(parents=True, exist_ok=True)
                saved.write_bytes(target.read_bytes())
            asm = json.loads(target.read_text(encoding="utf-8-sig"))
            for ref in ["Unity.TextMeshPro", "Unity.ugui"]:
                if ref not in asm["references"]:
                    asm["references"].append(ref)
            target.write_text(json.dumps(asm, indent=4) + "\n", encoding="utf-8")
    (EVIDENCE / f"{stage}-import-manifest.json").write_text(json.dumps(results, indent=2), encoding="utf-8")
    print(json.dumps({"stage": stage, "files": len(results)}))

if __name__ == "__main__":
    main(sys.argv[1])
