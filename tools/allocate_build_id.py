#!/usr/bin/env python3
"""Allocate the next Termsy Build ID (YYMMDDNNN) and persist it before compilation."""
import datetime
import json
import os
import sys
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
STATE = ROOT / "build-state.json"
LOCK = ROOT / ".build-state.lock"


def acquire_lock(handle):
    if os.name == "nt":
        import msvcrt
        handle.seek(0)
        msvcrt.locking(handle.fileno(), msvcrt.LK_LOCK, 1)
    else:
        import fcntl
        fcntl.flock(handle, fcntl.LOCK_EX)


def release_lock(handle):
    if os.name == "nt":
        import msvcrt
        handle.seek(0)
        msvcrt.locking(handle.fileno(), msvcrt.LK_UNLCK, 1)
    else:
        import fcntl
        fcntl.flock(handle, fcntl.LOCK_UN)


def main():
    if not STATE.exists():
        raise SystemExit("build-state.json is missing; investigate before allocating a Build ID.")
    with open(LOCK, "a+", encoding="utf-8") as lock:
        acquire_lock(lock)
        try:
            data = json.loads(STATE.read_text(encoding="utf-8"))
            if data.get("schema") != 1 or not isinstance(data.get("date"), str) or not isinstance(data.get("lastSequence"), int):
                raise SystemExit("build-state.json is malformed; refusing to reset it.")
            if data["lastSequence"] < 0 or data["lastSequence"] > 999:
                raise SystemExit("build-state.json has an invalid sequence; investigate first.")
            today = datetime.date.today()
            date_text = today.strftime("%Y-%m-%d")
            sequence = 1 if data["date"] != date_text else data["lastSequence"] + 1
            if sequence > 999:
                raise SystemExit("Daily Build ID sequence reached 999; ask the owner before changing the format.")
            build_id = today.strftime("%y%m%d") + f"{sequence:03d}"
            updated = {"schema": 1, "date": date_text, "lastSequence": sequence, "lastBuildId": build_id}
            fd, temp_name = tempfile.mkstemp(prefix=".build-state.", suffix=".tmp", dir=ROOT)
            try:
                with os.fdopen(fd, "w", encoding="utf-8", newline="\n") as temp:
                    json.dump(updated, temp, ensure_ascii=False, indent=2)
                    temp.write("\n")
                    temp.flush()
                    os.fsync(temp.fileno())
                os.replace(temp_name, STATE)
            finally:
                if os.path.exists(temp_name):
                    os.unlink(temp_name)
            print(build_id)
        finally:
            release_lock(lock)


if __name__ == "__main__":
    try:
        main()
    except SystemExit:
        raise
    except Exception as exc:
        print(f"Build ID allocation failed: {exc}", file=sys.stderr)
        raise SystemExit(1)
