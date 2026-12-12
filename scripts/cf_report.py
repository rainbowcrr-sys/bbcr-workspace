#!/usr/bin/env python3
"""读取探测阶段落下的 json，输出人能看的摘要。"""
import json, pathlib


def load(p):
    f = pathlib.Path(p)
    if not f.exists():
        return {}
    try:
        return json.loads(f.read_text(encoding="utf-8", errors="ignore"))
    except Exception:
        return {}


def main():
    d = load("/tmp/conn.json")
    print("tunnel success=", d.get("success"))
    r = d.get("result") or []
    print("connectors=", len(r) if isinstance(r, list) else str(r)[:200])
    if isinstance(r, list):
        for c in r[:5]:
            print("  ", c.get("id"), "pending_reconnect=", c.get("is_pending_reconnect"),
                  "origin_ip=", c.get("origin_ip"), "colo=", c.get("colo_name"))
    print("tunnel errors=", [e.get("message") for e in d.get("errors", [])])

    d = load("/tmp/dns.json")
    print("dns records:")
    for x in d.get("result", []):
        print("  ", x["type"], x["name"], x["content"], "proxied=", x.get("proxied"))
    print("dns errors=", [e.get("message") for e in d.get("errors", [])])

    d = load("/tmp/routes.json")
    print("worker routes:")
    for x in d.get("result", []):
        print("  ", x.get("pattern"), "->", x.get("script"))
    print("routes errors=", [e.get("message") for e in d.get("errors", [])])


if __name__ == "__main__":
    main()
