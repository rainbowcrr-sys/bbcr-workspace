$ErrorActionPreference = 'SilentlyContinue'
# 手机 WebView 不支持 Fullscreen API，noVNC 1.7 点全屏会抛 TypeError。
# 注入一段兜底，把 requestFullscreen 变成 no-op，顺手隐藏全屏按钮。
$f = "C:\novnc\vnc.html"
if (Test-Path $f) {
  $t = [System.IO.File]::ReadAllText($f)
  $js = @'
<script>
(function(){
  var noop = function(){ return Promise.resolve(); };
  if (HTMLElement.prototype.requestFullscreen) HTMLElement.prototype.requestFullscreen = noop;
  if (HTMLElement.prototype.webkitRequestFullscreen) HTMLElement.prototype.webkitRequestFullscreen = noop;
  if (Document.prototype.exitFullscreen) Document.prototype.exitFullscreen = noop;
  document.addEventListener('DOMContentLoaded', function(){
    var b = document.getElementById('fullscreenButton');
    if (b) { b.style.display = 'none'; }
  });
})();
</script>
'@
  if ($t -notmatch 'bbcr-fullscreen-guard') {
    $t = $t.Replace('</head>', "<!-- bbcr-fullscreen-guard -->" + $js + '</head>')
    [System.IO.File]::WriteAllText($f, $t)
    Write-Host "noVNC vnc.html 已注入全屏兜底"
  }
}
