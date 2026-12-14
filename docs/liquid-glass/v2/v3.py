import io,base64,struct
from PIL import Image
T='D:/桌面/catvir/02_program/鼠标指针美化/assets/themes/'
COL=['klein','mono','cinnabar','turquoise','champagne','violet']
R='Normal Link Text Busy Working Help Precision Move Unavailable Vertical Horizontal DiagonalNWSE DiagonalNESW Handwriting Alternate'.split()
Z=80;NB,NN,NW=20,32,12
def ani(p):
    d=open(p,'rb').read();o=12;fr=[]
    while o<len(d):
        i,n=d[o:o+4],struct.unpack('<I',d[o+4:o+8])[0]
        if i==b'LIST':
            q=o+12
            while q<o+8+n:
                m=struct.unpack('<I',d[q+4:q+8])[0];fr.append(d[q+8:q+8+m]);q+=8+m+(m&1)
        o+=8+n+(n&1)
    return fr
def big(b):
    n=struct.unpack('<H',b[4:6])[0];best=None
    for i in range(n):
        w,h=b[6+16*i],b[7+16*i];s,o=struct.unpack('<II',b[14+16*i:22+16*i])
        if best is None or w>best[0]:best=(w,s,o)
    w,s,o=best;raw=b[o:o+s]
    if raw[:4]==b'\x89PNG':return Image.open(io.BytesIO(raw)).convert('RGBA')
    hs=struct.unpack('<I',raw[:4])[0];return Image.frombytes('RGBA',(w,w),raw[hs:hs+w*w*4],'raw','BGRA',0,-1)
def atlas(f):
    im=Image.new('RGBA',((15+NB+NN+NW)*Z,6*Z))
    for r,c in enumerate(COL):
        d=T+f'{f}-{c}/';cells=[Image.open(d+f'preview/{n}.png').convert('RGBA') for n in R]
        for n,k in(('Busy',NB),('Normal',NN),('Working',NW)):
            fr=ani(d+n+'.ani')
            if f=='fold' and n=='Normal':fr=fr[:24]
            cells+=[big(fr[int(i*len(fr)/k)]) for i in range(k)]
        for i,c2 in enumerate(cells):im.paste(c2.resize((Z,Z),Image.LANCZOS),(i*Z,r*Z))
    b=io.BytesIO();im.save(b,'WEBP',quality=82,alpha_quality=90,method=6);return 'data:image/webp;base64,'+base64.b64encode(b.getvalue()).decode()
FAM=[['表针',150,300,'刻度'],['一折',130,260,'折角'],['浮影',120,300,'按压'],['月食',110,240,'光弧'],['边光',170,380,'轮廓']]
ATL=[atlas(f) for f in('fold','float','eclipse','edge')]
print([len(a)//1024 for a in ATL],'KB')
def apply(JS):
    def s(a,b):
        nonlocal JS
        assert JS.count(a)==1,(JS.count(a),a[:90]);JS=JS.replace(a,b)
    s("let sel = __SEL__,","""const F = __FAM__, AT = __ATL__.map((u) => { const m = new Image(); m.onload = () => { if (fam) cursor(); if (calm && this.frame) this.frame(performance.now()); }; m.src = u; return m; });
    const span = [[4, 2, 2], [4, 1, 1], [4, 3, 2], [4, 2, 2]];
    const art = (g, i, r, t, gl, turn) => {
      if (!fam) { role(g, i, C[r], gl, turn); return; }
      const m = AT[fam - 1]; if (!m.complete || !m.naturalWidth) return;
      let c = i; if (t >= 0) { const s = span[fam - 1]; if (i === 3) c = 15 + Math.floor((t / s[1]) % 1 * __NB__); else if (i === 4) c = __NW0__ + Math.floor((t / s[2]) % 1 * __NW__); else if (i === 0) { const u = fam === 1 ? Math.min(.999, (t % 4) / 1.6) : (t / 4) % 1; c = __NN0__ + Math.floor(u * __NN__); } }
      g.drawImage(m, c * 80, r * 80, 80, 80, 0, 0, 64, 64);
    };
    let fam = __FAM0__, swap = -9999, sel = __SEL__,""")
    s("g.translate(-6, -2); role(g, 0, C[sel], 9, 0); el.style.cursor = 'url(' + c.toDataURL() + ') 8 4, default';","if (!fam) g.translate(-6, -2); art(g, 0, sel, -1, 9, 0); el.style.cursor = 'url(' + c.toDataURL() + ') ' + (fam === 3 ? '32 32' : fam ? '12 8' : '8 4') + ', default';")
    s("q('[data-now]').textContent = N[i]; cursor(); };","cursor(); };\n    const style = (f) => { fam = f; swap = performance.now(); [...el.querySelectorAll('[data-fam]')].forEach((b, j) => { b.setAttribute('aria-pressed', String(j === f)); b.style.color = j === f ? ink : soft; b.style.fontWeight = j === f ? 600 : 400; }); const n = { len: F[f][1], dur: F[f][2] }; el.querySelectorAll('input').forEach((i) => { i.value = n[i.name]; bar(i); }); mode = 0; q('[data-cyc=click] b').textContent = F[f][3]; cursor(); };")
    s("if (b.dataset.row &&","if (b.dataset.fam) style(+b.dataset.fam); if (b.dataset.row &&")
    s("click: ['刻度', '圆环', '关']","click: [F[fam][3], '圆环', '关']")
    s("\n    pick(sel);\n","\n    pick(sel); style(fam); swap = -9999;\n")
    s("x.translate(-32, -32); role(x, i, C[r], on ?","const u = calm ? 1 : Math.max(0, Math.min(1, (now - swap - i * 12 - r * 8) / 200)), v = 1 - Math.pow(1 - u, 3); x.globalAlpha = v; x.scale(.7 + .3 * v, .7 + .3 * v); x.translate(-32, -32); art(x, i, r, on ? t : -1, on ?")
    # trails
    s("let g = 0; x.lineCap = 'round'; x.strokeStyle = C[sel][5];\n      for (","let g = 0; x.lineCap = 'round'; x.strokeStyle = x.fillStyle = C[sel][5];\n      const body = fam === 1 ? 9 : fam === 3 ? 13 : 0;\n      if (body) { const a = [], b = []; for (let i = trail.length - 1; i > 0; i--) { const p = trail[i], o = trail[i - 1], d = Math.hypot(p[0] - o[0], p[1] - o[1]); if (d < .5) continue; g += d; if (g > val.len) break; const k = (1 - g / val.len) * (1 - (now - o[2]) / val.dur), nx = -(p[1] - o[1]) / d * k * body / 2, ny = (p[0] - o[0]) / d * k * body / 2, ox = fam === 1 ? 5 : 0, oy = fam === 1 ? 9 : 0; a.push([p[0] + ox + nx, p[1] + oy + ny]); b.unshift([p[0] + ox - nx, p[1] + oy - ny]); } const l = a.concat(b); if (a.length > 1) { const e = b[0], h = a[0], q2 = x.createLinearGradient(h[0], h[1], e[0], e[1]); q2.addColorStop(0, C[sel][5] + '99'); q2.addColorStop(1, C[sel][5] + '00'); x.fillStyle = q2; x.beginPath(); l.forEach((p, i) => i ? x.lineTo(p[0], p[1]) : x.moveTo(p[0], p[1])); x.fill(); } }\n      else if (fam === 2) trail.forEach((p, i) => { if (i % 2) return; x.globalAlpha = .05 * (1 - (now - p[2]) / val.dur); [5, 10, 15].forEach((r) => { x.beginPath(); x.arc(p[0] + 14, p[1] + 20, r, 0, 7); x.fill(); }); });\n      else for (")
    # clicks
    s("x.arc(hx, hy, r, 0, 7); x.stroke(); return; } for (","x.arc(hx, hy, r, 0, 7); x.stroke(); return; } if (fam) { burst(hx, hy, u); return; } for (")
    s("hits.forEach(([hx, hy, t0])","x.strokeStyle = x.fillStyle = C[sel][5]; hits.forEach(([hx, hy, t0])")
    s("    let last = performance.now();","""    const burst = (hx, hy, u) => {
      const e = 1 - Math.pow(1 - u, 4), a = .85 * Math.pow(1 - u, 1.6), poly = (l) => { x.beginPath(); l.forEach((p, i) => i ? x.lineTo(p[0], p[1]) : x.moveTo(p[0], p[1])); x.closePath(); };
      if (fam === 1) for (let i = 0; i < 4; i++) { const r = 42 * (.3 + .7 * e), s = 9 * (1 - u); at(x, hx, hy, Math.PI / 4 + i * Math.PI / 2, () => { x.globalAlpha = a; poly([[r, 0], [r + s, -s * .6], [r + s, 0]]); x.fill(); x.globalAlpha = a * .45; poly([[r, 0], [r + s, s * .6], [r + s, 0]]); x.fill(); }); }
      else if (fam === 2) { const r = 40 * (.15 + .85 * e); x.lineWidth = 2.2 * (1 - u) + .4; x.globalAlpha = a * .1; x.beginPath(); x.arc(hx, hy, r, 0, 7); x.fill(); x.globalAlpha = a * .9; x.beginPath(); x.arc(hx - .8, hy - .8, r, 0, 7); x.stroke(); }
      else if (fam === 3) { const h = Math.PI * Math.min(1, u * 3 + .02); x.lineWidth = 2.4 * (1 - u * .5); x.globalAlpha = a; x.beginPath(); x.arc(hx, hy, 34 * (.35 + .65 * e), -.7 - h, -.7 + h); x.stroke(); }
      else { const z = 1 + .6 * e; x.globalAlpha = a; x.lineWidth = 1.8 * (1 - u) + .4; poly([[0, 0], [0, 46], [13.5, 34], [33, 32]].map((p) => [hx + 11.6 + (p[0] - 11.6) * z, hy + 20 + (p[1] - 20) * z])); x.stroke(); }
    };
    let last = performance.now();""")
    return JS.replace('__NB__',str(NB)).replace('__NN0__',str(15+NB)).replace('__NN__',str(NN)).replace('__NW0__',str(15+NB+NN)).replace('__NW__',str(NW))
