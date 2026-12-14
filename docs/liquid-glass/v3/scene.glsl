precision highp float;
uniform vec2 R;uniform float K,D,T,LY,MAG,MIX,FH,WR;uniform vec3 L;uniform float X[5];uniform vec4 H;uniform vec3 Q;uniform vec2 WO;uniform vec3 PA[9],PB[9];uniform sampler2D S;
const float Z=2.5,HZ=190.;
vec3 P[9];
float hash(vec2 p){p=fract(p*vec2(123.34,456.21));p+=dot(p,p+45.32);return fract(p.x*p.y);}
float noise(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(hash(i),hash(i+vec2(1,0)),f.x),mix(hash(i+vec2(0,1)),hash(i+1.),f.x),f.y);}
void edge(vec2 p,vec2 a,vec2 b,inout float d,inout float s){vec2 e=a-b,w=p-b;vec2 q=w-e*clamp(dot(w,e)/dot(e,e),0.,1.);d=min(d,dot(q,q));bvec3 c=bvec3(p.y>=b.y,p.y<a.y,e.x*w.y>e.y*w.x);if(all(c)||all(not(c)))s=-s;}
float quad(vec2 p,vec2 a,vec2 b,vec2 c,vec2 e){float d=1e9,s=1.;edge(p,a,b,d,s);edge(p,b,c,d,s);edge(p,c,e,d,s);edge(p,e,a,d,s);return s*sqrt(d);}
const vec2 U=vec2(.4618,.8870),W=vec2(.8870,-.4618);
// Each silhouette in 64-grid units, hotspot at the origin.
float shape(int i,vec2 q){
 if(i==0)return quad(vec2(dot(q,W),dot(q,U)),vec2(0),vec2(-7.4,40.),vec2(0,54.),vec2(7.4,40.));
 if(i==1)return quad(q,vec2(0),vec2(0,48.),vec2(13,31),vec2(34,34));
 if(i==2)return quad(q,vec2(3.2,4.4),vec2(3.2,40.2),vec2(15.4,30.),vec2(30.6,30.))-2.3;
 if(i==3)return length(q)-20.;
 return quad(q,vec2(0),vec2(0,46.),vec2(13.5,34.),vec2(33,32));}
vec2 org(int i){float x=i==0?X[0]-31.:i==1?X[1]-36.:i==2?X[2]-42.:i==3?X[3]:X[4]-36.;return vec2(x,LY);}
vec2 mid(int i){return org(i)+(i==3?vec2(0):i==0?vec2(31,60):vec2(34,60));}
float lift(int i){return i==2?FH:i==3?20.:i==1?7.:i==0?8.:9.;}
vec3 face(int i,vec2 q,vec2 p,float d,float px){
 vec3 l=normalize(vec3(L.xy-p,HZ));vec3 h=normalize(l+vec3(0,0,1));float fall=.80+.32*exp(-dot(L.xy-p,L.xy-p)/90000.);fall=mix(1.,fall,L.z);
 if(i==0){float s=dot(q,W),u=dot(q,U);float side=smoothstep(-px,px,s);vec3 n=normalize(vec3(W*mix(-.62,.62,side),1.));
  if(u>39.)n=normalize(n+vec3(U*.28,0.)*smoothstep(39.6,40.4,u));
  vec3 a=mix(mix(P[0],P[1],smoothstep(0.,54.,u)),mix(P[7],P[3],smoothstep(0.,54.,u)),side);
  float br=(noise(vec2(s*9.,u*.35))-.5)*.05;float sp=pow(max(dot(n,h),0.),70.);
  float df=max(dot(n,l),0.);vec3 c=mix(a*a*.62+a*.16,a*1.10,clamp(df*1.12+br,0.,1.))*fall+mix(vec3(1),a,.25)*sp*1.1;
  c+=.35*smoothstep(1.6*px+.25,0.,abs(s))*max(dot(normalize(vec3(0,0,1)),l),0.)*(1.-.5*side);return c;}
 if(i==1){vec2 k=vec2(.9222,-.3867);float s=dot(q,k);float side=smoothstep(-px,px,s);vec3 n=normalize(vec3(k*mix(-.5,.62,side),1.));
  vec3 a=mix(mix(P[0],P[1],clamp(dot(q,vec2(.263,.965))/46.,0.,1.)),mix(P[2],P[8],clamp(dot(q-vec2(8,18),vec2(.8,.6))/30.,0.,1.)),side);
  float g=(noise(q*5.5)-.5)*.030+(noise(q*1.7+7.)-.5)*.025;float df=max(dot(n,l),0.);vec3 c=mix(a*a*.60+a*.22,a*1.06,clamp(df*1.12,0.,1.))*(1.+g)*fall;
  c*=1.-.13*side*exp(-max(s,0.)/3.2);c+=.12*(1.-side)*exp(-abs(s)/.5);return c;}
 if(i==2){vec3 c=P[4]*(.86+.20*max(l.z,0.))*fall;vec2 e=vec2(.35,0);vec2 n=normalize(vec2(shape(2,q+e)-d,shape(2,q+e.yx)-d)+1e-5);
  float r=smoothstep(-2.6,0.,d),f=dot(n,normalize(L.xy-p+1e-3));c*=1.+r*r*f*.22;c+=r*r*r*max(f,0.)*.12;return c;}
 if(i==3){vec2 m=q/20.;vec3 n=vec3(m,sqrt(max(1.-dot(m,m),0.)));vec2 v=L.xy-(p-q*Z);float far=length(v);
  vec3 s=normalize(vec3(v/max(far,1.),mix(1.9,-.80,smoothstep(24.,250.,far))));float k=dot(n,s);float lit=smoothstep(-.01,.09,k);
  float gr=(noise(q*4.5)-.5)*.022;
  vec3 dk=P[3]*(.62+.5*n.z)+P[7]*.10*pow(1.-n.z,2.);vec3 lt=P[0]*(mix(.90,.80,D)+.12*sqrt(max(k,0.))+gr);
  return mix(dk,lt,lit);}
 // edge: the rim is lit where it lies closest to the lamp, and one slow light keeps walking round it
 vec2 v=L.xy-(p-(q-vec2(11.6,28.))*Z);float m=length(v);float g=exp(-max(length(L.xy-p)-m+30.,0.)/24.)*L.z;
 vec2 c0=q-vec2(11.6,28.);float an=fract(atan(c0.y,c0.x)/6.2832-T*.16);float run=pow(an,7.)*(1.-smoothstep(.93,1.,an));
 float w=smoothstep(.72+px,.72-px,abs(d+.62)),i1=clamp(g+run*.85,0.,1.);
 vec3 c=P[5]*(.95+.55*l.z*fall)+P[6]*.05*exp(-dot(L.xy-p,L.xy-p)/9000.)*L.z+(noise(q*7.)-.5)*.010;c+=P[6]*exp(-max(-d-1.3,0.)/2.8)*g*.34;
 return mix(c,mix(mix(P[5]*.6+P[6]*.22,P[6]*.30+.05,D),mix(P[6],vec3(1),.45*i1),i1),w);}
vec3 ground(float dl){float a=exp(-dl*dl/120000.)*L.z,b=exp(-dl*dl/22000.)*L.z;return mix(mix(vec3(.745,.757,.778),vec3(.945,.943,.936),a)+b*vec3(.040,.034,.022),vec3(.048,.050,.056)+a*vec3(.112,.112,.113)+b*vec3(.030,.026,.018),D);}
// The table: lamp pool, one hairline through every hotspot, shadows, then the five objects.
vec3 table(vec2 p,float mag){
 float pw=smoothstep(WR-70.,WR+70.,length(p-WO));for(int i=0;i<9;i++)P[i]=mix(PB[i],PA[i],pw);
 float dl=length((p-L.xy)*vec2(1.,1.12));
 vec3 g=ground(dl);
 float ln=1.-smoothstep(.35/mag,1.05/mag,abs(p.y-LY));g=mix(g,mix(vec3(.30),vec3(.62),D),ln*mix(.42,.36,D)*(.55+.45*exp(-dl*dl/90000.)));
 float px=.75/(Z*K*mag);if(p.y<LY-112.||p.y>LY+196.)return g;float best=1e9;int bi=-1;vec2 bq=vec2(0);
 for(int i=0;i<5;i++){vec2 o=org(i),c=mid(i);if(abs(p.x-c.x)>112.)continue;
  float h=lift(i);vec2 v=(c-L.xy);float m=length(v);v*=min(h/HZ*1.5,46./max(m,1.));v=mix(vec2(1.5,3.)*h*.16,v,L.z);
  vec2 q=(p-o)/Z;float pen=(1.2+length(v)*.20+h*.12)/Z;float ds=shape(i,q-v/Z);
  float sh=1.-smoothstep(-pen,pen*1.25,ds);float ao=exp(-max(shape(i,q-vec2(.3,.8)),0.)/(i==2?5.:1.3));
  g*=1.-sh*mix(.34,.62,D)*(i==2?.80:1.)-ao*mix(.14,.25,D)*(i==2?.35:1.)*(1.-sh*.6);
  if(i==4){float a=max(dot(normalize(q-vec2(11.6,28.)),normalize(L.xy-c+1e-3)),0.);g+=P[6]*a*a*exp(-max(shape(4,q),0.)/4.)*mix(.05,.15,D);}
  if(i==3){float far=m;g+=P[0]*.05*D*exp(-max(length(q)-20.,0.)/7.)*smoothstep(330.,20.,far);}
  float d=shape(i,q);if(d<best){best=d;bi=i;bq=q;}}
 if(best<px){vec3 c=bi==0?face(0,bq,p,best,px):bi==1?face(1,bq,p,best,px):bi==2?face(2,bq,p,best,px):bi==3?face(3,bq,p,best,px):face(4,bq,p,best,px);float mx=max(c.r,max(c.g,c.b));c=mix(c/max(mx,1.),vec3(1),clamp((mx-1.)*.45,0.,.7));
  g=mix(g,c,smoothstep(px,-px,best));}
 return g;}
float smin(float a,float b,float k){float h=max(k-abs(a-b),0.)/k;return min(a,b)-h*h*k*.25;}
float drop(vec2 p){float e=H.w;vec2 q=(p-H.xy)/vec2(1.+e,1.-e);float a=(length(q)-H.z)*(1.-abs(e));if(Q.z<1.)return a;return smin(a,length(p-Q.xy)-Q.z,64.);}
vec3 seen(vec2 p){vec3 g=table(p,MAG);if(MIX<.004)return g;
 vec2 u=(p-H.xy)/160.+.5;vec4 a=texture2D(S,clamp(u,0.,1.));
 float dl=length((p-L.xy)*vec2(1.,1.12));vec3 b=ground(dl);
 float ln=1.-smoothstep(.35/MAG,1.05/MAG,abs(p.y-LY));b=mix(b,mix(vec3(.30),vec3(.62),D),ln*mix(.42,.36,D)*(.55+.45*exp(-dl*dl/90000.)));
 vec2 sv=(H.xy-L.xy);sv*=min(.07,12./max(length(sv),1.));float sa=0.;for(int i=0;i<20;i++){float t=float(i)*2.4;sa+=texture2D(S,clamp(u-(sv+vec2(cos(t),sin(t))*sqrt(float(i)+.5)*.92)/160.,0.,1.)).a;}
 b*=1.-sa/20.*mix(.34,.62,D);b=b*(1.-a.a)+a.rgb;
 return mix(g,b,MIX*smoothstep(126.,104.,length(p-H.xy)));}
void main(){vec2 p=vec2(gl_FragCoord.x,R.y*K-gl_FragCoord.y)/K;float d=H.z<1.?1e3:drop(p);vec3 c;
 vec2 tl=L.xy-H.xy;float tm=length(tl);vec2 ld=tl/max(tm,1.);
 if(d>.8){c=table(p,1.);
  if(H.z>1.){vec2 o=-ld*min(tm*.13,30.)*L.z+vec2(0.,4.);float s=drop(p-o);float sh=1.-smoothstep(-26.,20.,s);
   float ring=exp(-pow((s+15.)/13.,2.))*pow(max(dot(normalize(p-H.xy),-ld),0.),2.);vec2 cp=p-H.xy+ld*(H.z+9.);float spot=exp(-dot(cp,cp)/1500.);
   c*=1.-sh*mix(.30,.50,D)-.10*exp(-max(d,0.)/3.);c+=(ring*mix(.15,.085,D)+spot*mix(.10,.075,D))*L.z*smoothstep(-40.,10.,-s+6.)*mix(vec3(1.),P[4]*.6+.5,.5);}
 }else{vec2 e=vec2(.8,0);vec2 n=normalize(vec2(drop(p+e)-drop(p-e),drop(p+e.yx)-drop(p-e.yx))+1e-5);
  vec2 rel=p-H.xy;vec2 m=H.xy+rel/MAG;float far=length(rel);m=mix(m,p-n*min(-d,40.)*.35,smoothstep(H.z*1.02,H.z*1.35,far));
  float w=H.z*.30,q=1.-clamp(-d/w,0.,1.);float sl=1.-sqrt(max(1.-q*q,0.));sl=mix(sl,q*q*q,.35);
  vec2 o=n*sl*(H.z*(1.-1./MAG)+20.);vec3 g;
  if(q>0.){g=vec3(0);for(int i=0;i<4;i++){float u=1.+(float(i)-1.5)*.035;vec2 s=m+o*u;float ca=.085*q*q;if(i<1)g.r+=seen(s+o*ca).r;else if(i<3)g.g+=.5*seen(s).g;else g.b+=seen(s-o*ca).b;}}else g=seen(m);
  float dif=dot(n,ld);
  g*=mix(1.012,1.10,D);g*=1.-mix(.26,.12,D)*pow(q,4.)*(1.-.7*max(dif,0.));
  float a1=pow(max(dif,0.),7.)*exp(-pow((d+H.z*.095)/(H.z*.034),2.));
  float b1=pow(max(-dif,0.),2.5)*exp(-pow((d+H.z*.06)/(H.z*.07),2.));
  g+=L.z*(a1*mix(.66,.42,D)+b1*mix(.17,.12,D)*(P[4]*.5+.7));
  g+=smoothstep(1.5,.0,abs(d+1.))*(mix(.06,.07,D)+.75*pow(max(dif,0.),2.5)*L.z+.34*pow(max(-dif,0.),4.));
  g-=smoothstep(1.4,0.,abs(d-.1))*mix(.20,.0,D);
  c=d>-.8?mix(g,table(p,1.)*.82,smoothstep(-.8,.8,d)):g;}
 c+=(hash(gl_FragCoord.xy+fract(T)*61.)-.5)/mix(170.,120.,D);
 float mx=max(c.r,max(c.g,c.b));c=mix(c/max(mx,1.),vec3(1),clamp((mx-1.)*.45,0.,.7));gl_FragColor=vec4(c,1.);}
