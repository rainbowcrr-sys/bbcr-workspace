#!/usr/bin/env python3
"""端到端验证上传页提交链路：POST /upload/api/commit -> 校验仓库 -> 清理测试文件。"""
import os, json, base64, urllib.request, urllib.error, time
HOST='windows-actions.rainbowcrrsys.de5.net'
PAT=os.environ['PUSH_PAT']; tok=os.environ.get('GITHUB_TOKEN') or PAT
N='__upload_selftest.txt'; body=b'bbcr upload selftest\n'
lines=[]
def log(s): print(s,flush=True); lines.append(s)
def req(u,method='GET',data=None,headers=None):
    h=headers or {}; r=urllib.request.Request(u,data=data,headers=h,method=method)
    try:
        o=urllib.request.urlopen(r,timeout=60); return o.status,o.read()
    except urllib.error.HTTPError as e: return e.code,e.read()
    except Exception as e: return 0,str(e).encode()
try:
    payload=json.dumps({'name':N,'content':base64.b64encode(body).decode()}).encode()
    s,t=req('https://'+HOST+'/upload/api/commit','POST',payload,
            {'Content-Type':'application/json'})
    log('POST /upload/api/commit -> %s %s'%(s,t[:300].decode('utf-8','ignore')))
    j=json.loads(t) if s==200 else {}
    log('ok=%s commit=%s'%(j.get('ok'),j.get('commit')))
    time.sleep(2)
    u='https://api.github.com/repos/rainbowcrr-sys/bbcr-workspace/contents/inbox/'+N
    s2,t2=req(u+'?ref=main',headers={'Authorization':'Bearer '+PAT,'User-Agent':'bbcr-selftest'})
    log('仓库校验 -> %s %s'%(s2,t2[:120].decode('utf-8','ignore')))
    if s2==200:
        sha=json.loads(t2)['sha']
        d=json.dumps({'message':'cleanup selftest [skip ci]','sha':sha,'branch':'main'}).encode()
        s3,t3=req(u,'DELETE',d,{'Authorization':'Bearer '+PAT,'Content-Type':'application/json','User-Agent':'bbcr-selftest'})
        log('清理测试文件 -> %s'%s3)
    log('RESULT ' + ('PASS 提交链路可用' if j.get('ok') and s2==200 else 'FAIL'))
except Exception as e: log('异常 '+str(e))
# 回传
blob=('\n'.join(lines)+'\n').encode()
u='https://api.github.com/repos/rainbowcrr-sys/bbcr-workspace/contents/ci-logs/upload-selftest.txt'
h={'Authorization':'Bearer '+tok,'User-Agent':'bbcr-selftest','Content-Type':'application/json'}
try:
    cur=json.load(urllib.request.urlopen(urllib.request.Request(u+'?ref=main',headers=h),timeout=30)); sha=cur.get('sha')
except Exception: sha=None
d={'message':'上传页 selftest [skip ci]','content':base64.b64encode(blob).decode(),'branch':'main'}
if sha: d['sha']=sha
try: json.load(urllib.request.urlopen(urllib.request.Request(u,data=json.dumps(d).encode(),headers=h,method='PUT'),timeout=45)); print('回传 OK')
except urllib.error.HTTPError as e: print('回传失败',e.code)
