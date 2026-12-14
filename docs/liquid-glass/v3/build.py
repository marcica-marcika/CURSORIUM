import json,os
root=os.path.dirname(os.path.abspath(__file__));W,H=1120,720
NAMES=['克莱因蓝','黑白','朱砂','松石','香槟金','雾紫'];NOTE=['两个切面，一道棱','一张纸，只折一次','动的只有影子','圆心就是点击处','一线光绕着边缘走'];FAM=['表针','一折','浮影','月食','边光']
# light, light2, dark, dark2, main, plate, glow, hand dark, fold dark, accent, motion
INK=[['#EEF2FF','#B9C8FF','#1F3FE0','#0D1F8F','#2145F0','#0A1138','#82A5FF','#1F3FE0','#2145F0','#FF5A1F','#4F74FF'],['#FFFFFF','#F1F0ED','#A9A9AB','#24262A','#FFFFFF','#131315','#FFDCAC','#4A4C52','#CFCFD0','#D9381E','#8E939C'],['#FFE9E1','#FFBFAE','#D22A1A','#8A120C','#E8402C','#2B0806','#FF8264','#D22A1A','#E8402C','#F2B233','#F0553F'],['#F3E3C3','#D4AE72','#0F6B56','#063A30','#128A6E','#04221C','#6EEBBE','#0F6B56','#128A6E','#E0A24A','#22A887'],['#FFF6DF','#E9CD93','#A9803A','#5E4314','#D3A955','#231A0A','#FFDC96','#A9803A','#D3A955','#D9381E','#CFA04A'],['#F4ECFF','#CDB5F5','#6B43C4','#3A1F7D','#8A63E6','#160C2E','#C3A0FF','#6B43C4','#8A63E6','#FFB03A','#9A74F0']]
CSS='''body{margin:0}
[data-app] *{box-sizing:border-box}
[data-app] button{font:inherit;color:inherit;background:none;border:0;padding:0;cursor:inherit}
[data-app] :focus{outline:none}[data-app] :focus-visible{outline:1.5px solid currentColor;outline-offset:3px;border-radius:8px}
.o{position:absolute;top:96px;width:192px;height:384px}
[data-app] .o:focus-visible{outline:none}.o:focus-visible span{text-decoration:underline;text-underline-offset:6px;text-decoration-thickness:1.5px}
.o span{position:absolute;left:0;right:0;top:338px;font-size:20px;line-height:28px;color:var(--soft);transition:color .25s}
.o em{display:block;font-style:normal;font-weight:400;font-size:13px;line-height:20px;color:var(--soft);opacity:0;transform:translateY(-4px);transition:opacity .3s,transform .3s}.o[aria-checked=true] em,.o:hover em{opacity:1;transform:none}
.o:hover span,.o[aria-checked=true] span{color:var(--ink)}.o[aria-checked=true] span{font-weight:600}
.r{position:absolute;top:512px;width:62px;height:72px}
.c{width:28px;height:28px;display:grid;place-items:center}.c i{width:14px;height:14px;border-radius:50%;transition:transform .3s cubic-bezier(.2,1.6,.4,1)}.c:hover i{transform:scale(1.2)}.c[aria-checked=true] i{transform:scale(1.5)}
[data-app] .k{position:relative;height:44px;display:flex;align-items:center;gap:7px;white-space:nowrap;color:var(--soft)}.k b{font-weight:500;color:var(--ink);font-variant-numeric:tabular-nums}[data-app] .k:hover{color:var(--ink)}
.k input{position:absolute;inset:0;width:100%;height:100%;margin:0;opacity:0;cursor:ew-resize}.k:has(input:focus-visible){outline:1.5px solid currentColor;outline-offset:3px;border-radius:8px}
.k u{position:absolute;left:0;right:0;bottom:7px;height:1px;background:var(--ink);transform-origin:0 0}.k s{position:absolute;left:0;right:0;bottom:7px;height:1px;background:var(--ink);opacity:.18}
.w{width:46px;height:40px}.w:hover{background:var(--hover)}'''
def page(title,dark,fam,col):
    ink,soft,bg,hov=('#eceae6','#8e9094','#111214','#ffffff14') if dark else ('#16171a','#5d6066','#d6d7d9','#0000000f')
    js=open(root+'/app.js',encoding='utf-8').read()
    for k,v in dict(ART=open(root+'/art.json').read(),DARK='true' if dark else 'false',INK=json.dumps(INK),FAM=str(fam),COL=str(col),NAMES=json.dumps(NAMES,ensure_ascii=False),FRAG=json.dumps(open(root+'/scene.glsl',encoding='utf-8').read())).items():js=js.replace(f'__{k}__',v)
    edge='#ffffff40' if dark else '#00000040'
    objs=''.join(f'<button type="button" class="o" role="radio" data-fam="{i}" style="left: {80+192*i}px"><span>{n}<em>{NOTE[i]}</em></span></button>' for i,n in enumerate(FAM))
    roles=''.join(f'<button type="button" class="r" data-role="{i}" tabindex="{0 if i==0 else -1}" style="left: {95+62*i}px"></button>' for i in range(15))
    cols=''.join(f'<button type="button" class="c" role="radio" data-col="{i}" aria-label="{n}"><i style="background: linear-gradient(115deg, {INK[i][0]} 50%, {INK[i][7]} 50%); box-shadow: 0 0 0 .5px {edge}"></i></button>' for i,n in enumerate(NAMES))
    num=lambda n,k,v,lo,hi,u:f'<label class="k"><span>{n}</span><b>{v}</b><span>{u}</span><s></s><u></u><input type="range" aria-label="{n}，{u}" name="{k}" min="{lo}" max="{hi}" value="{v}"></label>'
    cyc=lambda n,k,v:f'<button type="button" class="k" data-cyc="{k}"><span>{n}</span><b>{v}</b></button>'
    wb=lambda l,d:f'<button type="button" class="w" aria-label="{l}"><svg width="10" height="10" viewBox="0 0 10 10" aria-hidden="true"><path d="{d}" stroke="currentColor" stroke-width="1" fill="none"></path></svg></button>'
    layer='position: absolute; inset: 0; width: 1120px; height: 720px; pointer-events: none'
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
<div data-app="1" ref="{{{{root}}}}" style="--ink: {ink}; --soft: {soft}; --hover: {hov}; position: relative; width: {W}px; height: {H}px; overflow: hidden; background: {bg}; color: {ink}; font-family: 'Segoe UI Variable Text', 'Microsoft YaHei UI', 'PingFang SC', system-ui, sans-serif; font-size: 14px; user-select: none; touch-action: none">
<canvas data-gl="1" aria-hidden="true" style="{layer}"></canvas>
<div role="radiogroup" aria-label="样式">{objs}</div>
{roles}
<div data-state="1" aria-live="polite" style="position: absolute; left: 0; top: 590px; width: 120px; text-align: center; font-size: 13px; line-height: 20px; color: {ink}; opacity: 0; transition: opacity .15s; pointer-events: none">正常</div>
<div style="position: absolute; left: 25px; top: 16px; display: flex; align-items: center"><div role="radiogroup" aria-label="颜色" style="display: flex">{cols}</div><span data-colname="1" style="margin-left: 10px">{NAMES[col]}</span></div>
<div style="position: absolute; right: 0; top: 0; display: flex">{wb('最小化','M0 5.5H10')}{wb('关闭','M0 0L10 10M10 0L0 10')}</div>
<div style="position: absolute; left: 32px; right: 32px; top: 652px; display: flex; justify-content: space-between">{num('拖尾','len',150,0,360,'像素')}{num('停留','dur',300,80,900,'毫秒')}{cyc('点击','click','刻度')}{cyc('大小','size','64')}{cyc('开机启动','boot','开')}<button type="button" class="k">还原 Windows 指针</button></div>
<canvas data-top="1" aria-hidden="true" style="{layer}"></canvas>
</div>
</x-dc>
<script type="text/x-dc" data-dc-script data-props='{{"$preview":{{"width":{W},"height":{H}}}}}'>
{js}
</script>
</body>
</html>
'''
os.makedirs(root+'/project',exist_ok=True)
for f,t,d,s,c in [('Main','第三版 · 浅色',0,0,0),('Dark','第三版 · 深色',1,3,4)]:
    s=page(t,d,s,c);open(f'{root}/project/{f}.dc.html','w',encoding='utf-8',newline='\n').write(s)
    b=s[s.index('</helmet>')+9:s.index('</x-dc>')].replace('ref="{{root}}"','');j=s[s.index('data-dc-script'):];j=j[j.index('>')+1:j.index('</script>')]
    open(f'{root}/check-{f}.html','w',encoding='utf-8').write(f'<!doctype html><meta charset=utf-8><style>{CSS}</style>{b}<script>class DCLogic{{}}\n{j}\nwindow.c=new Component();c.renderVals();c.componentDidMount();</script>')
