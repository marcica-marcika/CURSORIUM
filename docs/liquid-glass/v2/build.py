import json,os,datetime
root=os.path.dirname(os.path.abspath(__file__));W,H=1040,640
NAMES=['克莱因蓝','黑白','朱砂','松石','香槟金','雾紫']
CSS='''body{margin:0}
[data-app] *{box-sizing:border-box}
[data-app] button,[data-app] select{font:inherit;color:inherit;background:none;border:0;padding:0;cursor:inherit}
[data-app] :focus-visible{outline:2px solid currentColor;outline-offset:2px;border-radius:6px}
.row{position:absolute;left:24px;width:992px;height:86px}
.k{position:relative;height:44px;display:flex;align-items:center;gap:8px;white-space:nowrap}
.k input{position:absolute;inset:0;width:100%;height:100%;margin:0;opacity:0;cursor:ew-resize}.k:focus-within{outline:2px solid currentColor;border-radius:6px}
.k b{font-weight:600;font-variant-numeric:tabular-nums}.k u{position:absolute;left:0;bottom:8px;height:1.5px;background:currentColor;text-decoration:none}'''
FRAG='''precision highp float;uniform sampler2D S;uniform vec2 R;uniform float K,D;uniform vec4 A,B;uniform vec2 V;
float box(vec2 p,vec4 b,float r){vec2 q=abs(p-b.xy)-b.zw+r;return length(max(q,0.))+min(max(q.x,q.y),0.)-r;}
float f(vec2 p){float a=box(p,A,min(30.,A.w)),b=B.z<1.?1e3:length((p-B.xy)/vec2(1.+V.x,1.+V.y))-B.z;float h=max(22.-abs(a-b),0.)/22.;return min(a,b)-h*h*5.5;}
vec3 tx(vec2 p){return texture2D(S,clamp(p/R,0.,1.)).rgb;}
void main(){vec2 p=vec2(gl_FragCoord.x,R.y*K-gl_FragCoord.y)/K;float d=f(p);vec3 c=tx(p);
 float s1=f(p-vec2(0.,11.)),s2=f(p-vec2(0.,3.));
 float sh=.10*exp(-pow(max(s1+10.,0.)/19.,2.))+.09*exp(-max(s2,0.)/2.5);c*=1.-sh*mix(1.,2.1,D);
 c+=mix(.05,.035,D)*exp(-pow((s1+3.)/4.,2.))*step(0.,d)*smoothstep(A.y,A.y+40.,p.y);
 if(d<1.){vec2 e=vec2(1.,0.);vec2 n=normalize(vec2(f(p+e)-f(p-e),f(p+e.yx)-f(p-e.yx))+1e-5);
  float w=17.,t=clamp(-d/w,0.,1.),q=1.-t,slope=q*q*q/sqrt(max(1.-q*q*q*q,.03));
  vec2 m=p;float lb=B.z<1.?0.:smoothstep(4.,-14.,length(p-B.xy)-B.z);m=mix(p,B.xy+(p-B.xy)/1.55,lb);
  vec2 o=n*min(slope,1.7)*14.;
  vec3 g=vec3(0.);for(int i=0;i<5;i++){float u=1.+(float(i)-2.)*.07;g+=vec3(tx(m+o*u*1.05).r,tx(m+o*u).g,tx(m+o*u*.95).b);}g*=.2;
  g=mix(g*.97+.045,g*1.05+.030,D);
  float li=dot(n,vec2(-.42,-.907));
  g*=1.-mix(.17,.30,D)*pow(q,7.)*(1.-.85*max(li,0.));
  g+=pow(q,4.)*mix(.08,.11,D)*pow(max(li,0.),2.);
  float ln=smoothstep(1.5,0.,abs(d+1.5));g+=ln*(pow(max(li,0.),6.)*.75+pow(max(-li,0.),10.)*.38);
  
  c=mix(c,g,smoothstep(.7,-.5,d));}
 gl_FragColor=vec4(c,1.);}'''
JS=r'''class Component extends DCLogic {
  componentDidMount() { this.boot(0); }
  componentWillUnmount() { cancelAnimationFrame(this.raf); if (this.ob) this.ob.disconnect(); }
  boot(tries) {
    const el = this.root.current || document.querySelector('[data-app]');
    if (!el) { if (tries < 40) setTimeout(() => this.boot(tries + 1), 50); return; }
    const W = 1040, H = 640, dark = __DARK__, TOP = 104, P = 72, X0 = 142, PX = 57;
    const ink = dark ? '#e6e7e9' : '#1b1d20', soft = dark ? '#a3a6ab' : '#5f6368', bg = dark ? '#232427' : '#e4e5e7';
    const C = [['#EEF2FF', '#B9C8FF', '#1F3FE0', '#0D1F8F', '#FF5A1F', '#4F74FF'], ['#FBFBFA', '#D4D5D8', '#4A4C52', '#24262A', '#D9381E', '#8E939C'], ['#FFE9E1', '#FFBFAE', '#D22A1A', '#8A120C', '#F2B233', '#F0553F'], ['#F3E3C3', '#D4AE72', '#0F6B56', '#063A30', '#E0A24A', '#22A887'], ['#FFF6DF', '#E9CD93', '#A9803A', '#5E4314', '#D9381E', '#CFA04A'], ['#F4ECFF', '#CDB5F5', '#6B43C4', '#3A1F7D', '#FFB03A', '#9A74F0']];
    const N = __NAMES__, RN = ['正常', '链接', '文本', '忙', '后台', '帮助', '精确', '移动', '禁止', '上下', '左右', '斜向', '反斜', '手写', '候选'];
    const font = "'Segoe UI Variable Text','Microsoft YaHei UI','PingFang SC',system-ui,sans-serif";
    const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;
    const K = Math.min(2, Math.max(1, window.devicePixelRatio || 1));
    const src = document.createElement('canvas'); src.width = W * K; src.height = H * K; const x = src.getContext('2d');
    const hand = (g, c, l, w, gl) => {
      const b = l * .74, half = (s, a, z, k) => { const q = g.createLinearGradient(0, 0, 0, l); q.addColorStop(0, a); if (k > 0 && k < 1) { q.addColorStop(Math.max(0, k - .14), a); q.addColorStop(k, '#fff'); q.addColorStop(Math.min(1, k + .14), z); } q.addColorStop(1, z); g.fillStyle = q; g.beginPath(); g.moveTo(0, 0); g.lineTo(s * w, b); g.lineTo(0, l); g.fill(); };
      half(-1, c[0], c[1], gl); half(1, c[2], c[3], gl - .2);
      g.beginPath(); g.moveTo(0, 0); g.lineTo(-w, b); g.lineTo(0, l); g.lineTo(w, b); g.closePath(); g.lineWidth = .7; g.lineJoin = 'round'; g.strokeStyle = 'rgba(20,20,24,.62)'; g.stroke();
    };
    const at = (g, px, py, a, fn) => { g.save(); g.translate(px, py); g.rotate(a); fn(); g.restore(); };
    const out = (g, c, a, l, w, gap) => at(g, 32, 32, a * Math.PI / 180, () => { g.translate(0, -gap - l); hand(g, c, l, w, 9); });
    const dot = (g, c, px, py, r) => { g.fillStyle = c[4]; g.beginPath(); g.arc(px, py, r, 0, 7); g.fill(); };
    const dial = (g, c, px, py, r, n, turn) => { for (let i = 0; i < n; i++) { const a = i * Math.PI * 2 / n, s = i % (n / 4) ? .84 : .74, b = (((turn * n - i) % n) + n) % n / n; g.globalAlpha = 1 - .62 * b; g.strokeStyle = c[5]; g.lineWidth = r * .1; g.beginPath(); g.moveTo(px + Math.sin(a) * r, py - Math.cos(a) * r); g.lineTo(px + Math.sin(a) * r * s, py - Math.cos(a) * r * s); g.stroke(); } g.globalAlpha = 1; at(g, px, py, turn * 6.2832, () => { g.translate(0, -r * .8); hand(g, c, r * 1.06, r * .15, 9); }); dot(g, c, px, py, r * .1); };
    const role = (g, i, c, gl, turn) => {
      const L = -.48;
      if (i === 0) at(g, 14, 6, L, () => hand(g, c, 54, 7.4, gl));
      else if (i === 1) { g.strokeStyle = c[4]; g.lineWidth = 2.2; g.beginPath(); g.arc(15, 12, 8, 0, 7); g.stroke(); at(g, 15, 12, L, () => hand(g, c, 50, 7, 9)); }
      else if (i === 2) { out(g, c, 0, 26, 3, 0); out(g, c, 180, 26, 3, 0); }
      else if (i === 3) dial(g, c, 32, 32, 25, 12, turn);
      else if (i === 4) { at(g, 8, 6, L, () => hand(g, c, 50, 7, 9)); dial(g, c, 47, 16, 13, 8, turn); }
      else if (i === 5) { at(g, 8, 6, L, () => hand(g, c, 50, 7, 9)); g.strokeStyle = c[4]; g.lineWidth = 3.6; g.lineCap = 'round'; g.beginPath(); g.moveTo(40, 14); g.bezierCurveTo(40, 5, 55, 5, 55, 14); g.bezierCurveTo(55, 20.5, 47.5, 20, 47.5, 27); g.stroke(); g.lineCap = 'butt'; dot(g, c, 47.5, 34, 2.3); }
      else if (i === 6) { [0, 90, 180, 270].forEach((a) => out(g, c, a + 180, 22, 2.8, 4)); dot(g, c, 32, 32, 1.7); }
      else if (i === 7) { [0, 90, 180, 270].forEach((a) => out(g, c, a, 20, 5.4, 5)); dot(g, c, 32, 32, 2.2); }
      else if (i === 8) { g.strokeStyle = c[4]; g.lineWidth = 4.6; g.beginPath(); g.arc(32, 32, 21, 0, 7); g.stroke(); at(g, 32, 32, -Math.PI / 4, () => { g.translate(0, -21); hand(g, c, 42, 5, 9); }); }
      else if (i < 13) { const a = [0, 90, -45, 45][i - 9]; out(g, c, a, 24, 6, 2); out(g, c, a + 180, 24, 6, 2); }
      else if (i === 13) at(g, 10, 54, -2.356, () => hand(g, c, 58, 6.6, 9));
      else at(g, 32, 5, 0, () => hand(g, c, 54, 8, 9));
    };
    let sel = __SEL__, drag = null, mx = -200, my = -200, inside = false, mode = 0, trail = [], hits = [];
    const val = { len: 150, dur: 300 }, q = (s) => el.querySelector(s), rowY = (i) => TOP + P * i + P / 2;
    const rod = { y: rowY(sel), vy: 0, h: 42, vh: 0 }, lens = { x: 700, y: 300, r: 0, vr: 0, vx: 0, vy: 0 };
    const cursor = () => { const c = document.createElement('canvas'); c.width = c.height = 64; const g = c.getContext('2d'); g.translate(-6, -2); role(g, 0, C[sel], 9, 0); el.style.cursor = 'url(' + c.toDataURL() + ') 8 4, default'; };
    const pick = (i) => { sel = i; [...el.querySelectorAll('[data-row]')].forEach((b, j) => b.setAttribute('aria-pressed', String(j === i))); q('[data-now]').textContent = N[i]; cursor(); };
    const pos = (e) => { const r = el.getBoundingClientRect(), k = r.width / W; return [(e.clientX - r.left) / k, (e.clientY - r.top) / k]; };
    el.addEventListener('pointermove', (e) => { [mx, my] = pos(e); inside = my > TOP - 34 && my < TOP + P * 6 + 10 && mx > 24 && mx < W - 24; trail.push([mx, my, performance.now()]); if (drag) { drag.m = drag.m || Math.abs(my - drag.y0) > 4; } });
    el.addEventListener('pointerleave', () => { inside = false; });
    el.addEventListener('pointerdown', (e) => { [mx, my] = pos(e); if (mode !== 2) hits.push([mx, my, performance.now()]); if (Math.abs(my - rod.y) < 42 && e.target.closest('[data-row]')) { drag = { off: rod.y - my, y0: my, m: false }; } });
    const drop = () => { if (drag && drag.m) { pick(Math.max(0, Math.min(5, Math.round((my + drag.off - TOP - P / 2) / P)))); this.skip = performance.now(); } drag = null; };
    window.addEventListener('pointerup', drop); window.addEventListener('pointercancel', drop);
    el.addEventListener('click', (e) => { const b = e.target.closest('button'); if (!b) return; if (b.dataset.row && performance.now() - (this.skip || -999) > 80) pick(+b.dataset.row); const L = { click: ['刻度', '圆环', '关'], size: ['64', '96', '48'], boot: ['开', '关'] }, n = b.dataset.cyc; if (n) { const t = b.querySelector('b'), i = (L[n].indexOf(t.textContent) + 1) % L[n].length; t.textContent = L[n][i]; if (n === 'click') mode = i; } if (calm) frame(performance.now()); });
    const bar = (i) => { val[i.name] = +i.value; const k = i.parentNode; k.querySelector('b').textContent = i.value; k.querySelector('u').style.width = (i.value - i.min) / (i.max - i.min) * 100 + '%'; };
    el.querySelectorAll('input').forEach((i) => { bar(i); i.addEventListener('input', () => bar(i)); });
    pick(sel);
    const cv = q('canvas'); cv.width = W * K; cv.height = H * K;
    const gl = cv.getContext('webgl', { antialias: false }), U = {};
    if (gl) {
      const pr = gl.createProgram(); [[gl.VERTEX_SHADER, 'attribute vec2 a;void main(){gl_Position=vec4(a,0.,1.);}'], [gl.FRAGMENT_SHADER, __FRAG__]].forEach(([t, s]) => { const o = gl.createShader(t); gl.shaderSource(o, s); gl.compileShader(o); if (!gl.getShaderParameter(o, gl.COMPILE_STATUS)) console.error(gl.getShaderInfoLog(o)); gl.attachShader(pr, o); });
      gl.linkProgram(pr); gl.useProgram(pr); gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer()); gl.bufferData(gl.ARRAY_BUFFER, new Float32Array([-1, -1, 3, -1, -1, 3]), gl.STATIC_DRAW); const a = gl.getAttribLocation(pr, 'a'); gl.enableVertexAttribArray(a); gl.vertexAttribPointer(a, 2, gl.FLOAT, false, 0, 0);
      gl.bindTexture(gl.TEXTURE_2D, gl.createTexture()); [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]].forEach(([k, v]) => gl.texParameteri(gl.TEXTURE_2D, k, v));
      ['R', 'K', 'D', 'A', 'B', 'V'].forEach((n) => { U[n] = gl.getUniformLocation(pr, n); }); gl.viewport(0, 0, cv.width, cv.height); gl.uniform2f(U.R, W, H); gl.uniform1f(U.K, K); gl.uniform1f(U.D, dark ? 1 : 0);
    }
    const sheet = (now) => {
      const t = now / 1000; x.setTransform(K, 0, 0, K, 0, 0); x.fillStyle = bg; x.fillRect(0, 0, W, H);
      x.textBaseline = 'middle'; x.font = '12px ' + font; x.fillStyle = soft; x.textAlign = 'center';
      RN.forEach((n, i) => x.fillText(n, X0 + PX * i + 24, 76));
      for (let r = 0; r < 6; r++) {
        const near = Math.max(0, 1 - Math.abs(rod.y - rowY(r)) / 60), e = near * near * (3 - 2 * near), on = r === sel && !calm;
        x.textAlign = 'left'; x.font = (r === sel ? '600 ' : '') + '14px ' + font; x.fillStyle = r === sel ? ink : soft; x.fillText(N[r], 48, rowY(r));
        for (let i = 0; i < 15; i++) { const s = (44 + 14 * e) / 64; x.save(); x.translate(X0 + PX * i + 24, rowY(r)); x.scale(s, s); x.translate(-32, -32); role(x, i, C[r], on ? (t % 4) / 1.6 * 1.6 - .2 : 9, on ? (t / 2) % 1 : .12); x.restore(); }
      }
      trail = trail.filter((p) => now - p[2] < val.dur); let g = 0; x.lineCap = 'round'; x.strokeStyle = C[sel][5];
      for (let i = trail.length - 1; i > 0; i--) { const a = trail[i], b = trail[i - 1]; g += Math.hypot(a[0] - b[0], a[1] - b[1]); if (g > val.len) break; const k = (1 - g / val.len) * (1 - (now - b[2]) / val.dur); x.globalAlpha = .85 * k; x.lineWidth = .4 + 2.4 * k; x.beginPath(); x.moveTo(a[0], a[1]); x.lineTo(b[0], b[1]); x.stroke(); }
      x.lineCap = 'butt'; hits = hits.filter((h) => now - h[2] < 420);
      hits.forEach(([hx, hy, t0]) => { const u = (now - t0) / 420, r = 30 * (.62 + .38 * (1 - Math.pow(1 - u, 4))); x.lineWidth = 2; if (mode === 1) { x.globalAlpha = 1 - u; x.beginPath(); x.arc(hx, hy, r, 0, 7); x.stroke(); return; } for (let i = 0; i < 12; i++) { const a = i * Math.PI / 6, s = i % 3 ? .84 : .74; x.globalAlpha = Math.max(0, Math.min(1, Math.min(1, u * 3.2 - i / 16) * (1 - u) * 1.6)); x.strokeStyle = C[sel][i ? 5 : 4]; x.beginPath(); x.moveTo(hx + Math.sin(a) * r, hy - Math.cos(a) * r); x.lineTo(hx + Math.sin(a) * r * s, hy - Math.cos(a) * r * s); x.stroke(); } });
      x.globalAlpha = 1;
    };
    let last = performance.now();
    const frame = (now) => {
      const dt = Math.min(.032, (now - last) / 1000) / 2; last = now;
      const ty = drag && drag.m ? Math.max(rowY(0) - 14, Math.min(rowY(5) + 14, my + drag.off)) : rowY(sel);
      const cx = X0 + PX * Math.max(0, Math.min(14, Math.round((mx - X0 - 24) / PX))) + 24, cy = rowY(Math.max(0, Math.min(5, Math.round((my - TOP - P / 2) / P)))), gx = cx + (mx - cx) * .22, gy = cy + (my - cy) * .22;
      const show = inside && mx > X0 - 10 && !drag && Math.abs(cy - rod.y) > 40 ? 41 : 0;
      if (calm) { rod.y = ty; lens.r = show; lens.x = gx; lens.y = gy; } else for (let i = 0; i < 2; i++) {
        rod.vy += ((ty - rod.y) * 230 - rod.vy * 23) * dt; rod.y += rod.vy * dt;
        const th = 40 + Math.min(9, Math.abs(rod.vy) * .012); rod.vh += ((th - rod.h) * 300 - rod.vh * 17) * dt; rod.h += rod.vh * dt;
        lens.vr += ((show - lens.r) * 240 - lens.vr * 22) * dt; lens.r += lens.vr * dt;
        if (lens.r < 2) { lens.x = gx; lens.y = gy; lens.vx = lens.vy = 0; }
        lens.vx += ((gx - lens.x) * 300 - lens.vx * 26) * dt; lens.x += lens.vx * dt; lens.vy += ((gy - lens.y) * 300 - lens.vy * 26) * dt; lens.y += lens.vy * dt;
      }
      sheet(now);
      if (!gl) { const g = cv.getContext('2d'); g.drawImage(src, 0, 0); return; }
      gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGB, gl.RGB, gl.UNSIGNED_BYTE, src);
      gl.uniform4f(U.A, W / 2, rod.y, W / 2 - 24 - (rod.h - 40) * .6, rod.h); gl.uniform4f(U.B, lens.x, lens.y, Math.max(0, lens.r), 0);
      const sx = Math.max(-.12, Math.min(.12, (Math.abs(lens.vx) - Math.abs(lens.vy)) * .00012)); gl.uniform2f(U.V, sx, -sx); gl.drawArrays(gl.TRIANGLES, 0, 3);
    };
    this.frame = frame; this.demo = (a, b) => { mx = a; my = b; inside = true; };
    let vis = true; this.ob = new IntersectionObserver((r) => { vis = r[0].isIntersecting; }); this.ob.observe(el);
    const loop = (now) => { if (vis) frame(now); this.raf = requestAnimationFrame(loop); };
    if (calm) { frame(performance.now()); el.addEventListener('pointermove', () => frame(performance.now())); el.addEventListener('input', () => frame(performance.now())); } else this.raf = requestAnimationFrame(loop);
  }
  renderVals() { this.root = this.root || { current: null }; return { root: this.root }; }
}'''
import v3,flip
JS=flip.flip(v3.apply(JS))
def page(title,dark,sel,fam):
    ink,bg=('#e6e7e9','#232427') if dark else ('#1b1d20','#e4e5e7')
    js=JS.replace('__DARK__','true' if dark else 'false').replace('__SEL__',str(sel)).replace('__FAM0__',str(fam)).replace('__FAM__',json.dumps(v3.FAM,ensure_ascii=False)).replace('__ATL__',json.dumps(v3.ATL)).replace('__NAMES__',json.dumps(NAMES,ensure_ascii=False)).replace('__FRAG__',json.dumps(FRAG))
    rows=''.join(f'<button type="button" class="row" data-row="{i}" aria-label="换成{n[0]}" style="top: {104+86*i}px"></button>' for i,n in enumerate(v3.FAM))
    fams=''.join(f'<button type="button" data-col="{i}">{n}</button>' for i,n in enumerate(NAMES))
    num=lambda n,k,v,lo,hi,u:f'<label class="k"><span>{n}</span><b>{v}</b><span>{u}</span><u></u><input type="range" name="{k}" min="{lo}" max="{hi}" value="{v}"></label>'
    cyc=lambda n,k,v:f'<button type="button" class="k" data-cyc="{k}"><span>{n}</span><b>{v}</b></button>'
    wb=lambda l,d:f'<button type="button" aria-label="{l}" style="width: 46px; height: 40px"><svg width="10" height="10" viewBox="0 0 10 10" aria-hidden="true"><path d="{d}" stroke="currentColor" stroke-width="1" fill="none"></path></svg></button>'
    return f'''<!doctype html>
<html lang="zh-CN">
<head>
<meta charset="utf-8">
<title>{title}</title>
<script src="./support.js"></script>
</head>
<body>
<x-dc>
<helmet>
<style>
{CSS}
</style>
</helmet>
<div data-app="1" ref="{{{{root}}}}" style="position: relative; width: {W}px; height: {H}px; overflow: hidden; background: {bg}; color: {ink}; font-family: 'Segoe UI Variable Text', 'Microsoft YaHei UI', 'PingFang SC', system-ui, sans-serif; font-size: 14px; user-select: none; touch-action: none">
<canvas aria-hidden="true" style="position: absolute; inset: 0; width: {W}px; height: {H}px"></canvas>
<div role="group" aria-label="颜色" style="position: absolute; left: 48px; top: 14px; display: flex; gap: 20px; font-size: 14px; line-height: 32px">{fams}</div>
<div style="position: absolute; right: 0; top: 0; display: flex">{wb('最小化','M0 5.5H10')}{wb('关闭','M0 0L10 10M10 0L0 10')}</div>
{rows}
<div style="position: absolute; left: 48px; right: 48px; top: 568px; display: flex; justify-content: space-between">{num('拖尾','len',150,0,360,'像素')}{num('停留','dur',300,80,900,'毫秒')}{cyc('点击','click','刻度')}{cyc('大小','size','64')}{cyc('开机启动','boot','开')}<button type="button" class="k">还原 Windows 指针</button></div>
</div>
</x-dc>
<script type="text/x-dc" data-dc-script data-props='{{"$preview":{{"width":{W},"height":{H}}}}}'>
{js}
</script>
</body>
</html>
'''
F=[('Main','第二版 · 浅色',0,0,0),('Dark','第二版 · 深色',1,5,1)]
for f,t,d,s,fam in F: open(f'{root}/project/{f}.dc.html','w',encoding='utf-8',newline='\n').write(page(t,d,s,fam))
for f,*_ in F:
    s=open(f'{root}/project/{f}.dc.html',encoding='utf-8').read();b=s[s.index('</helmet>')+9:s.index('</x-dc>')].replace('ref="{{root}}"','');j=s[s.index('data-dc-script'):];j=j[j.index('>')+1:j.index('</script>')]
    open(f'{root}/check-{f}.html','w',encoding='utf-8').write(f'<!doctype html><meta charset=utf-8><style>{CSS}</style>{b}<script>class DCLogic{{}}\n{j}\nconst c=new Component();c.renderVals();c.componentDidMount();const m=location.hash.slice(1).split(",");if(m.length>1)c.demo(+m[0],+m[1]);</script>')
