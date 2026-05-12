"""
Godot 4.5 PCK v3 추출기 — silken_tress 자원만 골라서 dump.

V3 헤더 layout (실측):
  0x00 magic        b"GDPC" (4)
  0x04 pack_ver     u32 LE (3)
  0x08 godot_major  u32 LE
  0x0c godot_minor  u32 LE
  0x10 godot_patch  u32 LE
  0x14 pack_flags   u32 LE (=2 → PACK_REL_FILEBASE)
  0x18 file_base    u64 LE (=112, 데이터 영역 시작)
  0x20 dir_offset   u64 LE (디렉토리 인덱스가 시작되는 파일 절대 오프셋)  ← v3 신규
  0x28 reserved     u32 * (n)

디렉토리 엔트리 layout (실측 from tail 덤프):
  u32 path_len, bytes path[path_len], u64 offset_rel, u64 size, 16B md5, u32 flags
"""
import struct
from pathlib import Path

PCK = Path(r"C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck")
OUT = Path(r"C:\Users\kl95\sts2-card-advisor-dev\Sts2SilkenTressBackport\extracted")
NEEDLES = [
    "localization/eng/enchantments.json",
    "localization/kor/enchantments.json",
    "localization/eng/relics.json",
    "localization/kor/relics.json",
    "localization/eng/events.json",
    "localization/kor/events.json",
    "localization/eng/card_keywords.json",
    "localization/kor/card_keywords.json",
]

def main():
    OUT.mkdir(parents=True, exist_ok=True)
    with PCK.open("rb") as f:
        magic = f.read(4)
        assert magic == b"GDPC", f"bad magic {magic!r}"
        pack_ver = struct.unpack("<I", f.read(4))[0]
        gver = struct.unpack("<III", f.read(12))
        pack_flags = struct.unpack("<I", f.read(4))[0]
        file_base = struct.unpack("<Q", f.read(8))[0]
        dir_offset = struct.unpack("<Q", f.read(8))[0]
        print(f"PCK v{pack_ver} Godot {gver[0]}.{gver[1]}.{gver[2]} "
              f"flags={pack_flags:#x} file_base={file_base} dir_offset={dir_offset}")

        # 디렉토리로 점프
        f.seek(dir_offset)
        file_count = struct.unpack("<I", f.read(4))[0]
        print(f"  file_count={file_count}")

        matches = []
        all_paths_sample = []
        for i in range(file_count):
            path_len = struct.unpack("<I", f.read(4))[0]
            path_bytes = f.read(path_len)
            path = path_bytes.rstrip(b"\x00").decode("utf-8", "replace")
            off = struct.unpack("<Q", f.read(8))[0]
            size = struct.unpack("<Q", f.read(8))[0]
            md5 = f.read(16)
            flags = struct.unpack("<I", f.read(4))[0]
            if i < 3:
                all_paths_sample.append((path, off, size))
            low = path.lower()
            if any(n in low for n in NEEDLES):
                matches.append((path, off, size, flags))

        print(f"  sample first 3 entries: {all_paths_sample}")
        print(f"\nfound {len(matches)} matches:")
        for p, o, s, fl in matches[:60]:
            print(f"  {p}  off_rel={o} size={s} flags={fl:#x}")
        if len(matches) > 60:
            print(f"  ... and {len(matches) - 60} more")

        # 추출
        n = 0
        for p, o_rel, s, _fl in matches:
            actual_off = file_base + o_rel if pack_flags & 0x2 else o_rel
            f.seek(actual_off)
            data = f.read(s)
            rel = p.replace("res://", "").replace(":", "_")
            outp = OUT / rel
            outp.parent.mkdir(parents=True, exist_ok=True)
            outp.write_bytes(data)
            n += 1
        print(f"\nextracted {n} files to {OUT}")

if __name__ == "__main__":
    main()
