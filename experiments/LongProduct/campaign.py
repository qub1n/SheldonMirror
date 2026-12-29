'''Resume the long-product search on Windows, then verify and report.'''
import csv
import ctypes
from datetime import datetime
import msvcrt
import os
from pathlib import Path
import subprocess
import sys
import time

here = Path(__file__).resolve().parent
root = here.parents[1]
os.chdir(root)
out = root / "build/long1000"
out.mkdir(exist_ok=True, parents=True)
guard = (out / "campaign.lock").open("a+b")
msvcrt.locking(guard.fileno(), msvcrt.LK_NBLCK, 1)
if not ctypes.windll.kernel32.SetPriorityClass(ctypes.c_void_p(-1), 64):
    raise OSError("Idle priority failed")
exe = out / "bin/LongProduct.exe"
pc = root / "build/pc/primecount.exe"
target = 1000
step = 2_000_000_000

def run(*cmd):
    subprocess.run(cmd, check=True, creationflags=subprocess.CREATE_NO_WINDOW |
                   subprocess.IDLE_PRIORITY_CLASS)

def status(text):
    line = f"{datetime.now():%Y-%m-%d %H:%M:%S}  {text}"
    print(line, flush=True)
    tmp = out / "status.tmp"
    tmp.write_text(line + "\n", encoding="utf-8")
    tmp.replace(out / "status.txt")

def read(path):
    with path.open() as f:
        return [tuple(map(int, row[:6])) for row in csv.reader(f) if row[0] != "base"]

def campaign():
    rows = read(root / "data/long-product.csv")
    lo = 10**10
    if len(rows) != 183 or any(r[2] >= lo for r in rows):
        raise ValueError("Unexpected baseline")
    while len(rows) < target:
        hi = lo + step
        block = out / f"{lo}-{hi}.csv"
        tmp = block.with_suffix(".partial")
        if not block.exists():
            status(f"{len(rows)}/{target} | p in [{lo}, {hi}) | PID {os.getpid()}")
            run(exe, str(lo), str(hi), "6", pc, tmp)
            tmp.replace(block)
        batch = read(block)
        if any(len(r) != 6 or not lo <= r[2] < hi for r in batch):
            raise ValueError(block)
        rows.extend(batch)
        if len(set(rows)) != len(rows):
            raise ValueError("Duplicate")
        lo = hi
    status(f"{len(rows)}/{target} | verifying p < {lo}")
    with (out / "raw.csv").open("w", newline="") as f:
        csv.writer(f).writerows(rows)
    checked = out / "verified.csv"
    run(sys.executable, here / "check.py", out / "raw.csv", pc, out / "verify.tmp")
    (out / "verify.tmp").replace(checked)
    from report import report
    report(checked, lo, target)
    status(f"DONE | {len(rows)} | p < {lo} | report.md")

for attempt in range(4):
    try:
        campaign()
        break
    except Exception as exc:
        status(f"ERROR {exc!r}")
        if attempt == 3:
            raise
        time.sleep(30)
