const REPO = 'rainbowcrr-sys/bbcr-workspace';
const DIR  = 'inbox/';
const CHUNKS = 'inbox/.chunks/';
const CHUNK_SIZE = 8 * 1048576;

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
 .done b{font-size:18px;color:#5ddb93} .done p{font-size:12px;opacity:.8;margin:8px 0 0;word-break:break-all}
 .tip{font-size:11px;opacity:.55;line-height:1.6;margin-top:10px}
</style></head><body><div class="wrap">
 <h1>地盘上传</h1>
 <div class="sub">选文件 / 文件夹 / 拖进来 → 自动分片提交到仓库 → 接力 VM 开机自动合并还原</div>
 <div class="done" id="done"><b>✓ 提交成功</b><p id="doneTxt"></p></div>
 <div class="card">
  <div class="dz" id="dz"><b>点这里选文件，或把文件拖进来</b><p>不限大小，自动切成 8 MB 分片逐片提交</p></div>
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
 <div class="tip">提交由后端 Worker 用仓库令牌完成，前端不接触令牌。大文件自动分片，逐片显示正在提交的文件与分片；某片遇到 GitHub 临时 503 会一直自动重试到成功，绝不中断，中断后再点开始提交从断点续传，不会重头，接力新 VM 开机自动合并回 C:\Inbox（桌面「地盘」）。同名文件会覆盖更新。</div>
</div>
<script>
(function(){
 var CH=8*1048576;
 var dz=document.getElementById('dz'),f=document.getElementById('f'),d=document.getElementById('d');
 var go=document.getElementById('go'),list=document.getElementById('list'),bar=document.getElementById('bar');
 var st=document.getElementById('st'),pct=document.getElementById('pct'),done=document.getElementById('done'),
     doneTxt=document.getElementById('doneTxt');
 var files=[],busy=false;
 function sz(n){return n>1073741824?(n/1073741824).toFixed(2)+' GB':n>1048576?(n/1048576).toFixed(2)+' MB':(n/1024).toFixed(1)+' KB'}
 function esc(s){return s.replace(/[&<>"]/g,function(c){return {'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;'}[c]})}
 function add(a){for(var i=0;i<a.length;i++){var x=a[i];if(x&&x.size>0&&!files.some(function(y){return y.name===(x.webkitRelativePath||x.name)}))files.push(x)}}
 function render(){
  list.innerHTML='';
  files.forEach(function(x,i){
   var name=x.webkitRelativePath||x.name,li=document.createElement('li');
   li.innerHTML='<div class="nm">'+esc(name)+'</div>'+
    '<div class="meta"><span class="'+(x._c||'wait')+'" id="s'+i+'">'+(x._t||'等待提交')+'</span>'+
    '<span>'+sz(x.size)+' · '+Math.ceil(x.size/CH)+' 片</span></div>'+
    '<div class="mini"><i id="m'+i+'" style="width:'+(x._p||0)+'%"></i></div>';
   list.appendChild(li);
  });
  go.disabled=busy||files.length===0;
 }
 function total(){var ok=0;files.forEach(function(x){if(x._c==='ok')ok++});return ok}
 function prog(){var n=files.length,ok=total(),v=n?Math.round(ok/n*100):0;bar.style.width=v+'%';pct.textContent=v+'%';
  if(!busy)st.textContent='已提交 '+ok+' / '+n}
 function setSt(i,cls,txt,p){var x=files[i];x._c=cls;x._t=txt;if(p!=null)x._p=p;
  var s=document.getElementById('s'+i),m=document.getElementById('m'+i);
  if(s){s.className=cls;s.textContent=txt}if(m&&p!=null)m.style.width=p+'%'}
 function flat(x){return (x.webkitRelativePath||x.name).replace(/[\\\/]/g,'_')}
 function read(b){return new Promise(function(res,rej){var r=new FileReader();
  r.onload=function(){res(String(r.result).split(',')[1])};r.onerror=rej;r.readAsDataURL(b)})}
 function sleep(ms){return new Promise(function(r){setTimeout(r,ms)})}
 function rawPost(url,obj,onp){return new Promise(function(res){
  var x=new XMLHttpRequest();x.open('POST',url);x.setRequestHeader('Content-Type','application/json');
  if(x.upload)x.upload.onprogress=function(e){if(e.lengthComputable&&onp)onp(e.loaded/e.total)};
  x.onload=function(){
   if([400,401,403,413,414].indexOf(x.status)>=0){res({ok:false,fatal:true,error:'请求被拒 '+x.status});return}
   try{res(JSON.parse(x.responseText))}catch(e){res({ok:false,error:'返回异常 '+x.status})}
  };
  x.onerror=function(){res({ok:false,error:'网络错误'})};
  x.send(JSON.stringify(obj));
 })}
 // 临时 503/502/429 无限退避重试，绝不把整文件判失败；只有 4xx 明确拒绝才停
 function post(url,obj,onp,onretry){
  var tries=0;
  return (function attempt(){
   return rawPost(url,obj,onp).then(function(r){
    if(r.ok||r.fatal)return r;
    tries++;
    if(onretry)onretry(tries);
    return sleep(Math.min(1000*Math.pow(2,Math.min(tries-1,4)),20000)).then(attempt);
   });
  })();
 }
 function oneFile(k){
  return new Promise(function(doneFile){
   var x=files[k],name=flat(x),n=Math.ceil(x.size/CH),idx=x._idx||0;
   function fail(e){x._idx=idx;setSt(k,'bad','失败：'+e,0);doneFile(false)}
   // 先问服务端已有连续片号：刷新页面/换设备也能从断点续传，不重头
   fetch('/upload/api/progress?name='+encodeURIComponent(name)).then(function(r){return r.json()})
    .then(function(j){
     if(j && j.ok && j.count>idx){idx=j.count;x._idx=idx;
      setSt(k,'run','发现断点，从第 '+(idx+1)+' 片继续…',Math.round(idx/n*100));
      st.textContent='断点续传：跳过已完成的 '+idx+' 片';}
     step();
    }).catch(function(){step()});
   function step(){
    if(idx>=n){
     setSt(k,'run','写清单…',99);
     post('/upload/api/finish',{name:name,total:n,size:x.size},null,function(t){setSt(k,'run','写清单重试 '+t+'…',99)}).then(function(r){
      if(r.ok){setSt(k,'ok','已提交 ✓ '+n+' 片',100);prog();doneFile(true)}
      else fail('清单 '+(r.error||'未知'));
     }).catch(function(e){fail('清单 '+e)});
     return;
    }
    var a=idx*CH,b=Math.min(a+CH,x.size),cur=idx;
    setSt(k,'run','正在提交 '+(cur+1)+' / '+n+' 片…',Math.round(cur/n*100));
    st.textContent='正在提交 '+name+' · 第 '+(cur+1)+'/'+n+' 片';
    read(x.slice(a,b)).then(function(b64){
     return post('/upload/api/chunk',{name:name,index:cur,total:n,size:x.size,content:b64},
       function(p){setSt(k,'run','正在提交 '+(cur+1)+' / '+n+' 片…',Math.round((cur+p)/n*100))},
       function(t){setSt(k,'run','第 '+(cur+1)+' 片临时失败，自动重试 第 '+t+' 次…',Math.round(cur/n*100));
                   st.textContent='第 '+(cur+1)+' 片 503，正在自动重试'});
    }).then(function(r){
     if(!r.ok){fail('第 '+(cur+1)+' 片 '+(r.error||''));return}
     idx++;x._idx=idx;step();
    }).catch(function(e){fail('第 '+(cur+1)+' 片 '+e)});
   }
   step();
  });
 }
 function start(){
  if(busy||!files.length)return;busy=true;done.style.display='none';render();prog();
  var i=0,ok=0,bad=0;
  function next(){
   if(i>=files.length){busy=false;render();prog();
    if(!bad){done.style.display='block';
     doneTxt.textContent='共 '+ok+' 个文件已提交到仓库，下一次接力 VM 开机会自动合并还原到 C:\\Inbox';
     st.textContent='全部完成';}
    else st.textContent='完成：成功 '+ok+' 个，失败 '+bad+' 个（再点开始提交可重试失败项）';
    return;}
   var k=i;
   if(files[k]._c==='ok'){i++;next();return}
   oneFile(k).then(function(g){if(g)ok++;else bad++;i++;next()});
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

function json(o,s){return new Response(JSON.stringify(o),{status:s||200,headers:{'content-type':'application/json; charset=utf-8','cache-control':'no-store','access-control-allow-origin':'*'}})}

function clean(n){
  n=String(n||'').replace(/\\/g,'/').split('/').pop();
  return n.replace(/[^\w\u4e00-\u9fa5.\- ()（）]/g,'_').slice(0,180)||'file.bin';
}
function keyOf(n){
  var h=0x811c9dc5;
  for(var i=0;i<n.length;i++){h^=n.charCodeAt(i);h=(h*0x01000193)>>>0}
  return ('0000000'+h.toString(16)).slice(-8);
}
function pad(i){return ('0000'+String(i+1)).slice(-4)}

async function gh(env,method,path,body){
  const h={'Authorization':'Bearer '+env.GH_TOKEN,'User-Agent':'bbcr-upload-worker','Accept':'application/vnd.github+json'};
  if(body)h['Content-Type']='application/json';
  return fetch('https://api.github.com'+path,{method:method,headers:h,body:body?JSON.stringify(body):undefined});
}
async function put(env,path,b64,msg){
  const cur=await gh(env,'GET',path+'?ref=main');
  let sha;
  if(cur.status===200){const j=await cur.json();sha=j.sha}
  else if(cur.status!==404)return {ok:false,error:'查询仓库失败 '+cur.status};
  const b={message:msg+' [skip ci]',content:b64,branch:'main'};
  if(sha)b.sha=sha;
  let last='';
  for(let a=0;a<3;a++){
    const p=await gh(env,'PUT',path,b);
    let j={};try{j=await p.json()}catch(e){}
    if(p.status===200||p.status===201)return {ok:true,sha:(j.content&&j.content.sha||'').slice(0,8)};
    last=(j.message||('HTTP '+p.status)).slice(0,200);
    // GitHub / CF 偶发 502/503/504/429 时退避重试，避免整片上传功亏一篑
    if([429,500,502,503,504].indexOf(p.status)<0)break;
    if(a<2)await new Promise(r=>setTimeout(r,600*(a+1)));
  }
  return {ok:false,error:last};
}
function b64enc(s){const b=new TextEncoder().encode(s);let o='';for(let i=0;i<b.length;i+=8192)o+=String.fromCharCode.apply(null,b.subarray(i,i+8192));return btoa(o)}

async function chunk(request,env){
  let q;try{q=await request.json()}catch(e){return json({ok:false,error:'请求格式错误'},400)}
  const name=clean(q.name),idx=Number(q.index)||0,total=Number(q.total)||1;
  const b64=String(q.content||'');
  if(b64.length<8)return json({ok:false,error:'空分片'},400);
  if(b64.length*0.75>99*1048576)return json({ok:false,error:'分片过大'},413);
  const path='/repos/'+REPO+'/contents/'+CHUNKS+keyOf(name)+'/'+pad(idx);
  const r=await put(env,path,b64,'chunk '+name+' '+pad(idx)+'/'+total);
  if(!r.ok)return json(r,502);
  return json({ok:true,index:idx,key:keyOf(name)});
}
async function finish(request,env){
  let q;try{q=await request.json()}catch(e){return json({ok:false,error:'请求格式错误'},400)}
  const name=clean(q.name),total=Number(q.total)||1,size=Number(q.size)||0;
  const m={name:name,size:size,total:total,chunkSize:CHUNK_SIZE,key:keyOf(name),at:new Date().toISOString()};
  const path='/repos/'+REPO+'/contents/'+CHUNKS+keyOf(name)+'/manifest.json';
  const r=await put(env,path,b64enc(JSON.stringify(m)),'finish '+name);
  if(!r.ok)return json(r,502);
  return json({ok:true,name:name,total:total,key:keyOf(name)});
}
async function commit(request,env){ // 兼容旧直传（小文件）
  let q;try{q=await request.json()}catch(e){return json({ok:false,error:'请求格式错误'},400)}
  const name=clean(q.name),b64=String(q.content||'');
  if(b64.length<8)return json({ok:false,error:'空文件'},400);
  const r=await put(env,'/repos/'+REPO+'/contents/'+DIR+encodeURIComponent(name),b64,'upload '+name);
  if(!r.ok)return json(r,502);
  return json({ok:true,name:name,commit:r.sha});
}
async function progress(env,name){
  const key=keyOf(clean(name));
  const r=await gh(env,'GET','/repos/'+REPO+'/contents/'+CHUNKS+key+'?ref=main');
  if(r.status!==200)return json({ok:true,count:0,key:key});
  const a=await r.json();
  const nums=(a||[]).map(function(x){return x.name}).filter(function(n){return /^\d{4}$/.test(n)})
                    .map(function(n){return parseInt(n,10)});
  let c=0;const have=new Set(nums);
  while(have.has(c+1))c++;
  return json({ok:true,count:c,key:key});
}
async function list(env){
  const r=await gh(env,'GET','/repos/'+REPO+'/contents/'+DIR+'?ref=main');
  if(r.status!==200)return json({ok:false,items:[]});
  const a=await r.json();
  return json({ok:true,items:a.map(function(x){return x.type==='file'?{name:x.name,size:x.size}:null}).filter(function(x){return x&&x.name!=='README.md'})});
}

export default { async fetch(request,env){
  const p=new URL(request.url).pathname;
  if(request.method==='GET'&&(p==='/upload/'||p==='/upload'))
    return new Response(PAGE,{headers:{'content-type':'text/html; charset=utf-8','cache-control':'no-store'}});
  if(request.method==='POST'&&p==='/upload/api/chunk')return chunk(request,env);
  if(request.method==='POST'&&p==='/upload/api/finish')return finish(request,env);
  if(request.method==='POST'&&p==='/upload/api/commit')return commit(request,env);
  if(request.method==='GET'&&p==='/upload/api/list')return list(env);
  if(request.method==='GET'&&p==='/upload/api/progress')
    return progress(env,new URL(request.url).searchParams.get('name')||'');
  return fetch(request);
}};
