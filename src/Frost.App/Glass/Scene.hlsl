// The CURSORIUM window, drawn in one pass: a table, one lamp (the mouse), shelves of lit objects and a drop of glass.
// Scene.cso is the compiled form of this file: rebuild it with Frost.CursorGen --shader after any edit.
cbuffer Scene:register(b0){float2 R;float K,D;float T,LY,MAG,MIX;float FH,WR,CELL,SY;float4 L,H,Q,WO;float4 GA,GB;float4 SL[128];float4 SO[128];float4 TINT;float4 PAL[54];float4 ST[15];}
Texture2D S:register(t0);Texture2D A:register(t1);Texture2DArray O:register(t2);SamplerState LS:register(s0);
float4 art(float2 u){return S.SampleLevel(LS,u,0);}
static const float Z=1.4,HZ=190.;
// GA: how far apart the skins stand, the first one's x, how far apart the shelves are, the first line in view. GB: skins to a shelf, shelves in view, the first state's x and how far apart they are.
// LY is the line of the very first shelf, WO.z the first one held, WO.w how many there are and L.w how many skins.
#define PX GA.x
#define FX GA.y
#define RP GA.z
#define TOP GA.w
float there(float y){return clamp((min(y-TOP,TOP+RP*(GB.y-1.)-y)+110.)/90.,0.,1.);}
float hairline(float2 p,float mag){float y=LY+RP*clamp(floor((p.y-LY)/RP+.5),0.,WO.w-1.);return (1.-smoothstep(.35/mag,1.05/mag,abs(p.y-y)))*there(y);}
static float3 P[9];
// The object being looked at: SL is centre, kind, first picture (for a drawn shape: palette before * 8 + palette now), presence; SO is the middle from the hotspot, then the hotspot in its drawing.
static int G;static float PW,OY;
void ink(int s){int z=int(SL[s].z);int a=(z>>3)*9,b=(z&7)*9;[loop]for(int n=0;n<9;n++)P[n]=lerp(PAL[b+n].rgb,PAL[a+n].rgb,PW);}
float4 sheet(float2 q,float layer){return O.SampleLevel(LS,float3(clamp((q+SO[G].zw)/64.,0.,1.),SL[G].z+layer),0);}
float hash(float2 p){p=frac(p*float2(123.34,456.21));p+=dot(p,p+45.32);return frac(p.x*p.y);}
float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1.),f.x),f.y);}
void edge(float2 p,float2 a,float2 b,inout float d,inout float s){float2 e=a-b,w=p-b;float2 q=w-e*clamp(dot(w,e)/dot(e,e),0.,1.);d=min(d,dot(q,q));bool c0=p.y>=b.y,c1=p.y<a.y,c2=e.x*w.y>e.y*w.x;if((c0&&c1&&c2)||!(c0||c1||c2))s=-s;}
float quad(float2 p,float2 a,float2 b,float2 c,float2 e){float d=1e9,s=1.;edge(p,a,b,d,s);edge(p,b,c,d,s);edge(p,c,e,d,s);edge(p,e,a,d,s);return s*sqrt(d);}
static const float2 U=float2(.4618,.8870),W=float2(.8870,-.4618);
// Each silhouette in 64-grid units, hotspot at the origin.
float shape(int i,float2 q){
 if(i==0)return quad(float2(dot(q,W),dot(q,U)),(float2)0,float2(-7.4,40.),float2(0,54.),float2(7.4,40.));
 if(i==1)return quad(q,(float2)0,float2(0,48.),float2(13,31),float2(34,34));
 if(i==2)return quad(q,float2(3.2,4.4),float2(3.2,40.2),float2(15.4,30.),float2(30.6,30.))-2.3;
 if(i==3)return length(q)-20.;
 if(i==5){float2 u=q+SO[G].zw;float2 o=max(max(-u,u-64.),0.);return (sheet(q,2.).b-.502)*32.+length(o);}
 return quad(q,(float2)0,float2(0,46.),float2(13.5,34.),float2(33,32));}
float2 org(int s){return float2(SL[s].x-SO[s].x*Z,OY+(int(SL[s].y)==3?28.:0.));}
float2 mid(int s){return org(s)+SO[s].xy*Z;}
float lift(int i){return i==2?FH:i==3?20.:i==1?7.:i==0?8.:9.;}
float3 face(int i,float2 q,float2 p,float d,float px){
 float3 l=normalize(float3(L.xy-p,HZ));float3 h=normalize(l+float3(0,0,1));float fall=.80+.32*exp(-dot(L.xy-p,L.xy-p)/90000.);fall=lerp(1.,fall,L.z);
 if(i==5){float4 a=lerp(sheet(q,1.),sheet(q,0.),PW);a.rgb/=max(a.a,.02);float2 m=sheet(q,2.).rg*2.-1.004;float3 n=normalize(float3(m,sqrt(max(1.-dot(m,m),.05))));
  float df=max(dot(n,l),0.);return lerp(a.rgb*a.rgb*.60+a.rgb*.20,a.rgb*1.07,clamp(df*1.12,0.,1.))*fall+lerp((float3)1,a.rgb,.3)*pow(max(dot(n,h),0.),60.)*length(m)*.8;}
 if(i==0){float s=dot(q,W),u=dot(q,U);float side=smoothstep(-px,px,s);float3 n=normalize(float3(W*lerp(-.62,.62,side),1.));
  if(u>39.)n=normalize(n+float3(U*.28,0.)*smoothstep(39.6,40.4,u));
  float3 a=lerp(lerp(P[0],P[1],smoothstep(0.,54.,u)),lerp(P[7],P[3],smoothstep(0.,54.,u)),side);
  float br=(noise(float2(s*9.,u*.35))-.5)*.05;float sp=pow(max(dot(n,h),0.),70.);
  float df=max(dot(n,l),0.);float3 c=lerp(a*a*.62+a*.16,a*1.10,clamp(df*1.12+br,0.,1.))*fall+lerp((float3)1,a,.25)*sp*1.1;
  c+=.35*smoothstep(1.6*px+.25,0.,abs(s))*max(dot(normalize(float3(0,0,1)),l),0.)*(1.-.5*side);return c;}
 if(i==1){float2 k=float2(.9222,-.3867);float s=dot(q,k);float side=smoothstep(-px,px,s);float3 n=normalize(float3(k*lerp(-.5,.62,side),1.));
  float3 a=lerp(lerp(P[0],P[1],clamp(dot(q,float2(.263,.965))/46.,0.,1.)),lerp(P[2],P[8],clamp(dot(q-float2(8,18),float2(.8,.6))/30.,0.,1.)),side);
  float g=(noise(q*5.5)-.5)*.030+(noise(q*1.7+7.)-.5)*.025;float df=max(dot(n,l),0.);float3 c=lerp(a*a*.60+a*.22,a*1.06,clamp(df*1.12,0.,1.))*(1.+g)*fall;
  c*=1.-.13*side*exp(-max(s,0.)/3.2);c+=.12*(1.-side)*exp(-abs(s)/.5);return c;}
 if(i==2){float3 c=P[4]*(.86+.20*max(l.z,0.))*fall;float2 e=float2(.35,0);float2 n=normalize(float2(shape(2,q+e)-d,shape(2,q+e.yx)-d)+1e-5);
  float r=smoothstep(-2.6,0.,d),f=dot(n,normalize(L.xy-p+1e-3));c*=1.+r*r*f*.22;c+=r*r*r*max(f,0.)*.12;return c;}
 if(i==3){float2 m=q/20.;float3 n=float3(m,sqrt(max(1.-dot(m,m),0.)));float2 v=L.xy-(p-q*Z);float fr=length(v);
  float3 s=normalize(float3(v/max(fr,1.),lerp(1.9,-.80,smoothstep(24.,250.,fr))));float k=dot(n,s);float lit=smoothstep(-.01,.09,k);
  float gr=(noise(q*4.5)-.5)*.022;
  float3 dk=P[3]*(.62+.5*n.z)+P[7]*.10*pow(1.-n.z,2.);float3 lt=P[0]*(lerp(.90,.80,D)+.12*sqrt(max(k,0.))+gr);
  return lerp(dk,lt,lit);}
 // edge: the rim is lit where it lies closest to the lamp, and one slow light keeps walking round it
 float2 v=L.xy-(p-(q-float2(11.6,28.))*Z);float m=length(v);float g=exp(-max(length(L.xy-p)-m+17.,0.)/14.)*L.z;
 float2 c0=q-float2(11.6,28.);float an=frac(atan2(c0.y,c0.x)/6.2832-T*.16);float run=pow(an,7.)*(1.-smoothstep(.93,1.,an));
 float w=smoothstep(.72+px,.72-px,abs(d+.62)),i1=clamp(g+run*.85,0.,1.);
 float3 c=P[5]*(.95+.55*l.z*fall)+P[6]*.05*exp(-dot(L.xy-p,L.xy-p)/9000.)*L.z+(noise(q*7.)-.5)*.010;c+=P[6]*exp(-max(-d-1.3,0.)/2.8)*g*.34;
 return lerp(c,lerp(lerp(P[5]*.6+P[6]*.22,P[6]*.30+.05,D),lerp(P[6],(float3)1,.45*i1),i1),w);}
float3 ground(float dl){float a=exp(-dl*dl/120000.)*L.z,b=exp(-dl*dl/22000.)*L.z;return lerp(lerp(float3(.745,.757,.778),float3(.945,.943,.936),a)+b*float3(.040,.034,.022),float3(.048,.050,.056)+a*float3(.112,.112,.113)+b*float3(.030,.026,.018),D);}
// The desk: lamp pool, a hairline through the hotspots of each shelf, shadows, then the objects. A point can only touch its own shelf and the next one, and three places across.
float3 desk(float2 p,float mag){
 float pw=smoothstep(WR-70.,WR+70.,length(p-WO.xy));PW=pw;
 float dl=length((p-L.xy)*float2(1.,1.12));
 float3 g=ground(dl);
 float ln=hairline(p,mag);g=lerp(g,lerp((float3).30,(float3).62,D),ln*lerp(.42,.36,D)*(.55+.45*exp(-dl*dl/90000.)));
 float px=.75/(Z*K*mag);if(p.y>TOP+RP*GB.y+6.)return g;float best=1e9;int bi=-1,bs=0;float2 bq=(float2)0;float by=0.;int row=int(floor((p.y-LY)/RP)),col=int(floor((p.x-FX)/PX+.5));
 [loop]for(int k=0;k<6;k++){int down=k>2?1:0;int r=row+down,n=col+k-down*3-1;int at=r*int(GB.x)+n;if(n<0||n>=int(GB.x)||r<int(WO.z)||r>int(WO.z+GB.y)||at>=int(L.w))continue;int s=at&127;int i=int(SL[s].y);if(i<0)continue;OY=LY+RP*float(r);float2 o=org(s),c=mid(s);if(abs(p.x-c.x)>74.||p.y<OY-34.||p.y>OY+122.)continue;G=s;if(i<5)ink(s);float3 g0=g;
  float h=lift(i)*.56;float2 v=(c-L.xy);float m=length(v);v*=min(h/HZ*1.5,22./max(m,1.));v=lerp(float2(1.5,3.)*h*.16,v,L.z);
  float2 q=(p-o)/Z;float pen=(1.2+length(v)*.20+h*.12)/Z;float ds=shape(i,q-v/Z);
  float sh=1.-smoothstep(-pen,pen*1.25,ds);float ao=exp(-max(shape(i,q-float2(.3,.8)),0.)/(i==2?5.:1.3));
  g*=1.-sh*lerp(.34,.62,D)*(i==2?.80:1.)-ao*lerp(.14,.25,D)*(i==2?.35:1.)*(1.-sh*.6);
  if(i==4){float a=max(dot(normalize(q-float2(11.6,28.)),normalize(L.xy-c+1e-3)),0.);g+=P[6]*a*a*exp(-max(shape(4,q),0.)/4.)*lerp(.05,.15,D);}
  if(i==3){float fr=m;g+=P[0]*.05*D*exp(-max(length(q)-20.,0.)/7.)*smoothstep(330.,20.,fr);}
  g=lerp(g0,g,SL[s].w);float d=shape(i,q);if(d<best){best=d;bi=i;bs=s;bq=q;by=OY;}}
 if(best<px+(bi==5?.6:0.)){G=bs;OY=by;if(bi<5)ink(bs);float3 c=face(bi,bq,p,best,px);float cover=bi==5?lerp(sheet(bq,1.).a,sheet(bq,0.).a,PW):smoothstep(px,-px,best);float mx=max(c.r,max(c.g,c.b));c=lerp(c/max(mx,1.),(float3)1,clamp((mx-1.)*.45,0.,.7));
  g=lerp(g,c,cover*SL[bs].w);}
 return g;}
float smin(float a,float b,float k){float h=max(k-abs(a-b),0.)/k;return min(a,b)-h*h*k*.25;}
float bead(float2 p){float e=H.w;float2 q=(p-H.xy)/float2(1.+e,1.-e);float a=(length(q)-H.z)*(1.-abs(e));if(Q.z<1.)return a;return smin(a,length(p-Q.xy)-Q.z,30.);}
float3 seen(float2 p){float3 g=desk(p,MAG);if(MIX<.004)return g;
 float2 u=(p-H.xy)/84.+.5;float4 a=art(clamp(u,0.,1.));
 float dl=length((p-L.xy)*float2(1.,1.12));float3 b=ground(dl);
 float ln=hairline(p,MAG);b=lerp(b,lerp((float3).30,(float3).62,D),ln*lerp(.42,.36,D)*(.55+.45*exp(-dl*dl/90000.)));
 float2 sv=(H.xy-L.xy);sv*=min(.04,6./max(length(sv),1.));float sa=0.;for(int i=0;i<20;i++){float t=float(i)*2.4;sa+=art(clamp(u-(sv+float2(cos(t),sin(t))*sqrt(float(i)+.5)*.5)/84.,0.,1.)).a;}
 b*=1.-sa/20.*lerp(.34,.62,D);b=b*(1.-a.a)+a.rgb;
 return lerp(g,b,MIX*smoothstep(58.,48.,length(p-H.xy)));}
// The fifteen states at true size. ST: lift, opacity, colour row, horizontal centre.
float4 cell(int i,float2 u,float row){u=clamp(u,.5/CELL,1.-.5/CELL);return A.SampleLevel(LS,float2((float(i)+u.x)/15.,(u.y+row)/2.),0);}
float3 roles(float2 p,float3 c){
 if(abs(p.y-SY)>58.)return c;int n=int(floor((p.x-GB.z)/GB.w+.5));
 for(int k=-1;k<=1;k++){int i=n+k;if(i<0||i>14)continue;float4 t=ST[i];float2 o=float2(t.w,SY-7.*t.x+(1.-t.y)*14.);float s=46.*(1.+.16*t.x);
  float2 v=float2(t.w,SY)-L.xy;v=v/max(length(v),1.)*(2.2+5.*t.x)*L.z+float2(0.,.6);float b=(1.5+2.5*t.x)/s;float a=0.;float2 u=(p-o-v)/s+.5;
  if(all(abs(u-.5)<.5+b*2.)){for(int j=0;j<12;j++){float g=float(j)*2.4;float2 w=u+float2(cos(g),sin(g))*sqrt((float(j)+.5)/12.)*b*1.5;if(all(abs(w-.5)<.5))a+=cell(i,w,t.z).a;}c*=1.-a/12.*lerp(.36,.75,D)*t.y;}}
 for(int m=-1;m<=1;m++){int i=n+m;if(i<0||i>14)continue;float4 t=ST[i];float2 u=(p-float2(t.w,SY-7.*t.x+(1.-t.y)*14.))/(46.*(1.+.16*t.x))+.5;
  if(all(abs(u-.5)<.5)){float4 a=cell(i,u,t.z)*t.y;c=c*(1.-a.a)+a.rgb;}}
 return c;}
float4 main(float4 pos:SV_Position):SV_Target{float2 p=pos.xy/K;float d=H.z<1.?1e3:bead(p);float3 c;
 float2 tl=L.xy-H.xy;float tm=length(tl);float2 ld=tl/max(tm,1.);
 if(d>.8){c=desk(p,1.);
  if(H.z>1.){float2 o=-ld*min(tm*.08,14.)*L.z+float2(0.,2.);float s=bead(p-o);float sh=1.-smoothstep(-13.,10.,s);
   float ring=exp(-pow((s+7.)/6.,2.))*pow(max(dot(normalize(p-H.xy),-ld),0.),2.);float2 cp=p-H.xy+ld*(H.z+4.);float spot=exp(-dot(cp,cp)/330.);
   c*=1.-sh*lerp(.30,.50,D)-.10*exp(-max(d,0.)/3.);c+=(ring*lerp(.15,.085,D)+spot*lerp(.10,.075,D))*L.z*smoothstep(-18.,5.,-s+3.)*lerp((float3)1.,TINT.rgb*.6+.5,.5);}
 }else{float2 e=float2(.8,0);float2 n=normalize(float2(bead(p+e)-bead(p-e),bead(p+e.yx)-bead(p-e.yx))+1e-5);
  float2 rel=p-H.xy;float2 m=H.xy+rel/MAG;float fr=length(rel);m=lerp(m,p-n*min(-d,18.)*.35,smoothstep(H.z*1.02,H.z*1.35,fr));
  float w=H.z*.30,q=1.-clamp(-d/w,0.,1.);float sl=1.-sqrt(max(1.-q*q,0.));sl=lerp(sl,q*q*q,.35);
  float2 o=n*sl*(H.z*(1.-1./MAG)+9.);float3 g;
  if(q>0.){g=(float3)0;for(int i=0;i<4;i++){float u=1.+(float(i)-1.5)*.035;float2 s=m+o*u;float ca=.085*q*q;if(i<1)g.r+=seen(s+o*ca).r;else if(i<3)g.g+=.5*seen(s).g;else g.b+=seen(s-o*ca).b;}}else g=seen(m);
  float dif=dot(n,ld);
  g*=lerp(1.012,1.10,D);g*=1.-lerp(.26,.12,D)*pow(q,4.)*(1.-.7*max(dif,0.));
  float a1=pow(max(dif,0.),7.)*exp(-pow((d+H.z*.095)/(H.z*.034),2.));
  float b1=pow(max(-dif,0.),2.5)*exp(-pow((d+H.z*.06)/(H.z*.07),2.));
  g+=L.z*(a1*lerp(.66,.42,D)+b1*lerp(.17,.12,D)*(TINT.rgb*.5+.7));
  g+=smoothstep(1.5,.0,abs(d+1.))*(lerp(.06,.07,D)+.75*pow(max(dif,0.),2.5)*L.z+.34*pow(max(-dif,0.),4.));
  g-=smoothstep(1.4,0.,abs(d-.1))*lerp(.20,.0,D);
  c=d>-.8?lerp(g,desk(p,1.)*.82,smoothstep(-.8,.8,d)):g;}
 c=roles(p,c);
 c+=(hash(pos.xy+frac(T)*61.)-.5)/lerp(170.,120.,D);
 float mx=max(c.r,max(c.g,c.b));c=lerp(c/max(mx,1.),(float3)1,clamp((mx-1.)*.45,0.,.7));return float4(c,1.);}

float4 full(uint id:SV_VertexID):SV_Position{return float4(id==1?3.:-1.,id==2?-3.:1.,0.,1.);}
