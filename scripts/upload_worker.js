const REPO = 'rainbowcrr-sys/bbcr-workspace';
const DIR  = 'inbox/';

const PAGE = String.raw`<!DOCTYPE html>
<html lang="zh-CN"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1,maximum-scale=1,user-scalable=no">
<title>地盘上传 · 提交到仓库</title>
<style>
 *{box-sizing:border-box} html,body{margin:0;padding:0;background:#0f1115;color:#e8e8ec;font-family:system-ui,"Microsoft YaHei",sans-serif}
 .wrap{max-width:680px;margin:0 auto;padding:16px}
 h1{font-size:18px;margin:6px 0 4px} .sub{font-size:12px;opacity:.65;margin-bottom:14px}
 .card{background:#1b1e26;border:1px solid #2a2e3a;border-radius:12px;padding:14px;margin-bottom:12px}
 .dz{border:2px dashed #3a4a6a;border-radius:10px;padding:26px 10px;text-align:center;cursor:pointer;transition:.15s}
 .dz.on{border-color:#2b7cff;background:#16233b} .dz b{font-size:15px} .dz p{font-size:12px;opacity:.6;margin:8px 0 0}
 .btns{display:flex;gap:8px;margin-top:12px;flex-wrap:wrap}
 button{border:0;border-radius:8px;padding:10px 14px;font-size:14px;background:#2b7cff;color:#fff;cursor:pointer}
 button.gh{background:#303545} button:disabled{opacity:.5;cursor:default}
 .bar{height:8px;background:#2a2e3a;border-radius:99px;overflow:hidden;margin:10px 0 4px}
 .bar > i{display:block;height:100%;width:0;background:linear-gradient(90deg,#2b7cff,#2e9e5b);transition:width .2s}
 .stat{font-size:12px;opacity:.8;display:flex;justify-content:space-between}
 ul{list-style:none;padding:0;margin:8px 0 0;max-height:46vh;overflow:auto}
 li{padding:9px 4px;border-bottom:1px solid #262a35;font-size:13px}
 .nm{word-break:break-all} .meta{font-size:11px;opacity:.6;margin-top:3px;display:flex;justify-content:space-between}
 .ok{color:#5ddb93} .bad{color:#ff7b7b} .run{color:#7fb3ff} .wait{opacity:.55}
 .mini{height:4px;background:#2a2e3a;border-radius:99px;margin-top:6px;overflow:hidden}
 .mini > i{display:block;height:100%;width:0;background:#2b7cff}
 .done{display:none;background:#12351f;border:1px solid #2e9e5b;border-radius:12px;padding:16px;margin-bottom:12px;text-align:center}
 .done b{font-size:18px;color:#5ddb93} .done p{font-size:12px;opacity:.8;margin:8px 0 0}
 .tip{font-size:11px;opacity:.55;line-height:1.6;margin-top:10px}
</style></head><body><div class="wrap">
 <h1>地盘上传</h1>
 <div class="sub">选文件 / 文件夹 / 拖进来 → 自动提交到仓库 inbox/ → 接力 VM 开机自动拉下来</div>
 <div class="done" id="done"><b>✓ 提交成功</b><p id="doneTxt"></p></div>
 <div class="card">
  <div class="dz" id="dz"><b>点这里选文件，或把文件拖进来</b><p>支持多选；单文件请小于 95 MB</p></div>
  <div class="btns">
   <button id="go" disabled>开始提交</button>
   <button class="gh" id="pickF">选文件</button>
   <button class="gh" id="pickD">选文件夹</button>
   <button class="gh" id="clr">清空</button>
  </div>
  <input type="file" id="f" multiple hidden>
  <input type="file" id="d" webkitdirectory directory multiple hidden>
 </div>
 <div class="card">
  <div class="bar"><i id="bar"></i></div>
  <div class="stat"><span id="st">等待选择文件</span><span id="pct"></span></div>
  <ul id="list"></ul>
 </div>
 <div class="tip">提交由后端 Worker 用仓库令牌完成，前端不接触令牌。每次提交一个文件，逐条显示进度；同名文件会更新覆盖。提交完成后新 VM 开机 checkout 会自动还原到 C:\Inbox（桌面「地盘」）。</div>
</div>
<script>
(function(){
 var dz=document.getElementById('dz'),f=document.getElementById('f'),d=document.getElementById('d');
 var go=document.getElementById('go'),list=document.getElementById('list'),bar=document.getElementById('bar');
 var st=document.getElementById('st'),pct=document.getElementById('pct'),done=document.getElementById('done'),
     doneTxt=document.getElementById('doneTxt');
 var files=[],busy=false;
 function sz(n){return n>1048576?(n/1048576).toFixed(2)+' MB':(n/1024).toFixed(1)+' KB'}
 function esc(s){return s.replace(/[&<>"]/g,function(c){return {'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;'}[c]})}
 function add(a){for(var i=0;i<a.length;i++){var x=a[i];if(x && x.size>0 && !files.some(function(y){return y.name===(x.webkitRelativePath||x.name)}))files.push(x)}}
 function render(){
  list.innerHTML='';
  files.forEach(function(x,i){
   var name=x.webkitRelativePath||x.name, li=document.createElement('li');
   li.innerHTML='<div class="nm">'+esc(name)+'</div>'+
     '<div class="meta"><span class="'+(x._c||'wait')+'" id="s'+i+'">'+(x._t||'等待提交')+'</span><span>'+sz(x.size)+'</span></div>'+
     '<div class="mini"><i id="m'+i+'" style="width:'+(x._p||0)+'%"></i></div>';
   list.appendChild(li);
  });
  go.disabled=busy||files.length===0;
 }
 function total(){var ok=0;files.forEach(function(x){if(x._c==='ok')ok++});return ok}
 function prog(){var n=files.length,ok=total(),v=n?Math.round(ok/n*100):0;bar.style.width=v+'%';pct.textContent=v+'%';
  st.textContent=busy?('正在提交 '+(ok+1)+' / '+n):('已提交 '+ok+' / '+n)}
 function setSt(i,cls,txt,p){var x=files[i];x._c=cls;x._t=txt;if(p!=null)x._p=p;
  var s=document.getElementById('s'+i),m=document.getElementById('m'+i);
  if(s){s.className=cls;s.textContent=txt}if(m&&p!=null)m.style.width=p+'%';prog()}
 function read(x){return new Promise(function(res,rej){var r=new FileReader();r.onload=function(){res(String(r.result).split(',')[1])};r.onerror=rej;r.readAsDataURL(x)})}
 function post(name,b64,onp){return new Promise(function(res){
  var x=new XMLHttpRequest();x.open('POST','/upload/api/commit');x.setRequestHeader('Content-Type','application/json');
  if(x.upload)x.upload.onprogress=function(e){if(e.lengthComputable&&onp)onp(e.loaded/e.total*95)};
  x.onload=function(){try{res(JSON.parse(x.responseText))}catch(e){res({ok:false,error:'返回异常 '+x.status})}};
  x.onerror=function(){res({ok:false,error:'网络错误'})};
  x.send(JSON.stringify({name:name,content:b64}));
 })}
 function start(){
  if(busy||!files.length)return;busy=true;done.style.display='none';render();prog();
  var i=0,ok=0,bad=0;
  function next(){
   if(i>=files.length){busy=false;render();prog();
    if(!bad){done.style.display='block';doneTxt.textContent='共 '+ok+' 个文件已提交到仓库 inbox/，下一次接力 VM 开机会自动拉到 C:\\Inbox';st.textContent='全部完成'}
    else st.textContent='完成：成功 '+ok+' 个，失败 '+bad+' 个（可再次点开始提交重试失败项）';
    return;}
   var k=i,x=files[k];
   if(x._c==='ok'){i++;next();return}
   var name=(x.webkitRelativePath||x.name).replace(/[\\\/]/g,'_');
   setSt(k,'run','读取中…',2);
   read(x).then(function(b64){setSt(k,'run','正在提交…',10);
     return post(name,b64,function(p){setSt(k,'run','正在提交…',Math.round(10+p))});
   }).then(function(r){
     if(r.ok){ok++;setSt(k,'ok','已提交 ✓',100)}else{bad++;setSt(k,'bad','失败：'+(r.error||'未知'),0)}
     i++;next();
   }).catch(function(e){bad++;setSt(k,'bad','失败：'+e,0);i++;next()});
  }
  next();
 }
 dz.onclick=function(){f.click()};
 document.getElementById('pickF').onclick=function(){f.click()};
 document.getElementById('pickD').onclick=function(){d.click()};
 document.getElementById('clr').onclick=function(){if(busy)return;files=[];done.style.display='none';render();prog()};
 go.onclick=start;
 f.onchange=function(){add(f.files);render();prog()};
 d.onchange=function(){add(d.files);render();prog()};
 ['dragenter','dragover'].forEach(function(t){dz.addEventListener(t,function(e){e.preventDefault();dz.classList.add('on')})});
 ['dragleave','drop'].forEach(function(t){dz.addEventListener(t,function(e){e.preventDefault();dz.classList.remove('on')})});
 dz.addEventListener('drop',function(e){if(e.dataTransfer&&e.dataTransfer.files)add(e.dataTransfer.files);render();prog()});
 render();prog();
})();
</script></body></html>`;

function json(o, s){return new Response(JSON.stringify(o),{status:s||200,headers:{'content-type':'application/json; charset=utf-8','cache-control':'no-store','access-control-allow-origin':'*'}})}

function clean(n){
  n = String(n||'').replace(/\\/g,'/').split('/').pop();
  return n.replace(/[^\w\u4e00-\u9fa5.\- ()（）]/g,'_').slice(0,180) || 'file.bin';
}

async function gh(env, method, path, body){
  const h = {'Authorization':'Bearer '+env.GH_TOKEN,'User-Agent':'bbcr-upload-worker','Accept':'application/vnd.github+json'};
  if(body) h['Content-Type']='application/json';
  return fetch('https://api.github.com'+path,{method:method,headers:h,body:body?JSON.stringify(body):undefined});
}

async function commit(request, env){
  let q;
  try { q = await request.json(); } catch(e){ return json({ok:false,error:'请求格式错误'},400); }
  const name = clean(q.name);
  const b64 = String(q.content||'');
  if(b64.length < 8) return json({ok:false,error:'空文件'},400);
  const approx = b64.length*0.75;
  if(approx > 99*1048576) return json({ok:false,error:'超过 GitHub 单文件 100 MB 限制'},413);
  const path = '/repos/'+REPO+'/contents/'+DIR+encodeURIComponent(name);
  let sha;
  const cur = await gh(env,'GET',path+'?ref=main');
  if(cur.status===200){ const j=await cur.json(); sha=j.sha; }
  else if(cur.status!==404){ return json({ok:false,error:'查询仓库失败 '+cur.status},502); }
  const body={message:'upload '+name+' [skip ci]',content:b64,branch:'main'};
  if(sha) body.sha=sha;
  const put = await gh(env,'PUT',path,body);
  const j = await put.json();
  if(put.status===200||put.status===201){ return json({ok:true,name:name,size:Math.round(approx),commit:(j.commit&&j.commit.sha||'').slice(0,8)}); }
  return json({ok:false,error:(j.message||('HTTP '+put.status)).slice(0,200)},502);
}

async function list(env){
  const r = await gh(env,'GET','/repos/'+REPO+'/contents/'+DIR+'?ref=main');
  if(r.status!==200) return json({ok:false,items:[]});
  const a = await r.json();
  return json({ok:true,items:a.map(function(x){return {name:x.name,size:x.size}}).filter(function(x){return x.name!=='README.md'})});
}

export default { async fetch(request, env){
  const p = new URL(request.url).pathname;
  if(request.method==='GET' && (p==='/upload/'||p==='/upload'))
    return new Response(PAGE,{headers:{'content-type':'text/html; charset=utf-8','cache-control':'no-store'}});
  if(request.method==='POST' && p==='/upload/api/commit') return commit(request,env);
  if(request.method==='GET' && p==='/upload/api/list') return list(env);
  return fetch(request);
}};
