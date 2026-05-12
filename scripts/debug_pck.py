"""헤더 + 초반 바이트 헥스 덤프 + 끝부분도 확인 (footer일 가능성)."""
from pathlib import Path

PCK = Path(r"C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2\SlayTheSpire2.pck")

with PCK.open("rb") as f:
    head = f.read(256)
    print("HEAD 256 bytes:")
    for i in range(0, 256, 16):
        chunk = head[i:i+16]
        hex_part = " ".join(f"{b:02x}" for b in chunk)
        asc_part = "".join(chr(b) if 32 <= b < 127 else "." for b in chunk)
        print(f"  {i:04x}  {hex_part:<48}  {asc_part}")

    # 끝 부분 (embedded pack footer 가능성)
    f.seek(-512, 2)
    tail = f.read(512)
    print("\nTAIL 512 bytes (last):")
    for i in range(0, 512, 16):
        chunk = tail[i:i+16]
        hex_part = " ".join(f"{b:02x}" for b in chunk)
        asc_part = "".join(chr(b) if 32 <= b < 127 else "." for b in chunk)
        print(f"  {i:04x}  {hex_part:<48}  {asc_part}")

    # data_off=112 위치에 뭐 있는지
    f.seek(100)
    print("\nbytes at offset 100..200:")
    seg = f.read(100)
    for i in range(0, 100, 16):
        chunk = seg[i:i+16]
        hex_part = " ".join(f"{b:02x}" for b in chunk)
        asc_part = "".join(chr(b) if 32 <= b < 127 else "." for b in chunk)
        print(f"  {100+i:04x}  {hex_part:<48}  {asc_part}")
