// node shot.mjs <page> <out prefix> <steps file or json>: deterministic frames, 2x screenshots
import {spawn} from 'node:child_process';import fs from 'node:fs';import os from 'node:os';import path from 'node:path';
const [,,page,out,steps]=process.argv,port=9333+Math.floor(Math.random()*500),dir=fs.mkdtempSync(path.join(os.tmpdir(),'shot-'));
const p=spawn('C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',['--headless=new','--remote-debugging-port='+port,'--user-data-dir='+dir,'--no-first-run','--disable-extensions','--ignore-gpu-blocklist','about:blank'],{stdio:'ignore'});
const nap=ms=>new Promise(r=>setTimeout(r,ms));let ws;
for(let i=0;i<60&&!ws;i++){try{const l=await(await fetch(`http://127.0.0.1:${port}/json`)).json();const t=l.find(x=>x.type==='page');if(t)ws=new WebSocket(t.webSocketDebuggerUrl);}catch{}await nap(200);}
if(ws.readyState!==1)await new Promise(r=>ws.onopen=r);
let id=0;const wait=new Map();ws.onmessage=e=>{const m=JSON.parse(e.data);if(m.id)wait.get(m.id)(m);else if(m.method==='Runtime.consoleAPICalled'||m.method==='Runtime.exceptionThrown')console.log('LOG',String(m.params.exceptionDetails?.exception?.description??JSON.stringify(m.params.args?.map(a=>a.value))).slice(0,900));};
const cmd=(method,params={})=>new Promise(r=>{wait.set(++id,r);ws.send(JSON.stringify({id,method,params}));});
const ev=async x=>{const r=await cmd('Runtime.evaluate',{expression:x,awaitPromise:true,returnByValue:true});if(r.result.exceptionDetails)console.log('ERR',r.result.exceptionDetails.exception?.description);return r.result.result?.value;};
await cmd('Runtime.enable');await cmd('Page.enable');await cmd('Emulation.setDeviceMetricsOverride',{width:1120,height:720,deviceScaleFactor:2,mobile:false});
await cmd('Page.navigate',{url:'file:///'+path.resolve(page).replaceAll('\\','/')});await nap(1200);
if(out==='fps'){console.log(await ev(`new Promise(r=>{let n=0,s=performance.now();const f=()=>{n++;c.set({m:[300+n*3%500,200]});if(performance.now()-s>3000)r('fps '+(n/3).toFixed(0));else requestAnimationFrame(f)};requestAnimationFrame(f)})`));console.log(await ev(`(()=>{const g=document.querySelector('[data-gl]').getContext('webgl'),px=new Uint8Array(4);let s=performance.now();for(let i=0;i<60;i++){c.frame(performance.now());g.readPixels(0,0,1,1,g.RGBA,g.UNSIGNED_BYTE,px);}return 'ms/frame incl. GPU '+((performance.now()-s)/60).toFixed(1)})()`));}
else{await ev(`cancelAnimationFrame(c.raf);window.requestAnimationFrame=()=>0;window.now=c.last||0;window.go=(ms,f)=>{for(let i=0;i<ms/16;i++){f&&f(i);now+=16;c.frame(now);}};1`);
let n=0;for(const s of JSON.parse(fs.existsSync(steps)?fs.readFileSync(steps,'utf8'):steps)){const v=await ev(s);if(v!==undefined&&v!==null)console.log(v);await ev('c.frame(now);0');const r=await cmd('Page.captureScreenshot',{format:'png'});fs.writeFileSync(`${out}${n++}.png`,Buffer.from(r.result.data,'base64'));}}
console.log(await ev(`(()=>{const g=document.createElement('canvas').getContext('webgl'),d=g.getExtension('WEBGL_debug_renderer_info');return g.getParameter(d.UNMASKED_RENDERER_WEBGL)})()`));
await cmd('Browser.close');await nap(600);try{p.kill();}catch{}try{fs.rmSync(dir,{recursive:true,force:true,maxRetries:5});}catch{}
process.exit(0);
