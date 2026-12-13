#!/usr/bin/env python3
"""探测音频 WS 通道并用 GitHub Contents API 写回结果（GITHUB_TOKEN 即可）。"""
import os, json, base64, subprocess, urllib.request, urllib.error

HOST = 'av-actions.rainbowcrrsys.de5.net'
lines = []
def add(s):
    print(s, flush=True); lines.append(s)

add('===== %s =====' % subprocess.check_output(['date','-u','+%FT%TZ'],text=True).strip())
p = subprocess.run(['curl','-s','-m','30','-i','-o','/tmp/ah','-w','HTTP=%{http_code}',
    '-H','Connection: Upgrade','-H','Upgrade: websocket','-H','Sec-WebSocket-Version: 13',
    '-H','Sec-WebSocket-Key: dGhlIHNhbXBsZSBub25jZQ==','-H','Origin: https://'+HOST,
    'https://'+HOST+'/audio'],capture_output=True,text=True)
add('--- /audio WS 握手 ---')
add(p.stdout.strip() or 'curl 无输出')
try: add(open('/tmp/ah',encoding='utf-8',errors='ignore').read()[:400])
except OSError: pass
add('--- 普通 GET ---')
for path,name in [('/audio','/audio GET'),('/av.html','/av.html'),('/vnc.html','/vnc.html')]:
    r=subprocess.run(['curl','-s','-m','30','-o','/dev/null','-w','%{http_code}','https://'+HOST+path],capture_output=True,text=True)
    add('  %s -> %s'%(name,r.stdout.strip()))
r=subprocess.run(['curl','-s','-m','30','-o','/dev/null','-w','%{http_code}',
    'https://windows-actions.rainbowcrrsys.de5.net/vnc.html'],capture_output=True,text=True)
add('  windows-actions /vnc.html -> %s'%r.stdout.strip())

tok = os.environ.get('GH_TOKEN') or os.environ.get('GITHUB_TOKEN')
body = ('\n'.join(lines)+'\n').encode()
u = 'https://api.github.com/repos/rainbowcrr-sys/bbcr-workspace/contents/ci-logs/ws-final.txt'
h = {'Authorization':'Bearer '+tok,'User-Agent':'bbcr-probe','Content-Type':'application/json'}
try:
    cur = json.load(urllib.request.urlopen(urllib.request.Request(u,headers=h),timeout=30)); sha=cur.get('sha')
except Exception: sha=None
d = {'message':'WS 音频握手探测 [skip ci]','content':base64.b64encode(body).decode(),'branch':'main'}
if sha: d['sha']=sha
try:
    out=json.load(urllib.request.urlopen(urllib.request.Request(u,data=json.dumps(d).encode(),headers=h,method='PUT'),timeout=45))
    add('API 写回 OK '+str(out.get('content',{}).get('name')))
except urllib.error.HTTPError as e:
    add('API 写回失败 %s %s'%(e.code,e.read()[:200].decode('utf-8','ignore')))
