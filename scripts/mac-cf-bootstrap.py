#!/usr/bin/env python3
"""建 macOS 专用 Cloudflare Tunnel + DNS，并把 token 写进仓库 Secret。不打印任何令牌。"""
import os, json, urllib.request, urllib.error, subprocess, pathlib
CF = os.environ["CF_API_TOKEN"]
PP = os.environ.get("GH_TOKEN", "")
REPO = "rainbowcrr-sys/bbcr-workspace"
BASE = "https://api.cloudflare.com/client/v4"
OUT = pathlib.Path("ci-logs/macos-cf.txt")
OUT.parent.mkdir(exist_ok=True)
lines = []
def log(*a):
    s = " ".join(str(x) for x in a); print(s, flush=True); lines.append(s)
def api(method, path, data=None):
    h = {"Authorization": "Bearer " + CF, "Content-Type": "application/json", "User-Agent": "bbcr-mac-cf"}
    r = urllib.request.Request(BASE + path, data=json.dumps(data).encode() if data is not None else None, headers=h, method=method)
    try: return json.load(urllib.request.urlopen(r, timeout=45))
    except urllib.error.HTTPError as e:
        try: return json.load(e)
        except Exception: return {"success": False, "errors": [{"message": "HTTP %s" % e.code}]}
    except Exception as e: return {"success": False, "errors": [{"message": str(e)}]}
def errs(d): return [e.get("message") for e in d.get("errors", [])]

a = api("GET", "/accounts?per_page=20")
accounts = a.get("result", [])
log("accounts", a.get("success"), errs(a))
acc = accounts[0]["id"] if accounts else ""
z = api("GET", "/zones?per_page=50")
zones = z.get("result", [])
zone = next((x for x in zones if x["name"] == "rainbowcrrsys.de5.net"), None)
log("zones", z.get("success"), "选中", zone["name"] if zone else "NONE")
if not acc or not zone:
    log("BLOCKED: 无 account / zone"); OUT.write_text("\n".join(lines), encoding="utf-8"); raise SystemExit(1)

FQDN = "macos-actions.rainbowcrrsys.de5.net"
log("===== 建独立 macOS 隧道（不与 Windows 的 connector 混流）=====")
t = api("POST", "/accounts/%s/cfd_tunnel" % acc, {"name": "bbcr-macos-actions", "config_src": "cloudflare"})
tr = t.get("result") or {}
tid, tok = tr.get("id", ""), tr.get("token", "")
log("create", t.get("success"), "id", tid, errs(t))
if not tid:
    OUT.write_text("\n".join(lines), encoding="utf-8"); raise SystemExit(1)

cfg = {"config": {"ingress": [{"hostname": FQDN, "service": "http://localhost:6080"},
                             {"service": "http_status:404"}]}}
i = api("PUT", "/accounts/%s/cfd_tunnel/%s/configurations" % (acc, tid), cfg)
log("ingress", i.get("success"), errs(i))

old = api("GET", "/zones/%s/dns_records?name=%s" % (zone["id"], FQDN))
recs = old.get("result", [])
payload = {"type": "CNAME", "name": FQDN, "content": tid + ".cfargotunnel.com", "proxied": True, "ttl": 1}
if recs: d = api("PUT", "/zones/%s/dns_records/%s" % (zone["id"], recs[0]["id"]), payload)
else: d = api("POST", "/zones/%s/dns_records" % zone["id"], payload)
log("dns", d.get("success"), errs(d), "->", payload["content"])

if tok and PP:
    p = subprocess.run(["gh", "secret", "set", "TUNNEL_TOKEN_MACOS", "--repo", REPO],
                       input=tok, text=True, capture_output=True, env=dict(os.environ, GH_TOKEN=PP))
    log("secret TUNNEL_TOKEN_MACOS", "ok" if p.returncode == 0 else p.stderr[:160])
log("DONE")
OUT.write_text("\n".join(lines), encoding="utf-8")
