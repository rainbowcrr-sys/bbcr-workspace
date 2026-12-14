#!/usr/bin/env python3
"""端到端验证「不限大小」：造 9MB(2片) → /upload/api/chunk ×2 → /finish → 校验分片与清单 → 模拟合并 → 清理。"""
import os, json, base64, urllib.request, urllib.error, subprocess, time, hashlib, struct
HOST='windows-actions.rainbowcrrsys.de5.net'; PAT=os.environ['PUSH_PAT']
tok=os.environ.get('GITHUB_TOKEN') or PAT
REPO='rainbowcrr-sys/bbcr-workspace'; N='__chunk_selftest.bin'
CH=8*1048576; SIZE=CH+12345
lines=[]
def log(s): print(s,flush=True); lines.append(s)
def api(method,path,body=None):
    h={'Authorization':'Bearer '+PAT,'User-Agent':'bbcr-selftest','Accept':'application/vnd.github+json'}
    if body is not None: h['Content-Type']='application/json'
    r=urllib.request.Request('https://api.github.com'+path,data=json.dumps(body).encode() if body is not None else None,headers=h,method=method)
    try:
        o=urllib.request.urlopen(r,timeout=60); t=o.read(); return o.status,(json.loads(t) if t else {})
    except urllib.error.HTTPError as e:
        try: return e.code,json.loads(e.read())
        except Exception: return e.code,{}
    except Exception as e: return 0,{'message':str(e)}
def post(url,obj):
    open('/tmp/cp.json','wb').write(json.dumps(obj).encode())
    r=subprocess.run(['curl','-s','-m','60','-o','/tmp/cp.out','-w','%{http_code}',
        '-X','POST','-H','Content-Type: application/json',
        '-H','User-Agent: Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/131.0 Safari/537.36',
        '-H','Origin: https://'+HOST,'-H','Referer: https://'+HOST+'/upload/',
        '--data-binary','@/tmp/cp.json',url],capture_output=True,text=True)
    t=''
    try: t=open('/tmp/cp.out',encoding='utf-8',errors='ignore').read()[:400]
    except OSError: pass
    return r.stdout.strip(),t

try:
    # 造 9MB 确定性数据（不占内存太多，逐片生成）
    def chunk_bytes(i):
        n=min(CH,SIZE-i*CH)
        return bytes(((j*31+i*7)&0xff) for j in range(n))
    total=2
    for i in range(total):
        b64=base64.b64encode(chunk_bytes(i)).decode()
        s,t=post('https://'+HOST+'/upload/api/chunk',
                 {'name':N,'index':i,'total':total,'size':SIZE,'content':b64})
        try: j=json.loads(t)
        except Exception: j={}
        log('chunk %d/%d -> HTTP %s ok=%s key=%s %s'%(i+1,total,s,j.get('ok'),j.get('key'),(j.get('error') or '')[:100]))
        if not j.get('ok'): raise RuntimeError('chunk 失败')
        key=j.get('key')
    s,t=post('https://'+HOST+'/upload/api/finish',{'name':N,'total':total,'size':SIZE})
    log('finish -> HTTP %s %s'%(s,t.replace('\n',' ')[:200]))
    time.sleep(2)

    # 校验清单与分片内容
    base='/repos/%s/contents/inbox/.chunks/%s/'%(REPO,key)
    s,m=api('GET',base+'manifest.json?ref=main')
    log('清单 GET -> %s'%s)
    ok_manifest=False; ok_parts=False
    if s==200:
        mf=json.loads(base64.b64decode(m['content']).decode())
        log('  name=%s size=%s total=%s key=%s'%(mf.get('name'),mf.get('size'),mf.get('total'),mf.get('key')))
        ok_manifest=(mf.get('size')==SIZE and mf.get('total')==total)
        merged=b''
        good=True
        for i in range(total):
            s2,p=api('GET',base+('%04d'%(i+1))+'?ref=main')
            if s2!=200: good=False; log('  分片 %d GET -> %s'%(i+1,s2)); break
            # Contents API 对 >1MB 文件返回 content 为空，必须走 git blob API
            s3,bl=api('GET','/repos/%s/git/blobs/%s'%(REPO,p['sha']))
            if s3!=200: good=False; log('  分片 %d blob GET -> %s'%(i+1,s3)); break
            d=base64.b64decode(bl['content'])
            if d!=chunk_bytes(i): good=False; log('  分片 %d 内容不符 (%d vs %d)'%(i+1,len(d),len(chunk_bytes(i)))); break
            merged+=d
        ok_parts=good and len(merged)==SIZE
        log('  分片逐片校验=%s 合并后大小=%s 预期=%s'%(ok_parts,len(merged),SIZE))
    log('RESULT ' + ('PASS 大文件分片链路可用' if ok_manifest and ok_parts else 'FAIL'))
except Exception as e:
    log('异常 '+str(e)); log('RESULT FAIL')
finally:
    # 清理测试分片目录
    try:
        s,a=api('GET','/repos/%s/contents/inbox/.chunks/%s?ref=main'%(REPO,key))
        if s==200:
            for x in a:
                s3,_=api('DELETE','/repos/%s/contents/inbox/.chunks/%s/%s'%(REPO,key,x['name']),
                         {'message':'cleanup chunk selftest [skip ci]','sha':x['sha'],'branch':'main'})
                log('清理 %s -> %s'%(x['name'],s3))
    except Exception as e: log('清理异常 '+str(e)[:150])

blob=('\n'.join(lines)+'\n').encode()
u='https://api.github.com/repos/%s/contents/ci-logs/upload-selftest.txt'%REPO
h={'Authorization':'Bearer '+tok,'User-Agent':'bbcr-selftest','Content-Type':'application/json'}
try:
    cur=json.load(urllib.request.urlopen(urllib.request.Request(u+'?ref=main',headers=h),timeout=30)); sha=cur.get('sha')
except Exception: sha=None
d={'message':'上传页分片 selftest [skip ci]','content':base64.b64encode(blob).decode(),'branch':'main'}
if sha: d['sha']=sha
try: json.load(urllib.request.urlopen(urllib.request.Request(u,data=json.dumps(d).encode(),headers=h,method='PUT'),timeout=45)); print('回传 OK')
except urllib.error.HTTPError as e: print('回传失败',e.code)
