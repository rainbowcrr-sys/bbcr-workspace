#!/usr/bin/env python3
"""Cloudflare 侧一次性配置：验令牌、选 zone、建 Tunnel、配 ingress、绑 Worker 路由、写 DNS。
不打印任何令牌；诊断写 ci-logs/cf-probe.txt，关键值写 GITHUB_ENV。
"""
import os, sys, json, urllib.request, urllib.error, subprocess, pathlib

CF = os.environ["CF_API_TOKEN"]
PP = os.environ.get("PUSH_PAT", "")
REPO = "rainbowcrr-sys/bbcr-workspace"
BASE = "https://api.cloudflare.com/client/v4"
OUT = pathlib.Path("ci-logs/cf-probe.txt")
OUT.parent.mkdir(exist_ok=True)
lines = []


def log(*a):
    s = " ".join(str(x) for x in a)
    print(s, flush=True)
    lines.append(s)


def api(method, path, data=None, extra=None):
    h = {"Authorization": "Bearer " + CF, "Content-Type": "application/json",
         "User-Agent": "bbcr-cf-setup"}
    if extra:
        h.update(extra)
    body = json.dumps(data).encode() if data is not None else None
    r = urllib.request.Request(BASE + path, data=body, headers=h, method=method)
    try:
        return json.load(urllib.request.urlopen(r, timeout=45))
    except urllib.error.HTTPError as e:
        try:
            return json.load(e)
        except Exception:
            return {"success": False, "errors": [{"message": "HTTP %s" % e.code}]}
    except Exception as e:
        return {"success": False, "errors": [{"message": str(e)}]}


def errs(d):
    return [e.get("message") for e in d.get("errors", [])]


def gh(*args, stdin=None):
    env = dict(os.environ, GH_TOKEN=PP)
    return subprocess.run(["gh", *args], input=stdin, text=True,
                          capture_output=True, env=env)


def main():
    log("===== token verify =====")
    v = api("GET", "/user/tokens/verify")
    r = v.get("result") or {}
    log("success=", v.get("success"), "status=", r.get("status"), "errors=", errs(v))
    for p in r.get("policies", [])[:5]:
        log("  policy:", p.get("id"), "effect=", p.get("effect"),
            "resources=", str(p.get("resources"))[:120])

    log("===== accounts =====")
    a = api("GET", "/accounts?per_page=20")
    accounts = a.get("result", [])
    log("success=", a.get("success"), "errors=", errs(a))
    for x in accounts:
        log("  account", x["id"], x["name"])
    account_id = accounts[0]["id"] if accounts else ""

    log("===== zones =====")
    z = api("GET", "/zones?per_page=50")
    zones = z.get("result", [])
    log("success=", z.get("success"), "errors=", errs(z))
    for x in zones:
        log("  zone", x["name"], x["id"], x.get("status"))

    zone = None
    for want in ("rainbowcrrsys.de5.net", "de5.net"):
        for x in zones:
            if x["name"] == want:
                zone = x
                break
        if zone:
            break

    env = {"ACCOUNT_ID": account_id, "ZONE_ID": zone["id"] if zone else "",
           "ZONE_NAME": zone["name"] if zone else "", "TUNNEL_ID": "", "BLOCKED": ""}
    if not zone:
        env["BLOCKED"] = "1"
        log("!! 账号里没有 rainbowcrrsys.de5.net / de5.net 的 zone")
        log("   该域名若由第三方免费子域服务托管，CF 无法为其建 DNS / Worker 路由 / Tunnel 主机名")
    else:
        log("选用 zone:", zone["name"], zone["id"])

    if not env["BLOCKED"]:
        Z = zone["id"]
        log("===== 建 Cloudflare Tunnel =====")
        t = api("POST", "/accounts/%s/cfd_tunnel" % account_id,
                {"name": "bbcr-windows-actions", "config_src": "cloudflare"})
        tr = t.get("result") or {}
        tid, ttoken = tr.get("id", ""), tr.get("token", "")
        log("success=", t.get("success"), "id=", tid, "errors=", errs(t))
        env["TUNNEL_ID"] = tid
        if not tid:
            env["BLOCKED"] = "1"

        if tid:
            log("===== 配 tunnel ingress =====")
            cfg = {"config": {"ingress": [
                {"hostname": "windows-actions.rainbowcrrsys.de5.net",
                 "service": "http://localhost:6080"},
                {"service": "http_status:404"}]}}
            i = api("PUT", "/accounts/%s/cfd_tunnel/%s/configurations" % (account_id, tid), cfg)
            log("success=", i.get("success"), "errors=", errs(i))

            log("===== 绑 Worker 路由 =====")
            ro = api("POST", "/zones/%s/workers/routes" % Z,
                     {"pattern": "rainbowcrrsys.de5.net/windows-actions/*",
                      "script": "bbcr-windows-actions-proxy"})
            log("success=", ro.get("success"), "errors=", errs(ro))

            log("===== DNS CNAME -> 隧道 =====")
            FQDN = "windows-actions.rainbowcrrsys.de5.net"
            old = api("GET", "/zones/%s/dns_records?name=%s" % (Z, FQDN))
            recs = old.get("result", [])
            payload = {"type": "CNAME", "name": FQDN,
                       "content": tid + ".cfargotunnel.com", "proxied": True, "ttl": 1}
            if recs:
                d = api("PUT", "/zones/%s/dns_records/%s" % (Z, recs[0]["id"]), payload)
                log("更新已有记录", recs[0]["id"])
            else:
                d = api("POST", "/zones/%s/dns_records" % Z, payload)
            log("success=", d.get("success"), "errors=", errs(d))

            if ttoken and PP:
                p = gh("secret", "set", "TUNNEL_TOKEN", "--repo", REPO, stdin=ttoken)
                log("TUNNEL_TOKEN 写 Secret:", "ok" if p.returncode == 0 else p.stderr[:120])

    OUT.write_text("\n".join(lines), encoding="utf-8")
    with open(os.environ["GITHUB_ENV"], "a", encoding="utf-8") as f:
        for k, v in env.items():
            f.write("%s=%s\n" % (k, v))
    return 0


if __name__ == "__main__":
    sys.exit(main())
