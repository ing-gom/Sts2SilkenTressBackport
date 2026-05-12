"""
Godot 4.5.1 PCK v3 writer — silken_tress 자원만 패키징해 mod pck 생성.

베타에서 추출한 텍스처(.ctex) + 임포트 메타(.import) 6개를 하나의 .pck 로 묶음.
stable Godot 4.5.1 에서 ProjectSettings.LoadResourcePack(pck_path) 로 마운트되면
ResourceLoader.load("res://images/relics/beta/silken_tress.png") 가 동작.

Layout (v3, flags=0x2 PACK_REL_FILEBASE — 게임 PCK 와 동일 포맷):
  HEADER (112 bytes)
    0x00 magic        "GDPC"
    0x04 pack_ver     u32 = 3
    0x08 godot_major  u32 = 4
    0x0c godot_minor  u32 = 5
    0x10 godot_patch  u32 = 1
    0x14 pack_flags   u32 = 2 (PACK_REL_FILEBASE)
    0x18 file_base    u64 = 112 (data section 시작 위치)
    0x20 dir_offset   u64 = (마지막 파일 데이터 다음의 디렉토리 시작 절대 오프셋)
    0x28..0x6f        reserved zero (72 bytes)
  DATA section (file_base = 112 부터)
    각 파일 데이터, 8-byte align padding
  DIRECTORY section (dir_offset 부터)
    u32 file_count
    foreach file:
      u32 path_len (4-byte aligned)
      bytes path (path_len, NUL 패딩으로 4-byte align)
      u64 offset_rel (file_base 기준 상대 오프셋)
      u64 size
      16B md5 (zeros 도 stable Godot 가 허용)
      u32 flags = 0
"""
import struct
from pathlib import Path

EXTRACTED = Path(r"C:\Users\kl95\sts2-card-advisor-dev\Sts2SilkenTressBackport\extracted")
OUT_PCK   = Path(r"C:\Users\kl95\sts2-card-advisor-dev\Sts2SilkenTressBackport\Sts2SilkenTressBackport.pck")

# (extracted-rel-path, pck-internal-path)
FILES = [
    (".godot/imported/silken_tress.png-c0bbb462cd3c84fd6cb47c73befaa272.ctex",
     ".godot/imported/silken_tress.png-c0bbb462cd3c84fd6cb47c73befaa272.ctex"),
    (".godot/imported/silken_tress_small.png-a8ed4582e69e0fc5ac52bf7e68348b2c.ctex",
     ".godot/imported/silken_tress_small.png-a8ed4582e69e0fc5ac52bf7e68348b2c.ctex"),
    (".godot/imported/silken_tress_small_stroke.png-fbb0765350cd3f3b339d6d974c48b616.ctex",
     ".godot/imported/silken_tress_small_stroke.png-fbb0765350cd3f3b339d6d974c48b616.ctex"),
    ("images/relics/beta/silken_tress.png.import",
     "images/relics/beta/silken_tress.png.import"),
    ("images/relics/beta/silken_tress_small.png.import",
     "images/relics/beta/silken_tress_small.png.import"),
    ("images/relics/beta/silken_tress_small_stroke.png.import",
     "images/relics/beta/silken_tress_small_stroke.png.import"),
]

HEADER_SIZE = 112  # file_base 값과 동일

def pad8(n: int) -> int:
    return (n + 7) & ~7

def pad4(n: int) -> int:
    return (n + 3) & ~3

def main():
    # 1) 데이터 로드 + 오프셋 계산
    entries = []
    cursor = 0  # file_base 기준 상대 cursor
    for ex_path, pck_path in FILES:
        full = EXTRACTED / ex_path
        data = full.read_bytes()
        entries.append({"path": pck_path, "data": data, "off_rel": cursor, "size": len(data)})
        cursor = pad8(cursor + len(data))

    data_section_size = cursor
    dir_offset = HEADER_SIZE + data_section_size

    # 2) write
    with OUT_PCK.open("wb") as f:
        # HEADER
        f.write(b"GDPC")
        f.write(struct.pack("<I", 3))           # pack_ver
        f.write(struct.pack("<III", 4, 5, 1))    # godot major.minor.patch
        f.write(struct.pack("<I", 2))            # flags = PACK_REL_FILEBASE
        f.write(struct.pack("<Q", HEADER_SIZE))  # file_base
        f.write(struct.pack("<Q", dir_offset))   # dir_offset
        f.write(b"\x00" * (HEADER_SIZE - f.tell()))  # reserved → header 끝까지 zero

        assert f.tell() == HEADER_SIZE, f"header size {f.tell()} != {HEADER_SIZE}"

        # DATA
        for e in entries:
            assert f.tell() - HEADER_SIZE == e["off_rel"], (
                f"data offset mismatch: got {f.tell() - HEADER_SIZE} expected {e['off_rel']}")
            f.write(e["data"])
            # pad to 8-aligned for next entry
            cur = f.tell() - HEADER_SIZE
            pad = pad8(cur) - cur
            if pad:
                f.write(b"\x00" * pad)

        assert f.tell() == dir_offset, f"dir offset mismatch: got {f.tell()} expected {dir_offset}"

        # DIRECTORY
        f.write(struct.pack("<I", len(entries)))
        for e in entries:
            path_b = e["path"].encode("utf-8")
            path_b_padded = path_b + b"\x00" * (pad4(len(path_b)) - len(path_b))
            f.write(struct.pack("<I", len(path_b_padded)))
            f.write(path_b_padded)
            f.write(struct.pack("<QQ", e["off_rel"], e["size"]))
            f.write(b"\x00" * 16)               # md5 (zero — Godot allows)
            f.write(struct.pack("<I", 0))        # flags

    print(f"wrote {OUT_PCK} ({OUT_PCK.stat().st_size} bytes)")
    print(f"  {len(entries)} entries:")
    for e in entries:
        print(f"    {e['path']}  off_rel={e['off_rel']} size={e['size']}")
    print(f"  dir_offset={dir_offset}")

if __name__ == "__main__":
    main()
