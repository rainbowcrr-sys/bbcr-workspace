/* /stream/ 返回原生 noVNC 页面（键盘鼠标 100% 原生），只注入音频播放桥与优化 URL 参数。 */
const INJECT = `<style>
#bbcrsnd{position:fixed;top:6px;right:6px;z-index:99999;border:0;border-radius:6px;
 background:#2b7cff;color:#fff;padding:7px 12px;font-size:13px;cursor:pointer}
#bbcrsnd.ok{background:#2e9e5b}
#bbcrst{position:fixed;top:6px;right:112px;z-index:99999;color:#eee;font:11px system-ui;
 opacity:.8;background:#15171d;padding:8px;border-radius:6px;max-width:220px}
</style>
<button id="bbcrsnd">开启声音</button><span id="bbcrst">原生 noVNC 键盘鼠标</span>
<script>
(function(){
 var ctx=null,node=null,ring=null,rp=0,wp=0,N=96000,wsA=null,want=0;
 var btn=document.getElementById('bbcrsnd'),st=document.getElementById('bbcrst');
 function ensure(){
  if(ctx)return;
  ring=new Float32Array(N*2);
  ctx=new (window.AudioContext||window.webkitAudioContext)({sampleRate:48000,latencyHint:'interactive'});
  node=ctx.createScriptProcessor(1024,0,2);
  node.onaudioprocess=function(e){
   var L=e.outputBuffer.getChannelData(0),R=e.outputBuffer.getChannelData(1);
   for(var i=0;i<L.length;i++){
    if(wp-rp<2){L[i]=0;R[i]=0;continue}
    var k=(rp%N)*2;L[i]=ring[k];R[i]=ring[k+1];rp++;
   }
   if(wp-rp>9600)rp=wp-2400;
  };
  node.connect(ctx.destination);
 }
 function start(){
  ensure();ctx.resume();
  var u=(location.protocol==='https:'?'wss://':'ws://')+location.host+'/audio';
  wsA=new WebSocket(u);wsA.binaryType='arraybuffer';
  wsA.onopen=function(){btn.textContent='声音已开';btn.className='ok';st.textContent='48k 立体声已连接'};
  wsA.onmessage=function(ev){
   if(!ctx)return;
   var d=new Int16Array(ev.data),n=d.length/2;
   for(var i=0;i<n;i++){var k=(wp%N)*2;ring[k]=d[i*2]/32768;ring[k+1]=d[i*2+1]/32768;wp++;}
   if(wp-rp>N)rp=wp-N;
  };
  wsA.onerror=function(){st.textContent='音频通道不可用（画面正常）'};
  wsA.onclose=function(){btn.className='';btn.textContent='开启声音';st.textContent='音频断开，3 秒后重连';
   setTimeout(function(){if(want)start()},3000)};
 }
 btn.onclick=function(){want=1;btn.textContent='连接中…';start()};
 document.addEventListener('pointerdown',function(){if(ctx&&ctx.state!=='running')ctx.resume()},true);
})();
</script>`;
export default { async fetch(request){
  const u=new URL(request.url), p=u.pathname;
  if(p==='/stream/'||p==='/stream'){
    u.pathname='/vnc.html';
    u.search='?autoconnect=1&resize=scale&show_dot_cursor=1&quality=3&compression=9&reconnect=true';
    const r=await fetch(u.toString());
    let t=await r.text();
    if(t.indexOf('</head>')>=0 && t.indexOf('bbcrsnd')<0) t=t.replace('</head>',INJECT+'</head>');
    return new Response(t,{status:r.status,headers:{'content-type':'text/html; charset=utf-8','cache-control':'no-store'}});
  }
  return fetch(request);
}};
