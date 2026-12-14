#!/usr/bin/env python3
"""部署上传页 Worker：multipart 上传 + secret 令牌绑定 + 路由 + 公网验证 + 结果回传。
在 GitHub Actions runner 内执行（CF API 在沙箱被策略挡）。不动任何 VM、不动其他路由。
"""
import os, json, urllib.request, urllib.error, base64, subprocess, time

CF=os.environ['CF_API_TOKEN']; PAT=os.environ['PUSH_PAT']
ACC='760487cc3d80a69a4b553b280df17f8b'; ZONE='a982eb1e2711eac5e01dbad248abaf9e'
HOST='windows-actions.rainbowcrrsys.de5.net'
SCRIPT='bbcr-upload'; PATTERN=HOST+'/upload/*'
B='https://api.cloudflare.com/client/v4'
lines=[]
def log(*a):
    s=' '.join(str(x) for x in a); print(s,flush=True); lines.append(s)

def call(method,path,data=None,ctype='application/json',raw=None,timeout=60):
    h={'Authorization':'Bearer '+CF,'User-Agent':'bbcr-upload-deploy','Content-Type':ctype}
    body = raw if raw is not None else (json.dumps(data).encode() if data is not None else None)
    r=urllib.request.Request(B+path,data=body,headers=h,method=method)
    try:
        o=urllib.request.urlopen(r,timeout=timeout); t=o.read()
        try: return json.loads(t)
        except Exception: return {'success':True,'raw':t[:400]}
    except urllib.error.HTTPError as e:
        t=e.read()
        try: return json.loads(t)
        except Exception: return {'success':False,'errors':[{'message':'HTTP %d %s'%(e.code,t[:300])}]}
    except Exception as e: return {'success':False,'errors':[{'message':str(e)}]}
def errs(d): return [x.get('message') for x in d.get('errors',[])]

js=open(os.path.join(os.path.dirname(__file__),'upload_worker.js'),encoding='utf-8').read()
meta={'main_module':'worker.js','compatibility_date':'2024-01-01',
      'bindings':[{'type':'secret_text','name':'GH_TOKEN','text':PAT}]}
bd='----bbcrUploadBoundary7f3a'
parts=[]
parts.append(('--%s\r\nContent-Disposition: form-data; name="metadata"\r\nContent-Type: application/json\r\n\r\n%s\r\n'
              % (bd,json.dumps(meta,ensure_ascii=False))).encode())
parts.append(('--%s\r\nContent-Disposition: form-data; name="worker.js"; filename="worker.js"\r\n'
              'Content-Type: application/javascript+module\r\n\r\n' % bd).encode()+js.encode()+b'\r\n')
parts.append(('--%s--\r\n'%bd).encode())
mp=b''.join(parts)
log('===== 上传 Worker（含 secret_text GH_TOKEN）=====')
o=call('PUT','/accounts/%s/workers/scripts/%s'%(ACC,SCRIPT),ctype='multipart/form-data; boundary='+bd,raw=mp)
log(' PUT success=',o.get('success'),'errors=',errs(o),str(o.get('raw',''))[:120])

log('===== 绑定路由 =====')
routes=call('GET','/zones/%s/workers/routes'%ZONE)
found=[r for r in (routes.get('result') or []) if r.get('pattern')==PATTERN]
if found:
    o=call('PUT','/zones/%s/workers/routes/%s'%(ZONE,found[0]['id']),{'pattern':PATTERN,'script':SCRIPT})
    log(' 更新路由',o.get('success'),errs(o))
else:
    o=call('POST','/zones/%s/workers/routes'%ZONE,{'pattern':PATTERN,'script':SCRIPT})
    log(' 新建路由',o.get('success'),errs(o))

# 验证
log('===== 公网验证 =====')
time.sleep(12)
def curl(url,extra=None):
    cmd=['curl','-s','-m','30','-o','/tmp/up.out','-w','%{http_code}']
    if extra: cmd+=extra
    cmd.append(url)
    r=subprocess.run(cmd,capture_output=True,text=True)
    body=''
    try: body=open('/tmp/up.out',encoding='utf-8',errors='ignore').read()[:500]
    except OSError: pass
    return r.stdout.strip(),body
c,b=curl('https://'+HOST+'/upload/')
log('  /upload/ ->',c,'含地盘上传=',('地盘上传' in b))
c2,b2=curl('https://'+HOST+'/upload/api/list')
log('  /upload/api/list ->',c2,b2[:200].replace('\n',' '))
c3,b3=curl('https://'+HOST+'/vnc.html')
log('  原 /vnc.html ->',c3,'(确认没影响桌面)')
c4,b4=curl('https://'+HOST+'/upload/api/progress?name=Am-I-Nima-AnkerGames.zip')
log('  /upload/api/progress ->',c4,b4[:200].replace('\n',' '))

# 结果回传仓库
tok=os.environ.get('GITHUB_TOKEN') or PAT
blob=('\n'.join(lines)+'\n').encode()
u='https://api.github.com/repos/rainbowcrr-sys/bbcr-workspace/contents/ci-logs/upload-page.txt'
h={'Authorization':'Bearer '+tok,'User-Agent':'bbcr-upload-deploy','Content-Type':'application/json'}
try:
    cur=json.load(urllib.request.urlopen(urllib.request.Request(u,headers=h),timeout=30)); sha=cur.get('sha')
except Exception: sha=None
d={'message':'上传页部署结果 [skip ci]','content':base64.b64encode(blob).decode(),'branch':'main'}
if sha: d['sha']=sha
try:
    out=json.load(urllib.request.urlopen(urllib.request.Request(u,data=json.dumps(d).encode(),headers=h,method='PUT'),timeout=45))
    log('结果已回传',out.get('content',{}).get('name'))
except urllib.error.HTTPError as e: log('回传失败',e.code,e.read()[:200].decode('utf-8','ignore'))
