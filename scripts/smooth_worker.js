/* /stream/ -> 原生 /vnc.html（参数生效）
   /vnc.html -> 返回原生 noVNC 完整页面 + 注入：声音桥、键盘按钮、自动连接兜底
   页面内嵌常量，不做同路径 subrequest，杜绝 Worker 自递归。 */
const VNC_HTML = __VNC_HTML__;

const INJECT = `<!-- bbcr-inject-start -->
<style>
#bbcrsnd,#bbcrkbd{position:fixed;top:6px;z-index:99999;border:0;border-radius:6px;
 background:#2b7cff;color:#fff;padding:8px 11px;font-size:13px;cursor:pointer;box-shadow:0 2px 8px #0006}
#bbcrsnd{right:6px} #bbcrkbd{right:78px} #bbcrsnd.ok{background:#2e9e5b}
#bbcrst{position:fixed;top:6px;right:150px;z-index:99999;color:#eee;font:11px system-ui;
 opacity:.85;background:#15171d;padding:9px;border-radius:6px;max-width:180px}
</style>
<button id="bbcrkbd">⌨ 键盘</button><button id="bbcrsnd">🔊 声音</button>
<span id="bbcrst">原生 noVNC · 自动连接中</span>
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
  wsA.onopen=function(){btn.textContent='✓ 声音已开';btn.className='ok';st.textContent='48k 立体声已连接'};
  wsA.onmessage=function(ev){
   if(!ctx)return;
   var d=new Int16Array(ev.data),n=d.length/2;
   for(var i=0;i<n;i++){var k=(wp%N)*2;ring[k]=d[i*2]/32768;ring[k+1]=d[i*2+1]/32768;wp++;}
   if(wp-rp>N)rp=wp-N;
  };
  wsA.onerror=function(){st.textContent='音频通道不可用（画面正常）'};
  wsA.onclose=function(){btn.className='';btn.textContent='🔊 声音';st.textContent='音频断开，3 秒后重连';
   setTimeout(function(){if(want)start()},3000)};
 }
 btn.onclick=function(){want=1;btn.textContent='连接中…';start()};
 document.addEventListener('pointerdown',function(){if(ctx&&ctx.state!=='running')ctx.resume()},true);

 /* 键盘：点按钮 focus noVNC 原生隐藏输入框，直接唤起手机软键盘；
    找不到则自建 input，把输入合成 keydown 送到 document（noVNC Keyboard 监听 document）。 */
 function kbdEl(){
  var el=document.getElementById('noVNC_keyboardinput')||
         document.querySelector('[id*="keyboardinput"],[id*="keyboard_input"]');
  if(el)return el;
  el=document.createElement('input');el.type='text';el.id='bbcr_kbd';
  el.style.cssText='position:fixed;opacity:0;left:0;top:0;width:2px;height:2px;z-index:-1';
  document.body.appendChild(el);
  el.addEventListener('input',function(){
   var s=el.value;el.value='';
   for(var i=0;i<s.length;i++){
    var ch=s.charAt(i);
    document.dispatchEvent(new KeyboardEvent('keydown',{key:ch,bubbles:true}));
    document.dispatchEvent(new KeyboardEvent('keypress',{key:ch,bubbles:true}));
    document.dispatchEvent(new KeyboardEvent('keyup',{key:ch,bubbles:true}));
   }
  });
  return el;
 }
 document.getElementById('bbcrkbd').onclick=function(){
  var el=kbdEl();el.focus();
  try{el.click()}catch(e){}
  st.textContent='软键盘已唤起，可直接输入';
 };

 /* 自动连接兜底：URL 参数没生效时点原生连接按钮 */
 setTimeout(function(){
  if(document.querySelector('#noVNC_screen canvas'))return;
  var b=document.getElementById('noVNC_connect_button');
  if(b){b.click();st.textContent='已自动连接'}
 },1800);
})();
</script>
<!-- bbcr-inject-end -->`;

function page(){
  let t=VNC_HTML;
  if(t.indexOf('bbcr-inject-start')<0 && t.indexOf('</head>')>=0)
    t=t.replace('</head>',INJECT+'</head>');
  return t;
}
export default { async fetch(request){
  const u=new URL(request.url), p=u.pathname;
  if(p==='/stream/'||p==='/stream'){
    return Response.redirect('https://'+u.host+'/vnc.html?autoconnect=1&resize=scale&show_dot_cursor=1&quality=3&compression=9&reconnect=true&path=/websockify',302);
  }
  if(p==='/vnc.html'){
    return new Response(page(),{headers:{'content-type':'text/html; charset=utf-8','cache-control':'no-store'}});
  }
  return fetch(request);
}};
