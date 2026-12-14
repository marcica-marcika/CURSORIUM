class Component extends DCLogic {
  componentDidMount() { this.boot(0); }
  componentWillUnmount() { cancelAnimationFrame(this.raf); if (this.off) this.off(); }
  boot(tries) {
    const el = this.root.current || document.querySelector('[data-app]');
    if (!el) { if (tries < 40) setTimeout(() => this.boot(tries + 1), 50); return; }
    const ART = __ART__, W = 1120, H = 720, dark = __DARK__, LY = 190, MAG = 1.55, SY = 548, SX = 126, SP = 62;
    const INK = __INK__, NAMES = __NAMES__;
    const F = [['表针', 150, 300, '刻度'], ['一折', 130, 260, '折角'], ['浮影', 120, 300, '按压'], ['月食', 110, 240, '光弧'], ['边光', 170, 380, '轮廓']];
    const ROLE = ['正常', '链接', '文本', '忙', '后台忙', '帮助', '精确选择', '移动', '不可用', '上下调整', '左右调整', '斜向调整', '反斜调整', '手写', '候选'];
    const HOT = [[8, 4], [12, 8], [12, 8], [32, 32], [12, 8]], MID = [250, 252, 248, 190, 250], PRE = [3, 3, 1, 2, 27], LOOP = [2, 2, 1, 3, 2];
    const q = (s) => el.querySelector(s), all = (s) => [...el.querySelectorAll(s)], clamp = (v, a, b) => Math.max(a, Math.min(b, v)), lerp = (a, b, k) => a + (b - a) * k;
    const calm = matchMedia('(prefers-reduced-motion: reduce)').matches, K = clamp(window.devicePixelRatio || 1, 1, 2);
    const X0 = [0, 1, 2, 3, 4].map((i) => 176 + 192 * i);

    // ---- the cursor files' own vectors, drawn at any size
    const paths = new Map(), P2 = (d) => { let p = paths.get(d); if (!p) paths.set(d, p = new Path2D(d)); return p; };
    const paint = (g, b, d, c) => {
      if (typeof b === 'number') return ART.c[b][c];
      let [x0, y0, x1, y1, abs] = b;
      if (!abs) { const n = d.match(/-?[\d.]+/g).map(Number), xs = n.filter((_, i) => !(i & 1)), ys = n.filter((_, i) => i & 1), ax = Math.min(...xs), ay = Math.min(...ys), w = Math.max(...xs) - ax, h = Math.max(...ys) - ay; x0 = ax + x0 * w; x1 = ax + x1 * w; y0 = ay + y0 * h; y1 = ay + y1 * h; }
      const l = g.createLinearGradient(x0, y0, x1, y1); for (let i = 5; i < b.length; i += 2) l.addColorStop(b[i], ART.c[b[i + 1]][c]); return l;
    };
    const items = (g, list, c) => list.forEach(([d, fill, pen, m]) => {
      g.save(); if (m) g.transform(...m); const p = P2(d);
      if (fill !== null) { g.fillStyle = paint(g, fill, d, c); g.fill(p); }
      if (pen) { g.strokeStyle = paint(g, pen[0], d, c); g.lineWidth = pen[1]; g.lineJoin = 'round'; g.lineCap = pen[2] ? 'round' : 'butt'; g.stroke(p); } g.restore();
    });
    const poly = (g, l) => { g.beginPath(); l.forEach((p, i) => i ? g.lineTo(p[0], p[1]) : g.moveTo(p[0], p[1])); g.closePath(); };
    const ball = (g, x, y, r, fill, line, w) => { g.beginPath(); g.arc(x, y, r, 0, 7); if (fill) { g.fillStyle = fill; g.fill(); } if (line) { g.strokeStyle = line; g.lineWidth = w; g.stroke(); } };
    const wait = (g, f, c, t, x, y, s) => {
      const k = INK[c], u = (t / LOOP[f]) % 1; g.save(); g.translate(x, y); g.scale(s, s);
      if (f === 0) {
        const n = s < 1 ? 8 : 12; for (let i = 0; i < n; i++) { const a = i * Math.PI * 2 / n, b = (((u * n - i) % n) + n) % n / n, r1 = i % (n / 4) ? 21 : 18.5; g.globalAlpha = 1 - .62 * b; g.strokeStyle = k[10]; g.lineWidth = 2.6; g.beginPath(); g.moveTo(Math.sin(a) * 25, -Math.cos(a) * 25); g.lineTo(Math.sin(a) * r1, -Math.cos(a) * r1); g.stroke(); }
        g.globalAlpha = 1; g.rotate(u * Math.PI * 2); g.translate(0, -20); g.fillStyle = k[0]; poly(g, [[0, 0], [-3.8, 19.6], [0, 26.5]]); g.fill(); g.fillStyle = k[7]; poly(g, [[0, 0], [3.8, 19.6], [0, 26.5]]); g.fill(); g.strokeStyle = 'rgba(20,20,24,.6)'; g.lineWidth = .7; poly(g, [[0, 0], [-3.8, 19.6], [0, 26.5], [3.8, 19.6]]); g.stroke(); ball(g, 0, 20, 2.5, k[9]);
      } else if (f === 1) {
        const v = Math.cos(u * Math.PI * 2), e = 4 * (1 - Math.abs(v)); g.rotate(Math.PI / 4); g.strokeStyle = 'rgba(40,40,44,.5)'; g.lineWidth = .8; g.lineJoin = 'round'; g.fillStyle = k[0]; poly(g, [[0, -16], [-16, -16], [-16, 16], [0, 16]]); g.fill(); g.stroke(); g.fillStyle = v > 0 ? k[8] : k[2]; poly(g, [[0, -16], [16 * v, -16 - e], [16 * v, 16 + e], [0, 16]]); g.fill(); g.stroke();
      } else if (f === 2) {
        const h = Math.abs(Math.sin(u * Math.PI)); g.globalAlpha = .34 - .2 * h; g.fillStyle = '#000'; g.beginPath(); g.ellipse(0, 15, 9 - 2.5 * h, 2.6 - .8 * h, 0, 0, 7); g.fill(); g.globalAlpha = 1; ball(g, 0, 4 - 15 * h, 9, k[4], 'rgba(0,0,0,.34)', .7);
      } else if (f === 3) {
        const w = clamp(u < .5 ? u * 4 : (1 - u) * 4, .02, 1.98), r = 14.7; ball(g, 0, 0, 15, k[3], 'rgba(150,150,156,.85)', .9); if (u >= .5) g.scale(-1, 1); g.rotate(-.35); g.fillStyle = k[0]; g.beginPath(); g.arc(0, 0, r, -Math.PI / 2, Math.PI / 2); g.ellipse(0, 0, Math.max(.01, r * Math.abs(1 - w)), r, 0, Math.PI / 2, -Math.PI / 2, w <= 1); g.fill();
      } else {
        ball(g, 0, 0, 16, null, 'rgba(190,186,180,.9)', 7); ball(g, 0, 0, 16, null, k[5], 5); g.strokeStyle = k[6]; g.lineWidth = 2.1; g.lineCap = 'round'; for (let i = 29; i >= 0; i--) { const a = u * Math.PI * 2 - i * .075; g.globalAlpha = Math.pow(1 - i / 30, 1.6); g.beginPath(); g.arc(0, 0, 16, a - .09, a); g.stroke(); }
      }
      g.restore();
    };
    const art = (g, f, r, c, t) => {
      if (r === 3) { wait(g, f, c, t, 32, 32, f === 0 ? 1 : f === 2 ? 1.25 : 1.2); return; }
      if (r !== 4) { items(g, ART.a[f][r], c); return; }
      items(g, ART.a[f][4].slice(0, PRE[f]), c);
      if (f === 3) { const a = (t / 2) % 1 * Math.PI * 2 - Math.PI / 2; ball(g, 24, 32, 19, null, 'rgba(150,150,156,.45)', 1); ball(g, 24 + 19 * Math.cos(a), 32 + 19 * Math.sin(a), 3.6, INK[c][0], INK[c][3], 1.3); }
      else wait(g, f, c, t, f ? 48 : 47, f === 2 ? 20 : 16, f === 0 ? .52 : f === 2 ? .62 : .56);
    };

    // ---- state
    let fam = __FAM__, col = __COL__, was = col, role = 0, shown = 0, mx = 0, my = 0, inside = false, drag = null, mode = 0, trail = [], hits = [], waveT = -9, wo = [0, 0], mix = 0, clock = 0, held = 0, t0 = null;
    const val = { len: 150, dur: 300 }, pop = ROLE.map(() => 0), X = X0.slice(), XV = X0.map(() => 0);
    const lamp = { x: 120, y: 60, vx: 0, vy: 0, p: 0 }, hd = { x: X0[fam], y: MID[fam], r: 0, vx: 0, vy: 0, vr: 0, e: 0, ve: 0 }, tl = { x: X0[fam], y: MID[fam], vx: 0, vy: 0 };
    const spring = (o, k, v, to, s, d, dt) => { o[v] += ((to - o[k]) * s - o[v] * d) * dt; o[k] += o[v] * dt; };
    const cache = new Map(), sprite = (f, r, c, px, t) => { const live = r === 3 || r === 4, key = live ? 'live' + r + '-' + px : [f, r, c, px].join(); let s = cache.get(key); if (s && !live) return s; if (!s) { s = document.createElement('canvas'); s.width = s.height = px; cache.set(key, s); } const g = s.getContext('2d'); g.setTransform(px / 64, 0, 0, px / 64, 0, 0); g.clearRect(0, 0, 64, 64); art(g, f, r, c, t); return s; };
    const cursor = () => { const c = document.createElement('canvas'); c.width = c.height = 64; const g = c.getContext('2d'); g.shadowColor = 'rgba(0,0,0,.4)'; g.shadowBlur = 4; g.shadowOffsetY = 2; g.drawImage(sprite(fam, 0, col, 64, 0), 0, 0); el.style.cursor = `url(${c.toDataURL()}) ${HOT[fam][0]} ${HOT[fam][1]}, default`; };
    const bar = (i) => { val[i.name] = +i.value; const k = i.parentNode; k.querySelector('b').textContent = i.value; k.querySelector('u').style.transform = `scaleX(${(i.value - i.min) / (i.max - i.min)})`; };
    const pick = (f) => { fam = f; all('[data-fam]').forEach((b, j) => { b.setAttribute('aria-checked', String(j === f)); b.tabIndex = j === f ? 0 : -1; }); all('input').forEach((i) => { i.value = i.name === 'len' ? F[f][1] : F[f][2]; bar(i); }); mode = 0; q('[data-cyc=click] b').textContent = F[f][3]; all('[data-role]').forEach((b, i) => b.setAttribute('aria-label', F[f][0] + '，' + ROLE[i])); cursor(); };
    const mark = () => { all('[data-col]').forEach((b, j) => { b.setAttribute('aria-checked', String(j === col)); b.tabIndex = j === col ? 0 : -1; }); q('[data-colname]').textContent = NAMES[col]; };
    const tint = (c, at) => { if (c === col) return; was = col; col = c; waveT = clock; wo = at; mark(); cursor(); };

    // ---- input
    const pos = (e) => { const r = el.getBoundingClientRect(), k = r.width / W; return [(e.clientX - r.left) / k, (e.clientY - r.top) / k]; };
    const near = (x) => X0.reduce((b, v, i) => Math.abs(v - x) < Math.abs(X0[b] - x) ? i : b, 0);
    const subs = [], on = (t, n, f) => { t.addEventListener(n, f); subs.push([t, n, f]); }; this.off = () => subs.forEach(([t, n, f]) => t.removeEventListener(n, f));
    on(el, 'pointermove', (e) => { [mx, my] = pos(e); if (!inside) trail = []; inside = true; trail.push([mx, my, clock * 1000]); if (drag && Math.abs(mx - drag.x0) > 5) drag.m = true; });
    on(el, 'pointerleave', () => { if (!drag) inside = false; });
    on(el, 'pointerdown', (e) => { [mx, my] = pos(e); inside = true; if (mode !== 2) hits.push([mx, my, clock * 1000]); if (Math.hypot(mx - hd.x, my - hd.y) < hd.r) { hd.ve -= 1.6; drag = { off: hd.x - mx, x0: mx, m: false }; } });
    const drop = () => { if (drag && drag.m) { pick(near(mx + drag.off)); held = performance.now(); } drag = null; };
    on(window, 'pointerup', drop); on(window, 'pointercancel', drop);
    on(el, 'click', (e) => {
      const b = e.target.closest('button'); if (!b || performance.now() - held < 60) return;
      if (b.dataset.fam) pick(+b.dataset.fam); if (b.dataset.col) { const r = b.getBoundingClientRect(); tint(+b.dataset.col, pos({ clientX: r.left + r.width / 2, clientY: r.top + r.height / 2 })); }
      const L = { click: [F[fam][3], '圆环', '关'], size: ['64', '96', '48'], boot: ['开', '关'] }, n = b.dataset.cyc; if (n) { const t = b.querySelector('b'), i = (L[n].indexOf(t.textContent) + 1) % L[n].length; t.textContent = L[n][i]; if (n === 'click') mode = i; }
    });
    const group = (s, n, go) => all(s).forEach((b, i) => on(b, 'keydown', (e) => { const d = { ArrowRight: 1, ArrowDown: 1, ArrowLeft: -1, ArrowUp: -1 }[e.key]; if (!d) return; e.preventDefault(); const j = (i + d + n) % n; go(j); all(s)[j].focus(); }));
    group('[data-fam]', 5, pick); group('[data-col]', 6, (j) => tint(j, [39 + j * 28, 30]));
    group('[data-role]', 15, (j) => all('[data-role]').forEach((b, i) => { b.tabIndex = i === j ? 0 : -1; }));
    all('[data-role]').forEach((b, i) => { on(b, 'pointerenter', () => { if (!drag) role = i; }); on(b, 'pointerleave', () => { role = 0; }); on(b, 'focus', () => { role = i; }); on(b, 'blur', () => { role = 0; }); });
    all('input').forEach((i) => on(i, 'input', () => bar(i)));

    // ---- surfaces
    const cv = q('[data-gl]'), top = q('[data-top]'); top.width = W * K; top.height = H * K;
    const x = top.getContext('2d'), gl = cv.getContext('webgl', { antialias: false, alpha: false, powerPreference: 'high-performance' }), U = {}, N9 = [0, 1, 2, 3, 4, 5, 6, 7, 8];
    const hex = (h) => [1, 3, 5].map((i) => parseInt(h.slice(i, i + 2), 16) / 255), pal = INK.map((c) => new Float32Array(N9.flatMap((i) => hex(c[i]))));
    const big = document.createElement('canvas'); big.width = big.height = 512; const bg = big.getContext('2d');
    if (gl) {
      const pr = gl.createProgram(); [[gl.VERTEX_SHADER, 'attribute vec2 a;void main(){gl_Position=vec4(a,0.,1.);}'], [gl.FRAGMENT_SHADER, __FRAG__]].forEach(([t, s]) => { const o = gl.createShader(t); gl.shaderSource(o, s); gl.compileShader(o); if (!gl.getShaderParameter(o, gl.COMPILE_STATUS)) console.error(gl.getShaderInfoLog(o)); gl.attachShader(pr, o); });
      gl.linkProgram(pr); gl.useProgram(pr); gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer()); gl.bufferData(gl.ARRAY_BUFFER, new Float32Array([-1, -1, 3, -1, -1, 3]), gl.STATIC_DRAW); const a = gl.getAttribLocation(pr, 'a'); gl.enableVertexAttribArray(a); gl.vertexAttribPointer(a, 2, gl.FLOAT, false, 0, 0);
      gl.bindTexture(gl.TEXTURE_2D, gl.createTexture()); gl.pixelStorei(gl.UNPACK_PREMULTIPLY_ALPHA_WEBGL, true); [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]].forEach(([k, v]) => gl.texParameteri(gl.TEXTURE_2D, k, v)); gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, big);
      ['R', 'K', 'D', 'T', 'LY', 'MAG', 'MIX', 'FH', 'WR', 'L', 'X', 'H', 'Q', 'WO', 'PA', 'PB'].forEach((n) => { U[n] = gl.getUniformLocation(pr, n); }); gl.uniform2f(U.R, W, H); gl.uniform1f(U.D, dark ? 1 : 0); gl.uniform1f(U.LY, LY); gl.uniform1f(U.MAG, MAG);
    }

    let GK = K, slow = 0, seen = 0; const fit = (k) => { GK = k; cv.width = Math.round(W * k); cv.height = Math.round(H * k); if (gl) { gl.viewport(0, 0, cv.width, cv.height); gl.uniform1f(U.K, k); } }; fit(K);

    // ---- on top of the glass: the fifteen states, the trail, the clicks
    const burst = (hx, hy, u) => {
      const e = 1 - Math.pow(1 - u, 4), a = .85 * Math.pow(1 - u, 1.6), at = (r, fn) => { x.save(); x.translate(hx, hy); x.rotate(r); fn(); x.restore(); };
      if (mode === 1) { x.globalAlpha = 1 - u; x.lineWidth = 2; x.beginPath(); x.arc(hx, hy, 30 * (.62 + .38 * e), 0, 7); x.stroke(); }
      else if (fam === 0) for (let i = 0; i < 12; i++) { const s = 30 * (.62 + .38 * e); x.globalAlpha = clamp(clamp(u * 3.2 - i / 16, 0, 1) * (1 - u) * 1.6, 0, 1); x.strokeStyle = INK[col][i ? 10 : 9]; x.lineWidth = 2; at(i * Math.PI / 6, () => { x.beginPath(); x.moveTo(0, -s); x.lineTo(0, -s * (i % 3 ? .84 : .74)); x.stroke(); }); }
      else if (fam === 1) for (let i = 0; i < 4; i++) { const r = 42 * (.3 + .7 * e), s = 9 * (1 - u); at(Math.PI / 4 + i * Math.PI / 2, () => { x.globalAlpha = a; poly(x, [[r, 0], [r + s, -s * .6], [r + s, 0]]); x.fill(); x.globalAlpha = a * .45; poly(x, [[r, 0], [r + s, s * .6], [r + s, 0]]); x.fill(); }); }
      else if (fam === 2) { const r = 40 * (.15 + .85 * e); x.lineWidth = 2.2 * (1 - u) + .4; x.globalAlpha = a * .1; x.beginPath(); x.arc(hx, hy, r, 0, 7); x.fill(); x.globalAlpha = a * .9; x.beginPath(); x.arc(hx - .8, hy - .8, r, 0, 7); x.stroke(); }
      else if (fam === 3) { const h = Math.PI * Math.min(1, u * 3 + .02); x.lineWidth = 2.4 * (1 - u * .5); x.globalAlpha = a; x.beginPath(); x.arc(hx, hy, 34 * (.35 + .65 * e), -.7 - h, -.7 + h); x.stroke(); }
      else { const z = 1 + .6 * e; x.globalAlpha = a; x.lineWidth = 1.8 * (1 - u) + .4; poly(x, [[0, 0], [0, 46], [13.5, 34], [33, 32]].map((p) => [hx + 11.6 + (p[0] - 11.6) * z, hy + 20 + (p[1] - 20) * z])); x.stroke(); }
    };
    const over = (now) => {
      x.setTransform(K, 0, 0, K, 0, 0); x.clearRect(0, 0, W, H);
      for (let i = 0; i < 15; i++) {
        const cx = SX + SP * i, up = pop[i], s = 46 * (1 + .16 * up), lx = cx - lamp.x, ly = SY - lamp.y, m = Math.hypot(lx, ly) || 1, sh = (2.2 + 5 * up) * lamp.p, c = waveT < 0 || Math.hypot(cx - wo[0], SY - wo[1]) < (clock - waveT) * 1500 ? col : was, b = calm ? 1 : 1 - Math.pow(1 - clamp((clock - .55 - i * .028) / .5, 0, 1), 3);
        x.globalAlpha = b; x.shadowColor = dark ? 'rgba(0,0,0,.75)' : 'rgba(10,12,18,.36)'; x.shadowBlur = (3 + 5 * up) * K; x.shadowOffsetX = lx / m * sh * K; x.shadowOffsetY = (ly / m * sh + .6) * K;
        x.drawImage(sprite(fam, i, c, Math.round(54 * K), now), cx - s / 2, SY - s / 2 - 7 * up + (1 - b) * 14, s, s);
      }
      x.shadowColor = 'transparent'; x.globalAlpha = 1; const ms = clock * 1000;
      trail = trail.filter((p) => ms - p[2] < val.dur); let g = 0; x.lineCap = 'round'; x.strokeStyle = x.fillStyle = INK[col][10];
      const wide = fam === 1 ? 9 : fam === 3 ? 13 : 0;
      if (wide) {
        const a = [], b = []; for (let i = trail.length - 1; i > 0; i--) { const p = trail[i], o = trail[i - 1], d = Math.hypot(p[0] - o[0], p[1] - o[1]); if (d < .5) continue; g += d; if (g > val.len) break; const k = (1 - g / val.len) * (1 - (ms - o[2]) / val.dur) * wide / 2 / d, nx = -(p[1] - o[1]) * k, ny = (p[0] - o[0]) * k, ox = fam === 1 ? 5 : 0, oy = fam === 1 ? 9 : 0; a.push([p[0] + ox + nx, p[1] + oy + ny]); b.unshift([p[0] + ox - nx, p[1] + oy - ny]); }
        if (a.length > 1) { const l = x.createLinearGradient(...a[0], ...b[0]); l.addColorStop(0, INK[col][10] + '99'); l.addColorStop(1, INK[col][10] + '00'); x.fillStyle = l; poly(x, a.concat(b)); x.fill(); }
      } else if (fam === 2) trail.forEach((p, i) => { if (i % 2) return; [5, 10, 15].forEach((r) => { x.globalAlpha = .05 * (1 - (ms - p[2]) / val.dur); x.beginPath(); x.arc(p[0] + 14, p[1] + 20, r, 0, 7); x.fill(); }); });
      else for (let i = trail.length - 1; i > 0; i--) { const a = trail[i], b = trail[i - 1]; g += Math.hypot(a[0] - b[0], a[1] - b[1]); if (g > val.len) break; const k = (1 - g / val.len) * (1 - (ms - b[2]) / val.dur); x.globalAlpha = .85 * k; x.lineWidth = .4 + 2.4 * k; x.beginPath(); x.moveTo(a[0], a[1]); x.lineTo(b[0], b[1]); x.stroke(); }
      hits = hits.filter((h) => ms - h[2] < 480); hits.forEach((h) => { x.strokeStyle = x.fillStyle = INK[col][10]; burst(h[0], h[1], clamp((ms - h[2]) / 480, 0, 1)); }); x.globalAlpha = 1;
    };

    const label = q('[data-state]'), spans = all('[data-fam] span'); let texKey = '';
    const frame = (now) => {
      if (t0 === null) { t0 = now; this.last = now; } const dt = Math.min(.034, (now - this.last) / 1000); this.last = now; clock += dt; const t = clock;
      const idle = !inside, gx = idle ? 560 + Math.sin(t * .42 - 1.15) * 400 : mx, gy = idle ? 118 + Math.cos(t * .61) * 62 : my, s = idle ? 9 : 120, d = idle ? 6 : 21;
      const pulled = drag && drag.m, target = pulled ? clamp(mx + drag.off, X0[0], X0[4]) : X0[fam], ty = pulled ? lerp(250, MID[near(hd.x)], .6) : MID[fam];
      for (let n = 0; n < 4; n++) {
        const h = dt / 4; spring(lamp, 'x', 'vx', gx, s, d, h); spring(lamp, 'y', 'vy', gy, s, d, h); lamp.p += (1 - lamp.p) * Math.min(1, h * 3.2);
        spring(hd, 'x', 'vx', target, 150, 19, h); spring(hd, 'y', 'vy', ty, 150, 19, h); spring(tl, 'x', 'vx', hd.x, 62, 13, h); spring(tl, 'y', 'vy', hd.y, 62, 13, h);
        spring(hd, 'r', 'vr', t > .5 ? 134 + (drag ? 5 : 0) : 0, 120, 14, h); spring(hd, 'e', 've', clamp(Math.abs(hd.vx) * .00016, 0, .13), 260, 11, h);
        X0.forEach((v, i) => { const dx = v - hd.x, o = { p: X[i], v: XV[i] }, push = Math.abs(dx) < 60 ? 0 : Math.sign(dx) * 16 * Math.exp(-Math.pow((Math.abs(dx) - 192) / 120, 2)) * clamp(hd.r / 134, 0, 1); spring(o, 'p', 'v', v + push, 120, 17, h); X[i] = o.p; XV[i] = o.v; });
        pop.forEach((v, i) => { pop[i] += ((role && i === role ? 1 : 0) - v) * Math.min(1, h * 16); }); mix += ((role ? 1 : 0) - mix) * Math.min(1, h * 15);
      }
      if (calm) { lamp.x = gx; lamp.y = gy; lamp.p = 1; hd.x = tl.x = target; hd.y = tl.y = ty; hd.r = 134; hd.e = 0; X0.forEach((v, i) => { X[i] = v + (Math.abs(i - fam) === 1 ? 16 * (i - fam) : 0); }); mix = role ? 1 : 0; }
      if (role) shown = role; if (role && label.textContent !== ROLE[role]) label.textContent = ROLE[role]; label.style.opacity = role ? 1 : 0; if (role) label.style.transform = `translateX(${SX + SP * role - 60}px)`;
      spans.forEach((b, i) => { b.style.transform = `translateX(${(X[i] - X0[i]).toFixed(2)}px)`; });
      over(calm ? 0 : now / 1000); if (!gl) return;
      const live = shown === 3 || shown === 4, key = [fam, shown, col].join(); if (mix > .004 && (live || key !== texKey)) { texKey = key; const z = 512 / 160 * 122 / 64; bg.setTransform(1, 0, 0, 1, 0, 0); bg.clearRect(0, 0, 512, 512); bg.setTransform(z, 0, 0, z, 256 - 32 * z, 256 - 32 * z); art(bg, fam, shown, col, calm ? 0 : now / 1000); gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, big); }
      gl.uniform1f(U.T, calm ? 0 : t); gl.uniform1f(U.MIX, mix); gl.uniform1f(U.FH, 30 + (calm ? 0 : 9 * Math.sin(t * 1.5))); gl.uniform3f(U.L, lamp.x, lamp.y, lamp.p); gl.uniform1fv(U.X, X); gl.uniform4f(U.H, hd.x, hd.y, Math.max(0, hd.r), hd.e);
      const gap = Math.hypot(hd.x - tl.x, hd.y - tl.y); gl.uniform3f(U.Q, tl.x, tl.y, gap < 4 ? 0 : hd.r * clamp(.8 - gap / 620, .16, .8));
      gl.uniform2f(U.WO, wo[0], wo[1]); gl.uniform1f(U.WR, waveT < 0 || calm ? 1e5 : (t - waveT) * 1500); gl.uniform3fv(U.PB, pal[col]); gl.uniform3fv(U.PA, pal[was]); gl.drawArrays(gl.TRIANGLES, 0, 3);
    };
    this.frame = frame; this.set = (o) => { if ('fam' in o) pick(o.fam); if ('role' in o) role = o.role; if ('col' in o) tint(o.col, o.at || [60, 30]); if (o.m) { [mx, my] = o.m; inside = true; trail.push([mx, my, clock * 1000]); } if (o.hit) hits.push([mx, my, clock * 1000]); if (o.out) inside = false; };
    mark(); pick(fam);
    const loop = (now) => { if (!document.hidden) { const gapMs = now - (this.last || now); frame(now); if (gapMs < 200) { seen++; slow += gapMs > 24 ? 1 : 0; if (seen === 45) { if (slow > 22 && GK > 1) fit(Math.max(1, GK * .75)); seen = slow = 0; } } } this.raf = requestAnimationFrame(loop); }; this.raf = requestAnimationFrame(loop);
  }
  renderVals() { this.root = this.root || { current: null }; return { root: this.root }; }
}
