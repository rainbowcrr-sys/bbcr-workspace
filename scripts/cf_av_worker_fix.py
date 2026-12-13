#!/usr/bin/env python3
"""CF 侧一次做完：av 隧道主规则直达 6081（去掉 path 规则），Worker 提供单页 AV。
不碰任何 VM、不碰 windows-actions 原入口。
"""
import os, json, urllib.request, urllib.error
CF=os.environ['CF_API_TOKEN']; ACC='760487cc3d80a69a4b553b280df17f8b'
ZONE='a982eb1e2711eac5e01dbad248abaf9e'; HOST='av-actions.rainbowcrrsys.de5.net'
BASE='https://api.cloudflare.com/client/v4'
H={'Authorization':'Bearer '+CF,'User-Agent':'bbcr-av-final'}
def api(method,path,data=None,ctype='application/json',raw=False):
    h=dict(H); h['Content-Type']=ctype
    body=(data if raw else (json.dumps(data).encode() if data is not None else None))
    r=urllib.request.Request(BASE+path,data=body,headers=h,method=method)
    try:
        o=urllib.request.urlopen(r,timeout=60)
        t=o.read()
        try: return json.loads(t)
        except Exception: return {'success':True,'raw':t[:300]}
    except urllib.error.HTTPError as e:
        t=e.read()
        try: return json.loads(t)
        except Exception: return {'success':False,'errors':[{'message':'HTTP %d %s'%(e.code,t[:200])}]}
    except Exception as e: return {'success':False,'errors':[{'message':str(e)}]}
def errs(d): return [x.get('message') for x in d.get('errors',[])]

t=api('GET','/accounts/%s/cfd_tunnel?name=bbcr-windows-av&is_deleted=false'%ACC)
tid=t['result'][0]['id']; print('TID',tid)
# 主规则直达 6081，无 path；cloudflared 对 WS 升级天然支持
cfg={'config':{'ingress':[{'hostname':HOST,'service':'http://127.0.0.1:6081'},{'service':'http_status:404'}]}}
o=api('PUT','/accounts/%s/cfd_tunnel/%s/configurations'%(ACC,tid),cfg)
print('ingress',o.get('success'),errs(o))

# Worker：/av.html 与 / 返回单页；其余原样回源（含 WebSocket 升级）
HTML=open(os.path.join(os.path.dirname(__file__),'av_worker.html'),encoding='utf-8').read()
o=api('PUT','/accounts/%s/workers/scripts/bbcr-av-page'%ACC,HTML.encode(),'application/javascript+module',raw=True)
print('worker upload',o.get('success'),errs(o),str(o.get('raw',''))[:120])
o=api('GET','/zones/%s/workers/routes'%ZONE)
print('routes before',[(r.get('pattern'),r.get('script')) for r in (o.get('result') or [])])
pat=HOST+'/*'
o=api('POST','/zones/%s/workers/routes'%ZONE,{'pattern':pat,'script':'bbcr-av-page'})
print('route bind',o.get('success'),errs(o))
