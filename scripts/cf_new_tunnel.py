#!/usr/bin/env python3
"""建第二条独立隧道 + av-actions 域名，供带声音的新 VM 使用；不动现有隧道/VM。"""
import os, json, urllib.request, urllib.error, subprocess

CF = os.environ['CF_API_TOKEN']; PP = os.environ.get('PUSH_PAT','')
ACC = '760487cc3d80a69a4b553b280df17f8b'
ZONE = 'a982eb1e2711eac5e01dbad248abaf9e'
BASE = 'https://api.cloudflare.com/client/v4'
HOST = 'av-actions.rainbowcrrsys.de5.net'

def api(method, path, data=None):
    h = {'Authorization':'Bearer '+CF,'Content-Type':'application/json','User-Agent':'bbcr-av-tunnel'}
    req = urllib.request.Request(BASE+path, data=json.dumps(data).encode() if data is not None else None,
                                 headers=h, method=method)
    try: return json.load(urllib.request.urlopen(req, timeout=45))
    except urllib.error.HTTPError as e:
        try: return json.load(e)
        except Exception: return {'success':False,'errors':[{'message':'HTTP %s'%e.code}]}
    except Exception as e: return {'success':False,'errors':[{'message':str(e)}]}

def errs(d): return [x.get('message') for x in d.get('errors',[])]

# 复用同名隧道（幂等）
t = api('GET', '/accounts/%s/cfd_tunnel?name=bbcr-windows-av&is_deleted=false'%ACC)
res = t.get('result') or []
if res:
    tid = res[0]['id']; tok = ''
    print('复用已有隧道', tid)
else:
    c = api('POST','/accounts/%s/cfd_tunnel'%ACC,{'name':'bbcr-windows-av','config_src':'cloudflare'})
    r = c.get('result') or {}; tid, tok = r.get('id',''), r.get('token','')
    print('建隧道', tid, 'success=', c.get('success'), 'errors=', errs(c))

if tid:
    cfg = {'config':{'ingress':[
        {'hostname':HOST,'path':'^/audio/?$','service':'http://localhost:6081'},
        {'hostname':HOST,'service':'http://localhost:6080'},
        {'service':'http_status:404'}]}}
    i = api('PUT','/accounts/%s/cfd_tunnel/%s/configurations'%(ACC,tid),cfg)
    print('ingress', i.get('success'), errs(i))
    old = api('GET','/zones/%s/dns_records?name=%s'%(ZONE,HOST))
    recs = old.get('result') or []
    p = {'type':'CNAME','name':HOST,'content':tid+'.cfargotunnel.com','proxied':True,'ttl':1}
    d = api('PUT','/zones/%s/dns_records/%s'%(ZONE,recs[0]['id']),p) if recs else api('POST','/zones/%s/dns_records'%ZONE,p)
    print('DNS', d.get('success'), errs(d))
    if tok and PP:
        env = dict(os.environ, GH_TOKEN=PP)
        q = subprocess.run(['gh','secret','set','TUNNEL_TOKEN_AV','--repo','rainbowcrr-sys/bbcr-workspace'],
                           input=tok, text=True, capture_output=True, env=env)
        print('TUNNEL_TOKEN_AV 写入 Secret:', 'ok' if q.returncode==0 else q.stderr[:200])
    elif not tok:
        print('隧道已存在，Secret 沿用上次写入的 TUNNEL_TOKEN_AV')
