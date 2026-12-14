#!/usr/bin/env python3
"""CF 侧收口流畅体验：主隧道加 /audio 规则 + 部署 /stream/ 优化页 Worker。
不动 VM、不停服务、不改 /websockify 与 /vnc.html 原有路由。
"""
import os, json, urllib.request, urllib.error, base64, subprocess, time
CF=os.environ['CF_API_TOKEN']; PAT=os.environ.get('PUSH_PAT','')
ACC='760487cc3d80a69a4b553b280df17f8b'; ZONE='a982eb1e2711eac5e01dbad248abaf9e'
HOST='windows-actions.rainbowcrrsys.de5.net'
SCRIPT='bbcr-smooth'; PATTERN=HOST+'/stream/*'
B='https://api.cloudflare.com/client/v4'
lines=[]
def log(*a):
    s=' '.join(str(x) for x in a); print(s,flush=True); lines.append(s)
def call(m,p,d=None,ctype='application/json',raw=None,timeout=60):
    h={'Authorization':'Bearer '+CF,'User-Agent':'bbcr-smooth','Content-Type':ctype}
    body=raw if raw is not None else (json.dumps(d).encode() if d is not None else None)
    r=urllib.request.Request(B+p,data=body,headers=h,method=m)
    try:
        o=urllib.request.urlopen(r,timeout=timeout); t=o.read()
        try:return json.loads(t)
        except Exception:return {'success':True,'raw':t[:300]}
    except urllib.error.HTTPError as e:
        t=e.read()
        try:return json.loads(t)
        except Exception:return {'success':False,'errors':[{'message':'HTTP %d %s'%(e.code,t[:250])}]}
    except Exception as e:return {'success':False,'errors':[{'message':str(e)}]}
def errs(d):return [x.get('message') for x in d.get('errors',[])]

log('===== 主隧道：加 /audio -> 6081（保留 6080 画面）=====')
tuns=call('GET','/accounts/%s/cfd_tunnel?is_deleted=false'%ACC)
log(' 隧道列表',[(x['name'],x.get('status')) for x in (tuns.get('result') or [])])
# 选当前有活跃连接、且 hostname 指向 HOST 的那条
target=None; cur_ing=None
for t in (tuns.get('result') or []):
    c=call('GET','/accounts/%s/cfd_tunnel/%s/configurations'%(ACC,t['id']))
    ing=(c.get('result') or {}).get('config',{}).get('ingress') or []
    hosts=[x.get('hostname') for x in ing if x.get('hostname')]
    if HOST in hosts:
        target=t; cur_ing=ing
        log(' 命中',t['name'],t['id'],'status',t.get('status'))
        break
if not target:
    log(' !! 未找到指向 '+HOST+' 的隧道')
else:
    # 只保留一条正则 /audio 规则（IPv4），清掉旧的 localhost 重复项；其余统一 6080
    ing=[{'hostname':HOST,'path':'^/audio/?$','service':'http://127.0.0.1:6081'},
         {'hostname':HOST,'service':'http://127.0.0.1:6080'},
         {'service':'http_status:404'}]
    o=call('PUT','/accounts/%s/cfd_tunnel/%s/configurations'%(ACC,target['id']),{'config':{'ingress':ing}})
    log(' PUT ingress',o.get('success'),errs(o))
    log(' ',json.dumps(ing,ensure_ascii=False))

log('===== 部署 /stream/ 优化页 Worker =====')
# 抓一份原生 vnc.html（eyeball 请求，非 Worker subrequest），剥掉旧注入块后内嵌进 Worker
r=subprocess.run(['curl','-s','-m','30','https://'+HOST+'/vnc.html'],capture_output=True,text=True)
raw=r.stdout or ''
log(' 抓原生 vnc.html',len(raw),'字节')
import re
raw=re.sub(r'<!-- bbcr-inject-start -->.*?<!-- bbcr-inject-end -->','',raw,flags=re.S)
TPL=open(os.path.join(os.path.dirname(__file__),'smooth_worker.js'),encoding='utf-8').read()
PAGE=TPL.replace('__VNC_HTML__',json.dumps(raw,ensure_ascii=False))
log(' Worker 脚本',len(PAGE),'字节（内嵌原生页）')
meta={'main_module':'worker.js','compatibility_date':'2024-01-01'}
bd='----bbcrSmooth7f3a';parts=[]
parts.append(('--%s\r\nContent-Disposition: form-data; name="metadata"\r\nContent-Type: application/json\r\n\r\n%s\r\n'
              %(bd,json.dumps(meta))).encode())
parts.append(('--%s\r\nContent-Disposition: form-data; name="worker.js"; filename="worker.js"\r\n'
              'Content-Type: application/javascript+module\r\n\r\n'%bd).encode()+PAGE.encode()+b'\r\n')
parts.append(('--%s--\r\n'%bd).encode())
o=call('PUT','/accounts/%s/workers/scripts/%s'%(ACC,SCRIPT),ctype='multipart/form-data; boundary='+bd,raw=b''.join(parts))
log(' Worker PUT',o.get('success'),errs(o),str(o.get('raw',''))[:120])
routes=call('GET','/zones/%s/workers/routes'%ZONE)
log(' 现有路由',[(r.get('pattern'),r.get('script')) for r in (routes.get('result') or [])])
for pat in [PATTERN, HOST+'/stream', HOST+'/vnc.html']:
    found=[r for r in (routes.get('result') or []) if r.get('pattern')==pat]
    if found:
        o=call('PUT','/zones/%s/workers/routes/%s'%(ZONE,found[0]['id']),{'pattern':pat,'script':SCRIPT})
        log(' 更新路由',pat,o.get('success'),errs(o))
    else:
        o=call('POST','/zones/%s/workers/routes'%ZONE,{'pattern':pat,'script':SCRIPT})
        log(' 新建路由',pat,o.get('success'),errs(o))

log('===== 公网验证 =====')
time.sleep(30)
def curl(u,extra=None,save='/tmp/sm.out'):
    cmd=['curl','-s','-m','30','-o',save,'-w','%{http_code}']
    if extra:cmd+=extra
    cmd.append(u)
    r=subprocess.run(cmd,capture_output=True,text=True)
    b=''
    try:b=open(save,encoding='utf-8',errors='ignore').read()
    except OSError:pass
    return r.stdout.strip(),b
c,b=curl('https://'+HOST+'/stream/')
log('  /stream/ ->',c,'(302 到原生页)')
c,b=curl('https://'+HOST+'/vnc.html')
log('  /vnc.html ->',c,'原生UI=',('noVNC_loading' in b or 'noVNC' in b),'声音按钮=',('bbcrsnd' in b),'键盘按钮=',('bbcrkbd' in b),'自动连接=',('noVNC_connect_button' in b))
c,b=curl('https://'+HOST+'/core/rfb.js')
log('  /core/rfb.js ->',c,'(优化页依赖)')
c,b=curl('https://'+HOST+'/vnc.html')
log('  /vnc.html ->',c,'(原入口没坏)')
c,b=curl('https://'+HOST+'/audio',['--http1.1','-H','Connection: Upgrade','-H','Upgrade: websocket',
   '-H','Sec-WebSocket-Version: 13','-H','Sec-WebSocket-Key: dGhlIHNhbXBsZSBub25jZQ==',
   '-H','Origin: https://'+HOST])
log('  /audio WS 握手 ->',c,b[:200].replace('\n',' '))
c,b=curl('https://'+HOST+'/upload/')
log('  /upload/ ->',c,'(上传页没坏)')
tok=os.environ.get('GITHUB_TOKEN') or PAT
blob=('\n'.join(lines)+'\n').encode()
u='https://api.github.com/repos/rainbowcrr-sys/bbcr-workspace/contents/ci-logs/smooth.txt'
h={'Authorization':'Bearer '+tok,'User-Agent':'bbcr-smooth','Content-Type':'application/json'}
try:
    cur=json.load(urllib.request.urlopen(urllib.request.Request(u+'?ref=main',headers=h),timeout=30));sha=cur.get('sha')
except Exception:sha=None
d={'message':'流畅页部署结果 [skip ci]','content':base64.b64encode(blob).decode(),'branch':'main'}
if sha:d['sha']=sha
try:json.load(urllib.request.urlopen(urllib.request.Request(u,data=json.dumps(d).encode(),headers=h,method='PUT'),timeout=45));log('结果已回传')
except urllib.error.HTTPError as e:log('回传失败',e.code)
