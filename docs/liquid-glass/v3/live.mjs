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

const M=(type,x,y,o={})=>cmd('Input.dispatchMouseEvent',{type,x,y,button:o.b??'none',buttons:o.d??0,clickCount:o.b?1:0});
const move=async(x0,y0,x1,y1,d=0)=>{for(let i=1;i<=20;i++){const e=i/20;await M('mouseMoved',x0+(x1-x0)*e,y0+(y1-y0)*e,{d,b:d?'left':undefined});await nap(16);}};
const click=async(x,y)=>{await M('mousePressed',x,y,{b:'left',d:1});await nap(50);await M('mouseReleased',x,y,{b:'left'});};
const key=async(k,c)=>{await cmd('Input.dispatchKeyEvent',{type:'keyDown',key:k,code:k,windowsVirtualKeyCode:c});await cmd('Input.dispatchKeyEvent',{type:'keyUp',key:k,code:k,windowsVirtualKeyCode:c});await nap(120);};
let n=0;const snap=async l=>{const r=await cmd('Page.captureScreenshot',{format:'png'});fs.writeFileSync(`${out}${n++}.png`,Buffer.from(r.result.data,'base64'));console.log(l,await ev(`JSON.stringify([...document.querySelectorAll('[aria-checked=true],[aria-pressed=true]')].map(e=>e.getAttribute('aria-label')||e.innerText.replace(/\\s+/g,' ')).concat([document.activeElement.getAttribute('aria-label')||document.activeElement.innerText.slice(0,8).replace(/\\s+/g,' '),[...document.querySelectorAll('.k')].map(e=>e.innerText.replace(/\\s+/g,'')).join('|')]))`));};
await nap(1500);await move(300,400,752,200);await click(752,200);await nap(1400);await snap('click moon');
await M('mousePressed',752,200,{b:'left',d:1});await move(752,200,400,240,1);await snap('dragging');await M('mouseReleased',400,240,{b:'left'});await nap(1300);await snap('dropped');
await move(400,240,312,548);await nap(700);await snap('hover busy');
await move(312,548,90,30);await click(95,30);await nap(220);await snap('colour wave');await nap(1200);
await move(95,30,560,420);await nap(60);await M('mousePressed',560,420,{b:'left',d:1});await nap(140);await snap('trail+click');await M('mouseReleased',560,420,{b:'left'});
await key('Tab',9);await snap('tab1');await key('ArrowRight',39);await nap(1200);await snap('arrow');
for(let i=0;i<9;i++){await key('Tab',9);console.log(i,await ev(`document.activeElement.getAttribute('aria-label')||document.activeElement.innerText||document.activeElement.name`));}
console.log(await ev(`JSON.stringify([...document.querySelectorAll('button,input')].map(e=>[e.getAttribute('aria-label')||e.innerText.replace(/\\s+/g,' '),e.getBoundingClientRect().width|0,e.getBoundingClientRect().height|0]).filter(x=>!x[0]||x[1]<24||x[2]<24))`));
await cmd('Browser.close');await nap(600);try{p.kill();}catch{}try{fs.rmSync(dir,{recursive:true,force:true,maxRetries:5});}catch{}
process.exit(0);
