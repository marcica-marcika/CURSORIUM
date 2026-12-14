import json,math,datetime,os
root=os.path.dirname(os.path.abspath(__file__))
W,H=1200,780
P=[('克莱因蓝','#EEF2FF','#B9C8FF','#1F3FE0','#0D1F8F','#FF5A1F','#2140d8','#0c1c86'),
('黑白','#FBFBFA','#D4D5D8','#4A4C52','#24262A','#FF5238','#4b4e57','#1d1f24'),
('朱砂','#FFE9E1','#FFBFAE','#D22A1A','#8A120C','#F2B233','#bf2a1b','#640c08'),
('松石','#F3E3C3','#D4AE72','#0F6B56','#063A30','#E0A24A','#0f6a56','#04302a'),
('香槟金','#FFF6DF','#E9CD93','#A9803A','#5E4314','#FF5B3A','#8b6729','#3e2b0c'),
('雾紫','#F4ECFF','#CDB5F5','#6B43C4','#3A1F7D','#FFB03A','#6a45be','#2a1562')]
def kite(x,y,ang,l,w):
    a=math.radians(ang);c,s=math.cos(a),math.sin(a);q=lambda u,v:f'{x+u*c-v*s:.1f},{y+u*s+v*c:.1f}'
    t,L,B,R=q(0,0),q(-w,l*.74),q(0,l),q(w,l*.74)
    return f'<path d="M{t}L{L}L{B}Z" fill="var(--a)"></path><path d="M{t}L{R}L{B}Z" fill="var(--b)"></path>'
def out(angs,l,w,g):
    r=''
    for d in angs:
        a=math.radians(d);r+=kite(32+math.sin(a)*(g+l),32-math.cos(a)*(g+l),d,l,w)
    return r
LEAN=-27.5
def ticks(x,y,r,n):
    return ''.join(f'<path d="M{x+math.sin(i*6.2832/n)*r:.1f},{y-math.cos(i*6.2832/n)*r:.1f}L{x+math.sin(i*6.2832/n)*r*.82:.1f},{y-math.cos(i*6.2832/n)*r*.82:.1f}" stroke="var(--a)" stroke-width="{r*.1:.1f}"></path>' for i in range(n))
dot=lambda r:f'<circle cx="32" cy="32" r="{r}" fill="var(--c)"></circle>'
ROLES=[('正常选择',kite(16,8,LEAN,52,8)),('链接',f'<circle cx="18" cy="14" r="8" fill="none" stroke="var(--c)" stroke-width="2.6"></circle>'+kite(18,14,LEAN,46,7)),('文本',out([0,180],26,3.6,0)),
('忙',ticks(32,32,26,12)+kite(32,11,0,27,4)+dot(3)),('后台运行',kite(8,10,LEAN,50,7)+ticks(47,18,13,8)+kite(47,8,0,13,2.2)),('帮助',kite(8,8,LEAN,50,7)+'<path d="M40,16C40,7 55,7 55,16C55,22 47.5,22 47.5,29" fill="none" stroke="var(--c)" stroke-width="3.6" stroke-linecap="round"></path><circle cx="47.5" cy="36" r="2.4" fill="var(--c)"></circle>'),
('精确',out([0,90,180,270],22,3.2,4)+dot(2)),('移动',out([0,90,180,270],20,5.6,5)+dot(2.4)),('不可用','<circle cx="32" cy="32" r="21" fill="none" stroke="var(--c)" stroke-width="4.6"></circle>'+kite(17,17,-45,42,5)),
('上下',out([0,180],24,6,2)),('左右',out([90,270],24,6,2)),('斜向',out([-45,135],24,6,2)),('反斜向',out([45,225],24,6,2)),('手写',kite(10,54,-135,56,6.6)),('候选',kite(32,5,0,54,8))]
roles=''.join(f'<button type="button" class="r" data-role="{i}" aria-label="{n}"><svg viewBox="0 0 64 64" width="46" height="46" aria-hidden="true">{s}</svg><span>{n}</span></button>' for i,(n,s) in enumerate(ROLES))
drops=''.join(f'<button type="button" class="d" data-color="{i}" aria-label="{p[0]}" style="left: {i*66}px"><svg viewBox="0 0 64 64" width="40" height="40" aria-hidden="true"><path d="M16,8L30.1,47.6L40,54Z" fill="{p[1]}"></path><path d="M16,8L44.3,40.2L40,54Z" fill="{['#4a6bff','#777b85','#e8402c','#1f9c7e','#b98a3e','#8a63e6'][i]}"></path></svg></button>' for i,p in enumerate(P))
def slider(id,n,v,lo,hi,u):
    return f'<div class="s"><label for="{id}">{n}</label><output id="{id}o">{v} {u}</output><input id="{id}" type="range" min="{lo}" max="{hi}" value="{v}" data-u="{u}"></div>'
def seg(g,n,opts,on):
    return f'<div class="g"><p>{n}</p><div class="o">'+''.join(f'<button type="button" data-seg="{g}" data-v="{i}" aria-pressed="{"true" if i==on else "false"}">{o}</button>' for i,o in enumerate(opts))+'</div></div>'
def sw(id,n,sub,on):
    return f'<button type="button" class="w" data-sw="{id}" aria-pressed="{"true" if on else "false"}"><span><b>{n}</b><i>{sub}</i></span><em></em></button>'
CSS='''body{margin:0}
[data-app] *{box-sizing:border-box}
[data-app] button{font:inherit;color:inherit;background:none;border:0;padding:0;cursor:pointer;position:relative}
[data-app] button:focus-visible,[data-app] input:focus-visible{outline:2px solid #fff;outline-offset:3px;border-radius:14px}
.t{position:absolute;top:22px;left:420px;width:360px;height:52px;display:grid;grid-template-columns:repeat(3,1fr);font-size:16px;font-weight:600}
.d{position:absolute!important;top:0;width:66px;height:66px;display:grid;place-items:center}.d svg{transition:transform .5s cubic-bezier(.2,1.6,.4,1)}.d[aria-pressed=true] svg{transform:scale(1.35)}
.p{position:absolute;opacity:0;visibility:hidden;transition:opacity .18s,visibility .18s}.p.on{opacity:1;visibility:visible;transition:opacity .35s .22s,visibility 0s .22s}
.r{display:grid;justify-items:center;gap:6px;padding:8px 0!important;font-size:13px}.r svg{transition:transform .45s cubic-bezier(.2,1.7,.4,1)}.r:hover svg{transform:scale(1.28)}
.s{display:grid;grid-template-columns:1fr auto;row-gap:2px;font-size:15px}.s output{font-variant-numeric:tabular-nums}.s input{grid-column:1/3;width:100%;height:36px;margin:0;appearance:none;background:none;cursor:pointer}
.s input::-webkit-slider-runnable-track{height:8px;border-radius:4px;background:rgba(255,255,255,.3)}.s input::-webkit-slider-thumb{appearance:none;width:40px;height:26px;margin-top:-9px;border-radius:13px;background:linear-gradient(#fff,#ffffffb0);box-shadow:0 3px 10px #0005,inset 0 -2px 4px #0002}
.g p{margin:0 0 8px;font-size:15px}.o{display:flex;gap:8px}.o button{flex:1;height:44px;border-radius:22px;background:rgba(255,255,255,.14);font-size:15px}.o button[aria-pressed=true]{background:linear-gradient(#fff,#ffffffd0);box-shadow:0 4px 14px #0003,inset 0 -3px 6px #0001;color:#14161c;font-weight:600}
.w{display:flex;justify-content:space-between;align-items:center;gap:20px;min-height:64px;text-align:left}.w b{display:block;font-size:17px;font-weight:600}.w i{font-style:normal;font-size:14px}.w em{flex:none;width:64px;height:34px;border-radius:17px;background:rgba(255,255,255,.24);position:relative;transition:background .3s}.w em::after{content:"";position:absolute;left:3px;top:3px;width:34px;height:28px;border-radius:14px;background:#fff;box-shadow:0 2px 6px #0004;transition:left .45s cubic-bezier(.3,1.6,.5,1)}.w[aria-pressed=true] em{background:var(--c)}.w[aria-pressed=true] em::after{left:27px}
@media(prefers-reduced-motion:reduce){[data-app] *{transition:none!important}}'''
FRAG=r'''precision highp float;uniform vec2 R;uniform float K,T,G;uniform vec4 B[7];uniform float Q[7];uniform vec3 ga,gb,ca,ca2,cb,cb2,cc;uniform vec2 M;uniform vec4 C;uniform vec2 L[24];uniform float LW,TI;
float box(vec2 p,vec4 b,float r){vec2 q=abs(p-b.xy)-b.zw+r;return length(max(q,0.))+min(max(q.x,q.y),0.)-r;}
float sm(float a,float b,float k){float h=max(k-abs(a-b),0.)/k;return min(a,b)-h*h*k*.25;}
vec3 scene(vec2 p){
 vec3 c=mix(ga,gb,smoothstep(0.,1.,(p.x*.35+p.y)/1100.));
 c+=.10*ga*smoothstep(520.,0.,length(p-vec2(330.,180.)));
 vec2 q=p-vec2(470.,400.);float r=length(q),a=atan(q.x,-q.y),s=6.2831853/60.,i=floor(a/s+.5),big=step(abs(mod(i+.5,5.)-.5),.1),d=abs(a-i*s)*r;
 float tk=smoothstep(mix(1.3,3.6,big)+.7,mix(1.3,3.6,big)-.7,d)*smoothstep(1.,0.,abs(r-mix(372.,361.,big))-mix(10.,20.,big));
 float lit=mod(a/6.2831853-T*.05,1.);c=mix(c,mix(ca2,vec3(1.),.2),tk*(.28+.6*pow(lit,3.)));
 vec2 o=p-M;float cs=cos(.48),sn=sin(.48);vec2 h=vec2(o.x*cs-o.y*sn,o.x*sn+o.y*cs);
 float l=690.,w=100.,hb=l*.74,e=h.y<hb?w*h.y/hb:w*(l-h.y)/(l-hb);
 vec2 sh=h-vec2(26.,22.);float es=sh.y<hb?w*sh.y/hb:w*(l-sh.y)/(l-hb);c*=1.-.42*smoothstep(16.,-22.,abs(sh.x)-es)*step(0.,sh.y)*step(sh.y,l);
 float y=h.y/l,g=exp(-pow((y-G)*7.,2.)),g2=exp(-pow((y-G+.16)*7.,2.));
 vec3 f=h.x<0.?mix(ca,ca2,y)+g*.25:mix(cb2*.95,cb2*.42,y)+g2*.6*ca2+.55*ca2*smoothstep(7.,0.,e-h.x)*(1.-.6*y);
 c=mix(c,f,smoothstep(.8,-.8,abs(h.x)-e)*step(0.,h.y)*step(h.y,l));
 if(LW>0.){float tm=0.;for(int k=1;k<24;k++){vec2 A=L[k-1],D=L[k]-A,v=p-A;float t=clamp(dot(v,D)/max(dot(D,D),.01),0.,1.),u=(float(k)+t)/24.;tm=max(tm,smoothstep(.8,-.8,length(v-D*t)-LW*u)*u);}c=mix(c,vec3(1.),tm);}
 return c;}
float field(vec2 p){float d=1e4;for(int i=0;i<7;i++){if(B[i].z>0.)d=sm(d,box(p,B[i],Q[i]),i==0?1.:26.);}return d;}
void main(){vec2 p=vec2(gl_FragCoord.x,R.y*K-gl_FragCoord.y)/K;float d=field(p);vec3 c;
 if(d>1.2){c=scene(p);c*=1.-.30*exp(-max(field(p-vec2(0.,12.)),0.)/16.);}
 else{vec2 e=vec2(1.,0.);vec2 n=normalize(vec2(field(p+e)-field(p-e),field(p+e.yx)-field(p-e.yx))+1e-5);
  float t=clamp(-d/34.,0.,1.),z=sqrt(1.-(1.-t)*(1.-t)),b=1.-z;vec2 o=-n*b*96.;float f=3.5*z+.6;
  c=vec3(0.);for(int i=0;i<6;i++){float a=float(i)*1.0472+.5;vec2 j=vec2(cos(a),sin(a))*f;c+=vec3(scene(p+o*1.14+j).r,scene(p+o+j).g,scene(p+o*.88+j).b);}c/=6.;
  c=mix(c,mix(ga,gb,.75)*.62,TI*smoothstep(0.,.8,z));
  float li=dot(n,normalize(vec2(-.5,-.86)));float rim=smoothstep(3.2,.4,abs(-d-1.2));
  c+=rim*(.16+.75*pow(max(li,0.),2.)+.42*pow(max(-li,0.),3.));c+=.26*b*b*max(li,0.)+.10*b*b*max(-li,0.)+.07*smoothstep(1.,0.,z);
  float i1=box(p,C,min(C.z,C.w));if(C.z>0.&&i1<1.){float u=clamp(-i1/14.,0.,1.);c=mix(c,c*1.15+vec3(.20),smoothstep(1.,-1.,i1));c+=smoothstep(2.2,.2,abs(i1+1.))*(.2+.5*max(li,0.))+.12*(1.-u)*step(i1,0.);}
  c=mix(scene(p),c,smoothstep(1.2,-.4,d));}
 for(int k=0;k<1;k++){}
 gl_FragColor=vec4(c,1.);}'''
JS='''class Component extends DCLogic {
  componentDidMount() { this.boot(0); }
  componentWillUnmount() { cancelAnimationFrame(this.raf); if (this.ro) this.ro.disconnect(); }
  boot(n) {
    const el = this.root.current || document.querySelector('[data-app]');
    if (!el) { if (n < 40) setTimeout(() => this.boot(n + 1), 50); return; }
    const P = __P__, $ = (s) => [...el.querySelectorAll(s)], cv = el.querySelector('canvas');
    const hex = (h) => [1, 3, 5].map((i) => parseInt(h.slice(i, i + 2), 16) / 255);
    const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;
    let tab = __TAB__, col = __COL__, len = 150, rad = 30, clicks = [], mx = 250, my = 560, over = false, seen = performance.now() - 9e3;
    const layout = () => [
      [600, 48, 186, 31, 31], [330 + 0, 709, 0, 0, 0],
      tab === 0 ? [1000, 362, 164, 254, 46] : tab === 1 ? [970, 362, 194, 254, 46] : [860, 362, 304, 254, 48],
      [1000, 709, 164, 35, 35], [1122, 48, 54, 27, 27], [0, 0, 0, 0, 1], [0, 0, 0, 0, 1]];
    const dock = () => [[560, 709, 224, 36, 36], [395 + col * 66, 709, 41, 41, 41]];
    const target = () => { const a = layout(), d = dock(); a[1] = d[0]; a[5] = d[1]; a[6] = over ? [mx, my, 34, 34, 34] : [mx, my, .01, .01, .01]; a[7] = [480 + tab * 120, 48, 58, 23, 23]; return a; };
    const S = target().map((b) => b.map((v) => ({ v, s: 0 })));
    const cur = [1, 2, 3, 4, 5, 6, 7].map((i) => hex(P[col][i]));
    const paint = () => {
      const p = P[col]; el.style.setProperty('--a', p[1]); el.style.setProperty('--b', ['#6d8bff', '#8d919b', '#ff6a55', '#35b594', '#c99a4c', '#a47cf5'][col]); el.style.setProperty('--c', p[5]);
      el.querySelector('[data-name]').textContent = p[0];
      $('[data-color]').forEach((b) => b.setAttribute('aria-pressed', String(+b.dataset.color === col)));
      $('[data-tab]').forEach((b) => b.setAttribute('aria-pressed', String(+b.dataset.tab === tab)));
      $('[data-pane]').forEach((b) => b.classList.toggle('on', +b.dataset.pane === tab));
    };
    el.addEventListener('click', (e) => {
      const b = e.target.closest('button');
      if (!b) { const r = el.getBoundingClientRect(), k = r.width / __W__; clicks.push([(e.clientX - r.left) / k, (e.clientY - r.top) / k, performance.now()]); return; }
      const d = b.dataset;
      if (d.color) col = +d.color; if (d.tab) tab = +d.tab;
      if (d.seg) $('[data-seg="' + d.seg + '"]').forEach((x) => x.setAttribute('aria-pressed', String(x === b)));
      if (d.sw) b.setAttribute('aria-pressed', String(b.getAttribute('aria-pressed') !== 'true'));
      if (d.use) { const t = b.querySelector('span'); t.textContent = '已换上'; setTimeout(() => { t.textContent = '换上这一枚'; }, 1600); }
      paint(); if (calm) draw(performance.now());
    });
    el.addEventListener('input', (e) => { const i = e.target; el.querySelector('#' + i.id + 'o').textContent = i.value + ' ' + i.dataset.u; if (i.id === 'len') len = +i.value; if (i.id === 'rad') rad = +i.value; });
    el.addEventListener('pointermove', (e) => { const r = el.getBoundingClientRect(), k = r.width / __W__; mx = (e.clientX - r.left) / k; my = (e.clientY - r.top) / k; over = !e.target.closest('button,[data-pane]'); seen = performance.now(); });
    el.addEventListener('pointerleave', () => { over = false; });
    paint();
    const gl = cv.getContext('webgl', { antialias: false, preserveDrawingBuffer: true });
    if (!gl) { el.style.background = P[col][6]; $('[data-fallback]').forEach((x) => { x.style.background = 'rgba(10,14,40,.45)'; }); return; }
    const pr = gl.createProgram(), sh = (t, s) => { const o = gl.createShader(t); gl.shaderSource(o, s); gl.compileShader(o); if (!gl.getShaderParameter(o, gl.COMPILE_STATUS)) console.error(gl.getShaderInfoLog(o)); gl.attachShader(pr, o); };
    sh(gl.VERTEX_SHADER, 'attribute vec2 a;void main(){gl_Position=vec4(a,0.,1.);}'); sh(gl.FRAGMENT_SHADER, __FRAG__); gl.linkProgram(pr); gl.useProgram(pr);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer()); gl.bufferData(gl.ARRAY_BUFFER, new Float32Array([-1, -1, 3, -1, -1, 3]), gl.STATIC_DRAW); gl.enableVertexAttribArray(0); gl.bindAttribLocation(pr, 0, 'a'); gl.vertexAttribPointer(gl.getAttribLocation(pr, 'a'), 2, gl.FLOAT, false, 0, 0);
    const U = {}; ['R', 'K', 'T', 'G', 'B', 'Q', 'ga', 'gb', 'ca', 'ca2', 'cb', 'cb2', 'cc', 'M', 'C', 'L', 'LW', 'TI'].forEach((n2) => { U[n2] = gl.getUniformLocation(pr, n2); });
    const ov = el.querySelector('[data-ticks]');
    const K = Math.min(1.5, Math.max(1, window.devicePixelRatio || 1)); cv.width = __W__ * K; cv.height = __H__ * K; gl.viewport(0, 0, cv.width, cv.height);
    let last = performance.now(); const path = (t) => [250 + 150 * Math.cos(t * 1.7), 330 + 120 * Math.sin(t * 3.4)];
    const draw = (now) => {
      const dt = Math.min(.033, (now - last) / 1000); last = now; const t = now / 1000, g = target();
      S.forEach((b, i) => b.forEach((q, j) => { if (calm) { q.v = g[i][j]; return; } const st = i === 6 ? 260 : 190, dm = i === 2 ? 21 : 16; for (let k = 0; k < 2; k++) { q.s += ((g[i][j] - q.v) * st - q.s * dm) * dt / 2; q.v += q.s * dt / 2; } }));
      P[col].slice(1).forEach((h, i) => hex(h).forEach((v, j) => { cur[i][j] += (v - cur[i][j]) * (calm ? 1 : Math.min(1, dt * 7)); }));
      const B = [], Q = []; for (let i = 0; i < 7; i++) { const b = S[i].map((q) => q.v), w = Math.max(0, b[2]), h = Math.max(0, b[3]); B.push(b[0], b[1], w < 1 ? 0 : w, h); Q.push(Math.min(b[4], w, h)); }
      const c = S[7].map((q) => q.v), str = Math.min(26, Math.abs(S[7][0].s) * .035);
      gl.uniform2f(U.R, __W__, __H__); gl.uniform1f(U.K, K); gl.uniform1f(U.TI, .42); gl.uniform1f(U.T, calm ? 4 : t); gl.uniform1f(U.G, calm ? .3 : (t % 4) / 4 < .5 ? (t % 4) / 2 * 1.6 - .3 : 9);
      gl.uniform4fv(U.B, B); gl.uniform1fv(U.Q, Q); gl.uniform4f(U.C, c[0], c[1], c[2] + str, c[3] - str * .22);
      [['ca', 0], ['ca2', 1], ['cb', 2], ['cb2', 3], ['cc', 4], ['ga', 5], ['gb', 6]].forEach(([n3, i]) => gl.uniform3fv(U[n3], cur[i]));
      const sway = calm ? 0 : 1, live = now - seen < 1600; let M = [286 + 5 * sway * Math.sin(t * .7), 74 + 4 * sway * Math.cos(t * .9)];
      gl.uniform2fv(U.M, M);
      const Lp = []; for (let i = 0; i < 24; i++) Lp.push(...path((calm ? 1 : t) - (23 - i) / 24 * len / 340)); gl.uniform2fv(U.L, Lp); gl.uniform1f(U.LW, tab === 1 ? 5 : 0);
      gl.drawArrays(gl.TRIANGLES, 0, 3);
      const tip = path(calm ? 1 : t), np = el.querySelector('[data-mini]'); np.style.opacity = tab === 1 ? 1 : 0; np.style.transform = 'translate(' + (tip[0] - 16) + 'px,' + (tip[1] - 8) + 'px)';
      if (tab === 1 && !calm && (!this.lc || now - this.lc > 1900)) { this.lc = now; clicks.push([tip[0], tip[1], now]); }
      clicks = clicks.filter((k) => now - k[2] < 700); const x = ov.getContext('2d'); x.clearRect(0, 0, __W__, __H__); x.lineWidth = 3;
      clicks.forEach(([cx, cy, t0]) => { const u = (now - t0) / 700, r = rad * 1.4 * (.6 + .4 * (1 - Math.pow(1 - u, 4))); for (let i = 0; i < 12; i++) { const a = i * Math.PI / 6, s = i % 3 ? .84 : .72; x.globalAlpha = Math.max(0, Math.min(1, u * 5 - i / 10)) * (1 - u); x.strokeStyle = i ? '#fff' : P[col][5]; x.beginPath(); x.moveTo(cx + Math.sin(a) * r, cy - Math.cos(a) * r); x.lineTo(cx + Math.sin(a) * r * s, cy - Math.cos(a) * r * s); x.stroke(); } });
    };
    let vis = true; this.ro = new IntersectionObserver((r) => { vis = r[0].isIntersecting; }); this.ro.observe(el);
    const loop = (now) => { if (vis) draw(now); this.raf = requestAnimationFrame(loop); };
    if (calm) draw(performance.now()); else this.raf = requestAnimationFrame(loop);
  }
  renderVals() { this.root = this.root || { current: null }; return { root: this.root }; }
}'''
def page(title,tab,col):
    js=JS.replace('__P__',json.dumps(P,ensure_ascii=False)).replace('__TAB__',str(tab)).replace('__COL__',str(col)).replace('__W__',str(W)).replace('__H__',str(H)).replace('__FRAG__',json.dumps(FRAG))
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
<div data-app="1" ref="{{{{root}}}}" style="position: relative; width: {W}px; height: {H}px; overflow: hidden; background: #2140d8; color: #ffffff; font-family: 'Segoe UI Variable Display', 'Microsoft YaHei UI', 'PingFang SC', system-ui, sans-serif; user-select: none">
<canvas aria-hidden="true" style="position: absolute; inset: 0; width: {W}px; height: {H}px"></canvas>
<canvas data-ticks="1" width="{W}" height="{H}" aria-hidden="true" style="position: absolute; inset: 0; pointer-events: none"></canvas>
<svg data-mini="1" viewBox="0 0 64 64" width="64" height="64" aria-hidden="true" style="position: absolute; left: 0; top: 0; opacity: 0; pointer-events: none">{ROLES[0][1]}</svg>
<p style="position: absolute; left: 40px; top: 35px; margin: 0; font-size: 17px; font-weight: 700">CURSORIUM</p>
<nav class="t" aria-label="页面"><button type="button" data-tab="0">指针</button><button type="button" data-tab="1">动效</button><button type="button" data-tab="2">设置</button></nav>
<div style="position: absolute; left: 1068px; top: 21px; width: 108px; height: 54px; display: grid; grid-template-columns: 1fr 1fr"><button type="button" aria-label="最小化"><svg width="16" height="16" viewBox="0 0 16 16" aria-hidden="true"><path d="M2 8H14" stroke="#fff" stroke-width="2" stroke-linecap="round"></path></svg></button><button type="button" aria-label="关闭"><svg width="16" height="16" viewBox="0 0 16 16" aria-hidden="true"><path d="M3 3L13 13M13 3L3 13" stroke="#fff" stroke-width="2" stroke-linecap="round"></path></svg></button></div>
<div style="position: absolute; left: 40px; top: 640px"><h1 style="margin: 0; font-size: 64px; line-height: 1; font-weight: 700">表针</h1><p data-name="1" style="margin: 12px 0 0; font-size: 20px; font-weight: 600">{P[col][0]}</p></div>
<div style="position: absolute; left: 362px; top: 676px; width: 396px; height: 66px">{drops}</div>
<button type="button" data-use="1" style="position: absolute; left: 836px; top: 674px; width: 328px; height: 70px; font-size: 19px; font-weight: 700"><span>换上这一枚</span></button>
<section class="p" data-pane="0" data-fallback="1" aria-label="十五种状态" style="left: 852px; top: 126px; width: 296px; height: 472px; display: grid; grid-template-columns: repeat(3, 1fr); align-content: space-between">{roles}</section>
<section class="p" data-pane="1" data-fallback="1" aria-label="拖尾和点击" style="left: 806px; top: 134px; width: 328px; height: 456px; display: flex; flex-direction: column; justify-content: space-between">{seg('trail','拖尾',['指针线','彗尾','关闭'],0)}{slider('len','长度',150,40,360,'像素')}{slider('dur','停留',300,80,900,'毫秒')}{seg('click','点击',['刻度','圆环','关闭'],0)}{slider('rad','大小',30,12,60,'像素')}</section>
<section class="p" data-pane="2" data-fallback="1" aria-label="设置" style="left: 600px; top: 134px; width: 520px; height: 456px; display: flex; flex-direction: column; justify-content: space-between">{sw('boot','开机时启动','登录后自动在托盘里运行',1)}{sw('full','全屏时暂停','玩游戏、看视频时关掉拖尾和点击',1)}{sw('save','省电','用电池时降到 60 帧',0)}<div class="g"><p>指针大小</p><div class="o">{''.join(f'<button type="button" data-seg="size" data-v="{i}" aria-pressed="{"true" if i==1 else "false"}">{n}</button>' for i,n in enumerate(['48','64','96']))}</div></div><button type="button" data-back="1" style="height: 52px; border-radius: 26px; background: rgba(255,255,255,.14); font-size: 16px; font-weight: 600">恢复 Windows 原来的指针</button></section>
</div>
</x-dc>
<script type="text/x-dc" data-dc-script data-props='{{"$preview":{{"width":{W},"height":{H}}}}}'>
{js}
</script>
</body>
</html>
'''
F=[('Main','指针',0,0),('Motion','动效',1,2),('Settings','设置',2,3)]
for f,t,tab,col in F: open(f'{root}/project/{f}.dc.html','w',encoding='utf-8',newline='\n').write(page(t,tab,col))
idx={"v":3,"createdOnFiles":{"v":1,"at":datetime.datetime.now(datetime.timezone.utc).strftime('%Y-%m-%dT%H:%M:%SZ')},"title":"液态玻璃界面设计稿","launch":{"view":"canvas"},"pages":[],"boards":{f'{f}.dc.html':{"x":i*(W+80),"y":0,"w":W,"h":H,"title":t,"is_interactive":True,"radius":28} for i,(f,t,_,_) in enumerate(F)},"order":[f'{f}.dc.html' for f,*_ in F],"notes":{},"designSystems":[]}
json.dump(idx,open(f'{root}/project/canvas.json','w',encoding='utf-8'),ensure_ascii=False,indent=1)
# tiny local stand-in for the canvas runtime, only for checking
for f,*_ in F:
    s=open(f'{root}/project/{f}.dc.html',encoding='utf-8').read()
    body=s[s.index('</helmet>')+9:s.index('</x-dc>')].replace('ref="{{root}}"','');js=s[s.index("data-dc-script"):];js=js[js.index('>')+1:js.index('</script>')]
    open(f'{root}/check-{f}.html','w',encoding='utf-8').write(f'<!doctype html><meta charset=utf-8><style>{CSS}</style>{body}<script>class DCLogic{{}}\n{js}\nconst c=new Component();c.renderVals();c.componentDidMount();</script>')
