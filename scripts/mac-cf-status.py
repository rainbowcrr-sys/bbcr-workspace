#!/usr/bin/env python3
"""读 CF tunnels API，打印每条隧道的 connector 状态（不打印任何令牌）。"""
import json, os, urllib.request
TOKEN = os.environ.get('CF_API_TOKEN', '')
ACC = '760487cc3d80a69a4b553b280df17f8b'
r = urllib.request.Request('https://api.cloudflare.com/client/v4/accounts/%s/cfd_tunnel?per_page=20' % ACC,
                           headers={'Authorization': 'Bearer ' + TOKEN, 'Content-Type': 'application/json'})
try:
    d = json.load(urllib.request.urlopen(r, timeout=45))
except Exception as e:
    print('CF API FAIL', e); raise SystemExit(0)
print('CF tunnels api success', d.get('success'), [e.get('message') for e in d.get('errors', [])])
for t in d.get('result', []):
    print(' ', t['name'], t['id'], 'status=', t.get('status'), 'conn=', t.get('connections'))
