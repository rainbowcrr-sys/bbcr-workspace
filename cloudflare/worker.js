const PREFIX = '/windows-actions';
const ORIGIN = 'https://windows-actions.rainbowcrrsys.de5.net';

// 把 /windows-actions/ 前缀剥掉后转发到隧道子域，并把页面里所有根相对链接
// 自动补回前缀，保证桌面里点任何链接都不会跳出代理路径。
export default {
  async fetch(request) {
    const url = new URL(request.url);
    if (!url.pathname.startsWith(PREFIX)) {
      return new Response('Not found', { status: 404 });
    }
    const p = url.pathname.slice(PREFIX.length) || '/';
    const target = new URL(p + url.search, ORIGIN);
    const req = new Request(target, request);
    req.headers.set('Host', new URL(ORIGIN).host);
    const res = await fetch(req);
    const ct = res.headers.get('content-type') || '';
    if (!ct.includes('text/html')) return res;
    const fix = (e, a) => {
      const v = e.getAttribute(a);
      if (v && v.startsWith('/') && !v.startsWith(PREFIX)) e.setAttribute(a, PREFIX + v);
    };
    return new HTMLRewriter()
      .on('a',      { element(e) { fix(e, 'href'); } })
      .on('link',   { element(e) { fix(e, 'href'); } })
      .on('script', { element(e) { fix(e, 'src'); } })
      .on('img',    { element(e) { fix(e, 'src'); } })
      .on('form',   { element(e) { fix(e, 'action'); } })
      .transform(new Response(res.body, res));
  }
};
