# Turn the sheet: rows are the five styles, the top switch is the colour.
def flip(JS):
    def s(a,b,n=1):
        nonlocal JS
        assert JS.count(a)==n,(JS.count(a),a[:90]);JS=JS.replace(a,b)
    s("P = 72","P = 86")
    s("const art = (g, i, r, t, gl, turn) => {\n      if (!fam) { role(g, i, C[r], gl, turn); return; }\n      const m = AT[fam - 1];","const art = (g, i, f, t, gl, turn) => {\n      if (!f) { role(g, i, C[col], gl, turn); return; }\n      const m = AT[f - 1];")
    s("const s = span[fam - 1]","const s = span[f - 1]");s("const u = fam === 1 ? Math.min","const u = f === 1 ? Math.min")
    s("g.drawImage(m, c * 80, r * 80,","g.drawImage(m, c * 80, col * 80,")
    s("if (fam) cursor(); if (calm","cursor(); if (calm")
    s("let fam = __FAM0__, swap = -9999, sel = __SEL__,","let fam = __FAM0__, swap = -9999, col = __SEL__,")
    s("rod = { y: rowY(sel)","rod = { y: rowY(fam)")
    s("art(g, 0, sel, -1, 9, 0)","art(g, 0, fam, -1, 9, 0)")
    a=JS.index("    const pick = (i) =>");b=JS.index("\n    const pos = ")
    JS=JS[:a]+"""    const pick = (f) => { fam = f; [...el.querySelectorAll('[data-row]')].forEach((b, j) => b.setAttribute('aria-pressed', String(j === f))); const n = { len: F[f][1], dur: F[f][2] }; el.querySelectorAll('input').forEach((i) => { i.value = n[i.name]; bar(i); }); mode = 0; q('[data-cyc=click] b').textContent = F[f][3]; cursor(); };
    const tint = (i) => { col = i; swap = performance.now(); [...el.querySelectorAll('[data-col]')].forEach((b, j) => { b.setAttribute('aria-pressed', String(j === i)); b.style.color = j === i ? ink : soft; b.style.fontWeight = j === i ? 600 : 400; }); cursor(); };"""+JS[b:]
    s("TOP + P * 6 + 10","TOP + P * 5 + 10");s("Math.min(5, Math.round((my + drag.off","Math.min(4, Math.round((my + drag.off")
    s("if (b.dataset.fam) style(+b.dataset.fam);","if (b.dataset.col) tint(+b.dataset.col);")
    s("pick(sel); style(fam); swap = -9999;","pick(fam); tint(col); swap = -9999;")
    s("r < 6; r++","r < 5; r++");s("on = r === sel && !calm","on = r === fam && !calm")
    s("x.font = (r === sel ? '600 ' : '') + '14px ' + font; x.fillStyle = r === sel ? ink : soft; x.fillText(N[r], 48, rowY(r));","x.font = (r === fam ? '600 ' : '') + '20px ' + font; x.fillStyle = r === fam ? ink : soft; x.fillText(F[r][0], 48, rowY(r));")
    s("role" if False else "const s = (44 + 14 * e) / 64","const s = (50 + 10 * e) / 64")
    s("rowY(5) + 14","rowY(4) + 14");s(": rowY(sel);",": rowY(fam);");s("Math.min(5, Math.round((my - TOP","Math.min(4, Math.round((my - TOP")
    JS=JS.replace("C[sel]","C[col]").replace("N = __NAMES__, ","")
    import re;assert not re.search(r"\bsel\b|\bstyle\(|N\[",JS),re.findall(r".{30}(?:\bsel\b|\bstyle\(|N\[).{20}",JS)
    return JS
