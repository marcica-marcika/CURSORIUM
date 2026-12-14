# Six niche cursor concepts, original shapes on a 64 grid. python draw.py -> board.html
import math
W='#FFFFFF'
ROLES=['普通','链接','等待','文字','移动','调整','禁止']
def T(x,y,a,s,body): return f'<g transform="translate({x} {y}) rotate({a}) scale({s})">{body}</g>'
def poly(*p): return 'M'+' L'.join(f'{x:.2f},{y:.2f}' for x,y in p)+' Z'
def solid(d,fill,edge,w=3.2):      # contrast edge sits outside the body
    return f'<path d="{d}" fill="{edge}" stroke="{edge}" stroke-width="{w}" stroke-linejoin="round"/><path d="{d}" fill="{fill}"/>'

# 1 wire: one continuous line, constant thickness
def wire(d,a=0):
    c=f'fill="none" stroke-linejoin="round" stroke-linecap="round" d="{d}"'
    return f'<path {c} stroke="#1B1C1F" stroke-width="6.6"/><path {c} stroke="#ECEAE4" stroke-width="3.6"/>'
def spiral():
    p=[]
    for i in range(0,181):
        t=i/180*math.pi*2*2.6; r=3+i/180*21; p.append((32+r*math.cos(t),32+r*math.sin(t)))
    return 'M'+' L'.join(f'{x:.2f},{y:.2f}' for x,y in p)
WIRE=[wire('M38,36 L8,6 L8,43 Q8,51 15,47.5 L27.5,41 Q33,37.5 28.5,33.5 L18,23.5'),
 wire('M8,6 L29,27 A11,11 0 1 1 27.5,40 L22,33'),
 wire(spiral()),
 wire('M40,11 Q32,5 32,15 L32,49 Q32,59 24,53'),
 wire('M32,32 C20,22 27,12 32,5 C37,12 44,22 32,32 C42,20 52,27 59,32 C52,37 42,44 32,32 C44,42 37,52 32,59 C27,52 20,42 32,32 C22,44 12,37 5,32 C12,27 22,20 32,32'),
 wire('M32,32 C42,18 52,26 60,32 C52,38 42,46 32,32 C22,18 12,26 4,32 C12,38 22,46 32,32'),
 wire('M17,47 A21,21 0 1 1 22,50.5 M17,47 L46,18')]

# 2 Song type strokes: each role is one basic stroke of Chinese printing type
INK='#121212'
DOT='M0,0 C13,7 31,18 34,33 C35.5,42 26,47 20,39 C13,29 6,13 0,0 Z'
def s(d): return solid(d,INK,W,3)
BAR='M26,5 L37,11.5 L35,14 L35,56 L29,60 L29,12 Z'
H='M4,32 L14,22.5 L21,30 L43,30 L50,22.5 L60,32 L43,34 L21,34 Z'
SONG=[T(8,7,0,1,s(DOT)),
 T(8,7,0,.82,s(DOT))+T(32,5,0,.62,s(DOT)),
 ''.join(T(x,y,a,k,s(DOT)) for x,y,a,k in [(13,21,50,.36),(20,22,12,.42),(33,22,4,.46),(45,20,-2,.56)]),
 s(BAR),
 T(0,0,0,1,s('M32,4 L41,14 L34.4,21 L34.4,29.6 L43,29.6 L50,23 L60,32 L50,41 L43,34.4 L34.4,34.4 L34.4,43 L41,50 L32,60 L23,50 L29.6,43 L29.6,34.4 L21,34.4 L14,41 L4,32 L14,23 L21,29.6 L29.6,29.6 L29.6,21 L23,14 Z')),
 s(H),
 s('M46,6 L54,11 C46,30 30,47 9,57 L8,55 C26,43 39,26 46,6 Z')+s('M12,12 L15,10 C27,26 40,39 58,46 L49,55 C33,45 20,30 12,12 Z')]

# 3 pin: a needle and one ball
RED='#D5311E'
def needle(x1,y1,x2,y2,w=1.9):
    a=math.atan2(y2-y1,x2-x1); nx,ny=-math.sin(a)*w,math.cos(a)*w
    return solid(poly((x1,y1),(x2+nx,y2+ny),(x2-nx,y2-ny)),'#1A1B1E',W,2.6)
def ball(x,y,r=8): return f'<circle cx="{x}" cy="{y}" r="{r+1.5}" fill="{W}"/><circle cx="{x}" cy="{y}" r="{r}" fill="{RED}"/>'
holes=''.join(f'<circle cx="{32+25*math.cos(i*math.pi/6):.1f}" cy="{32+25*math.sin(i*math.pi/6):.1f}" r="2.1" fill="#1A1B1E" stroke="{W}" stroke-width="1.2"/>' for i in range(12))
PIN=[needle(7,6,39,42)+ball(40,43,8.5),
 needle(7,6,23,24)+ball(27,28.5,12),
 holes+needle(32,32,44,13)+ball(44,13,6.5),
 needle(32,60,32,12,1.8)+ball(32,11,6.5),
 ''.join(needle(32+27*c,32+27*q,32,32,2.6) for c,q in [(0,-1),(1,0),(0,1),(-1,0)])+ball(32,32,7.5),
 needle(4,32,32,32,2.6)+needle(60,32,32,32,2.6)+ball(32,32,7.5),
 needle(12,56,46,15)+needle(52,56,18,15)+ball(47,14,7)+ball(17,14,7)]

# 4 one bit: 16x16 pixels, tone only by ordered dither
BAYER=[[0,8,2,10],[12,4,14,6],[3,11,1,9],[15,7,13,5]]
def bits(cells,tone,ox=0,oy=0):
    out=[]
    for (x,y) in cells:
        edge=any((x+a,y+b) not in cells for a,b in((1,0),(-1,0),(0,1),(0,-1)))
        on=edge or tone(x,y)*16>BAYER[y%4][x%4]
        out.append(f'<rect x="{(x+ox)*4}" y="{(y+oy)*4}" width="4.05" height="4.05" shape-rendering="crispEdges" fill="{"#000" if on else W}"/>')
    return ''.join(out)
def mask(t): return {(x,y) for y,r in enumerate(t.strip('\n').split('\n')) for x,c in enumerate(r) if c!=' ' and c!='.'}
def halo(cells,tone):
    h={(x+a,y+b) for x,y in cells for a in(-1,0,1) for b in(-1,0,1) if abs(a)+abs(b)<2}-cells
    return ''.join(f'<rect x="{x*4}" y="{y*4}" width="4.05" height="4.05" shape-rendering="crispEdges" fill="{W}"/>' for x,y in h)+bits(cells,tone)
A=mask('''

.#
.##
.###
.####
.#####
.######
.#######
.########
.#########
.##########
.#######
.###.###
.##..###
.#....###
......###
''')
HAND=mask('''
....##
....##
....##
....##
....##
....######
....#########
.##.##########
.#############
..############
...###########
...###########
....#########
....#########
''')
GL=mask('''

..############
...##########
...##########
....########
.....######
......####
.......##
......####
.....######
....########
...##########
...##########
..############
''')
IB=mask('''
....###.###
....#######
......###
......###
......###
......###
......###
......###
......###
......###
......###
......###
......###
....#######
....###.###
''')
def arrows(v):
    c=set()
    for i in range(16):
        for j in range(16):
            x,y=i-7.5,j-7.5
            for dx,dy in v:
                u=x*dx+y*dy; w=abs(x*dy-y*dx)
                if (4<u<8 and w<8-u) or (0<=u<=4.5 and w<1): c.add((i,j))
    return c
X={(i,j) for i in range(1,15) for j in range(1,15) if abs(i-j)<=1 or abs(i+j-15)<=1}
BIT=[halo(A,lambda x,y:2 if y>11 else 1.1-(x+y)/19),halo(HAND,lambda x,y:(y-5)/12),
 halo(GL,lambda x,y:.95 if y>10 else (.55 if 4<y<8 else .06)),halo(IB,lambda x,y:y/15),
 halo(arrows([(0,-1),(1,0),(0,1),(-1,0)]),lambda x,y:.5),halo(arrows([(1,0),(-1,0)]),lambda x,y:.5),
 halo(X,lambda x,y:y/15)]

# 5 tangram: the same four pieces, only rearranged. u runs along the axis, v across
G,C,K,O='#1F4A3C','#F2EBDC','#17181A','#D98A2B'
def pcs(ps,x,y,a,k=1):
    back=''.join(f'<path d="{poly(*p)}" fill="{K}" stroke="{K}" stroke-width="3.4" stroke-linejoin="miter" stroke-miterlimit="1.5"/>' for p,_ in ps)
    front=''.join(f'<path d="{poly(*p)}" fill="{c}" stroke="{K}" stroke-width="1.1" stroke-linejoin="bevel"/>' for p,c in ps)
    return T(x,y,a,k,back+front)
h=17
head=[(0,0),(h,h),(h,-h)]; sq=[(h,-h/2),(2*h,-h/2),(2*h,h/2),(h,h/2)]
def sh(p,du,dv=0): return [(u+du,v+dv) for u,v in p]
tri=lambda u,v,a,b:[(u,v),(u+a*h,v),(u,v+b*h)]
TAN=[pcs([(head,G),(sq,C),([(2*h,-h/2),(2*h,h/2),(3*h,h/2)],O),([(2*h,-h/2),(3*h,h/2),(3*h,-h/2)],G)],8,7,45,.98),
 pcs([(head,G),(sq,C),(tri(h,h/2,1,1),O),(tri(h,-h/2,1,-1),G)],8,7,45,.98),
 pcs([(tri(0,0,1,-1),G),([(0,0),(h,0),(h,h)],C),([(0,0),(0,h),(-h,h)],O),([(0,0),(-h,0),(-h,-h)],G)],32,32,15,1.2),
 pcs([([(-h/2,0),(h/2,0),(0,h/2)],G),([(-5,h/2-3.5),(5,h/2-3.5),(5,h*2),(-5,h*2)],C),([(-h/2,h*2.5-3.5),(h/2,h*2.5-3.5),(0,h*2-3.5)],G)],32,12,0,1.02),
 ''.join(pcs([([(8.5,-8.5),(8.5,8.5),(17,0)],c)],32,32,a,1.45) for a,c in [(0,G),(90,O),(180,G),(270,O)])+pcs([([(-8.5,-8.5),(8.5,-8.5),(8.5,8.5),(-8.5,8.5)],C)],32,32,0,1.1),
 pcs([([(-8.5,-8.5),(8.5,-8.5),(8.5,8.5),(-8.5,8.5)],C),([(8.5,-12),(8.5,12),(20.5,0)],G),([(-8.5,-12),(-8.5,12),(-20.5,0)],O)],32,32,0,1.25),
 ''.join(pcs([([(4.6,0),(16.6,-12),(16.6,12)],c)],32,32,a,1.5) for a,c in [(0,G),(90,O),(180,G),(270,O)])]

# 6 swallow: flat silhouette, beak is the hot spot
NV='#14171D'
def bird(sp=1,tail=1):
    R=lambda x,y:f'{x*sp if y>11 and abs(x)>6 else x:.1f},{y:.1f}'
    L=lambda x,y:R(-x,y)
    t=54*tail
    return ('M0,0 C'+' '.join([R(1.5,3.5),R(5,5),R(5,11)])+' C'+' '.join([R(15,9),R(27,16),R(32,32)])+' C'+' '.join([R(23,23.5),R(13,22),R(5,25)])
     +' C'+' '.join([R(5,30),R(4.6,34),R(5,37)])+f' L{10},{t} L0,42 L-10,{t} L-5,37 C'+' '.join([L(4.6,34),L(5,30),L(5,25)])+' C'+' '.join([L(13,22),L(23,23.5),L(32,32)])+' C'+' '.join([L(27,16),L(15,9),L(5,11)])+' C'+' '.join([L(5,5),L(1.5,3.5),'0,0'])+' Z')
def b(d,w=3): return solid(d,NV,W,w)
FOLDED='M0,0 C1.5,3.5 6,5 7,12 C9,24 8,34 5.5,44 L9,56 L0,47 L-9,56 L-5.5,44 C-8,34 -9,24 -7,12 C-6,5 -1.5,3.5 0,0 Z'
ROD='M25,5 L32,11 L39,5 L34.2,18 L34.2,46 L39,59 L32,53 L25,59 L29.8,46 L29.8,18 Z'
SWA=[T(8,8,-45,1,b(bird())),T(8,7,-45,1,b(FOLDED)),
 T(47,13,60,.62,b(bird(),4.4))+T(17,51,240,.62,b(bird(),4.4)),
 b(ROD),
 ''.join(T(32+29*math.sin(math.radians(a)),32-29*math.cos(math.radians(a)),a,.47,b(bird(.82),5.4)) for a in (0,90,180,270)),
 ''.join(T(32+29*math.sin(math.radians(a)),32-29*math.cos(math.radians(a)),a,.5,b(bird(),5)) for a in (90,270)),
 T(32,32,45,1,T(-32,-32,0,1,b(ROD)))+T(32,32,-45,1,T(-32,-32,0,1,b(ROD)))]

SETS=[('一','铁丝','一根铁丝弯到底，没有断点',WIRE),('二','宋刻','每个状态是宋体字的一个笔画',SONG),('三','大头针','一根针，一颗红珠',PIN),
 ('四','一比特','只有黑和白，明暗全靠网点',BIT),('五','拼板','几块板，换个摆法就换个状态',TAN),('六','燕','一只燕子的剪影，喙尖就是点击位置',SWA)]
def svg(b,n): return f'<svg width="{n}" height="{n}" viewBox="0 0 64 64">{b}</svg>'
if __name__=='__main__':
    rows=''
    for no,name,note,icons in SETS:
        rows+=f'<section><div class=t><i>{no}</i><h2>{name}</h2><p>{note}</p></div><div class=hero>{svg(icons[0],200)}</div><div class=g>'+''.join(f'<figure>{svg(b,92)}<figcaption>{r}</figcaption></figure>' for b,r in list(zip(icons,ROLES))[1:])+'</div><div class=real>'+''.join(f'<div style="background:{bg}">'+''.join(svg(icons[i],32) for i in (0,1,2,3))+'</div>' for bg in ('#fff','#1c1d20'))+'</div></section>'
    open('board.html','w',encoding='utf8').write('''<!doctype html><meta charset=utf8><style>*{box-sizing:border-box;margin:0}body{width:1500px;background:#C9C8C4;font-family:"Microsoft YaHei UI";color:#1a1a1a;padding:26px 44px}
section{display:flex;align-items:center;height:232px;border-bottom:1px solid #a3a29e}section:last-child{border:0}.t{width:330px}.t i{font-style:normal;font-size:18px;color:#62615d}h2{font-size:38px;font-weight:600;margin:2px 0 8px}.t p{font-size:17px;line-height:1.5;color:#3d3c39;width:310px}
.hero{width:244px}.g{display:flex;gap:14px;flex:1}figure{text-align:center}figcaption{font-size:15px;color:#4d4c48;margin-top:10px}.real div{display:grid;grid-template-columns:32px 32px;gap:10px 16px;padding:12px 16px;width:112px}svg{display:block;overflow:visible}</style>'''+rows)
