import { ZONES, type Save } from './model';
export interface Input { x: number; y: number; aimX: number; aimY: number; aiming: boolean; drill: boolean; boost: boolean; magnet: boolean; }
interface Node { x: number; y: number; size: number; progress: number; respawn: number; kind: number; }
interface Particle { x: number; y: number; vx: number; vy: number; life: number; max: number; color: string; }
interface Shard { x: number; y: number; vx: number; vy: number; phase: number; }
export class MiningGame {
  x = 0; y = 20; vx = 0; vy = 0; time = 0; energy = 100; pulse = 0; pulseCooldown = 0; zoom = 1; offsetX = 0; offsetY = 0; target: Node | null = null; nodes: Node[] = []; particles: Particle[] = []; shards: Shard[] = []; mined = 0; shake = 0;
  width = 1000; height = 700; dpr = 1; active = false; reduced = false;
  input: Input = {x:0,y:0,aimX:0,aimY:0,aiming:false,drill:false,boost:false,magnet:false};
  constructor(public canvas: HTMLCanvasElement, public save: Save, public changed: () => void, public chime: (frequency:number) => void) { this.makeNodes(); }
  makeNodes() { this.nodes = []; for(let i=0;i<30;i++){ const a=i*2.399; const r= i === 0 ? 85 : 100+Math.sqrt(i/30)*480; this.nodes.push({x:Math.cos(a)*r,y:Math.sin(a)*r*.62,size:20+(i*7%19),progress:0,respawn:0,kind:i%3}); } this.shards=[]; this.x=0;this.y=20;this.vx=0;this.vy=0; }
  resize() { const rect=this.canvas.getBoundingClientRect(); this.width=rect.width;this.height=rect.height;this.dpr=Math.min(window.devicePixelRatio||1,2);this.canvas.width=rect.width*this.dpr;this.canvas.height=rect.height*this.dpr; }
  get scale() { return Math.min(this.width/1300,this.height/820)*1.03*this.zoom; }
  toWorld(x:number,y:number) {return {x:(x-this.width*.53-this.offsetX)/this.scale,y:(y-this.height*.51-this.offsetY)/this.scale};}
  zoomAt(delta:number,x:number,y:number) {const next=Math.max(.65,Math.min(1.8,this.zoom*Math.exp(-delta*.001)));const k=next/this.zoom;this.offsetX=(x-this.width*.53)-(x-this.width*.53-this.offsetX)*k;this.offsetY=(y-this.height*.51)-(y-this.height*.51-this.offsetY)*k;this.zoom=next;}
  update(dt:number) {
    this.time+=dt;if(!this.active)return; dt=Math.min(dt,.035); const i=this.input;
    const boosting=i.boost&&this.energy>1&&(Math.abs(i.x)+Math.abs(i.y)>.05); const accel=boosting?650:260;
    this.vx+=i.x*accel*dt;this.vy+=i.y*accel*dt;this.vx*=Math.exp(-3*dt);this.vy*=Math.exp(-3*dt);this.x+=this.vx*dt;this.y+=this.vy*dt;
    const boundary=Math.hypot(this.x/600,this.y/370);if(boundary>1){this.x/=boundary;this.y/=boundary;this.vx*=.5;this.vy*=.5;}
    this.energy=Math.max(0,Math.min(100,this.energy+(boosting?-34/this.save.upgrades.boost:23)*dt));
    this.pulseCooldown=Math.max(0,this.pulseCooldown-dt);this.pulse=Math.max(0,this.pulse-dt);
    if(i.magnet&&this.pulseCooldown===0){this.pulse=1;this.pulseCooldown=1.8;this.chime(220);}
    const range=145;let best=Infinity;this.target=null;
    for(const n of this.nodes){if(n.respawn>0){n.respawn-=dt;if(n.respawn<=0)n.progress=0;continue;}const d=Math.hypot(n.x-this.x,n.y-this.y);const aim=i.aiming?Math.hypot(n.x-i.aimX,n.y-i.aimY):d;if(d<range&&aim<best){best=aim;this.target=n;}}
    if(i.drill&&this.target){const n=this.target;n.progress+=dt*(.4+this.save.upgrades.drill*.22);if(Math.random()<.55)this.spark(n.x,n.y-22,2);if(n.progress>=1){n.respawn=12;n.progress=0;this.mined++;this.shake=this.reduced?0:4;this.spark(n.x,n.y-20,24);for(let j=0;j<5;j++){const a=j*1.26;this.shards.push({x:n.x,y:n.y-15,vx:Math.cos(a)*45,vy:Math.sin(a)*30,phase:j});}this.chime(640);this.changed();}}
    const radius=110+this.save.upgrades.magnet*65;
    this.shards=this.shards.filter(s=>{s.phase+=dt;s.vx*=Math.exp(-2*dt);s.vy*=Math.exp(-2*dt);const d=Math.hypot(s.x-this.x,s.y-this.y);if(d<38||(this.pulse>0&&d<radius)){const f=d<38?8:5;s.x+=(this.x-s.x)*f*dt;s.y+=(this.y-s.y)*f*dt;if(d<18){const zone=ZONES[this.save.zone]??ZONES[0];this.save.credits+=zone.value;this.save.inventory[this.save.zone]=(this.save.inventory[this.save.zone]??0)+1;this.spark(this.x,this.y-20,5);this.chime(880);this.changed();return false;}}s.x+=s.vx*dt;s.y+=s.vy*dt;return true;});
    this.particles=this.particles.filter(p=>{p.life-=dt;p.x+=p.vx*dt;p.y+=p.vy*dt;return p.life>0;});this.shake*=.9;
  }
  spark(x:number,y:number,count:number){const color=(ZONES[this.save.zone]??ZONES[0]).color;for(let j=0;j<count;j++){const a=Math.random()*Math.PI*2;const life=.3+Math.random()*.5;this.particles.push({x,y,vx:Math.cos(a)*90,vy:Math.sin(a)*70,life,max:life,color});}}
  render() {
    const c=this.canvas.getContext('2d');if(!c)return; const w=this.width,h=this.height,t=this.time,z=ZONES[this.save.zone]??ZONES[0];c.setTransform(this.dpr,0,0,this.dpr,0,0);c.clearRect(0,0,w,h);
    const bg=c.createLinearGradient(0,0,w,h);bg.addColorStop(0,'#080e20');bg.addColorStop(.55,'#10152d');bg.addColorStop(1,'#080f22');c.fillStyle=bg;c.fillRect(0,0,w,h);
    for(let j=0;j<3;j++){const g=c.createRadialGradient(w*(.25+j*.29),h*(.25+j*.16),0,w*(.25+j*.29),h*(.25+j*.16),w*.4);g.addColorStop(0,j===1?'#42356a25':'#1e638522');g.addColorStop(1,'#00000000');c.fillStyle=g;c.fillRect(0,0,w,h);}
    for(let j=0;j<220;j++){const sx=((Math.sin(j*127.1)*43758.5)%1+1)%1*w,sy=((Math.sin(j*311.7)*23421.3)%1+1)%1*h;c.globalAlpha=.2+(.5+.5*Math.sin(t*.7+j))*.5;c.fillStyle=j%4===0?'#95c8e8':'#b4afdc';c.beginPath();c.arc(sx-this.x*.012,sy-this.y*.012,j%13===0?1.7:.8,0,Math.PI*2);c.fill();}c.globalAlpha=1;
    // distant planet and drifting fragments
    const pg=c.createRadialGradient(w*.82-20,h*.17-25,2,w*.82,h*.17,65);pg.addColorStop(0,'#263650');pg.addColorStop(1,'#0d1527');c.fillStyle=pg;c.beginPath();c.arc(w*.82,h*.17,65,0,Math.PI*2);c.fill();c.strokeStyle='#40526944';c.lineWidth=1;c.stroke();
    c.save();c.translate(w*.53+this.offsetX+(Math.random()-.5)*this.shake,h*.51+this.offsetY);c.scale(this.scale,this.scale);
    for(let j=0;j<16;j++){const a=j*2.4,r=680+(j%4)*45;const x=Math.cos(a)*r,y=Math.sin(a)*r*.6+Math.sin(t*.2+j)*5;c.fillStyle='#27314a';this.poly(c,[[x-12,y],[x-8,y-11],[x+9,y-7],[x+15,y+3],[x,y+10]]);}
    const rim: [number,number][]=[];for(let j=0;j<64;j++){const a=j/64*Math.PI*2,r=1+Math.sin(j*3.4)*.032+Math.cos(j*1.7)*.026;rim.push([Math.cos(a)*640*r,Math.sin(a)*390*r]);}
    c.save();c.translate(0,38);c.fillStyle='#111a2e';this.poly(c,rim);c.restore();c.fillStyle=z.ground;this.poly(c,rim);c.strokeStyle='#62708944';c.lineWidth=2;c.stroke();
    const ground=c.createRadialGradient(0,-25,10,0,0,600);ground.addColorStop(0,'#45506a55');ground.addColorStop(1,'#0b142944');c.fillStyle=ground;this.poly(c,rim);
    // fractured crater rim
    for(let j=0;j<52;j++){const a=j/52*Math.PI*2;const x=Math.cos(a)*605,y=Math.sin(a)*367;c.fillStyle=j%3===0?'#45516a':'#34425b';this.poly(c,[[x-28,y+10],[x-20,y-13],[x+5,y-24-(j%3)*8],[x+29,y-4],[x+19,y+15]]);c.strokeStyle='#64738a33';c.stroke();}
    c.save();c.scale(1,.62);c.strokeStyle='#6f819d16';c.lineWidth=1;for(let r=150;r<570;r+=85){c.beginPath();c.arc(0,0,r,0,Math.PI*2);c.stroke();}c.restore();
    for(let j=0;j<115;j++){const a=j*2.4,r=50+Math.sqrt(j/115)*530;const x=Math.cos(a)*r,y=Math.sin(a)*r*.61;c.fillStyle=j%3?'#74829825':'#111c3444';c.beginPath();c.ellipse(x,y,2+j%6,1+j%3,0,0,Math.PI*2);c.fill();if(j%9===0){c.strokeStyle='#72809a24';c.beginPath();c.moveTo(x,y);c.lineTo(x+22,y-6);c.lineTo(x+35,y+3);c.stroke();}}
    // landing ring
    c.strokeStyle='#6bf5e938';c.lineWidth=2;c.beginPath();c.ellipse(0,15,63,34,0,0,Math.PI*2);c.stroke();c.setLineDash([6,12]);c.beginPath();c.ellipse(0,15,76,42,0,0,Math.PI*2);c.stroke();c.setLineDash([]);c.fillStyle='#8da6bd';c.font='9px monospace';c.textAlign='center';c.fillText('LANDING PAD',0,70);
    const objects=[...this.nodes.map(n=>({y:n.y,node:n})),{y:this.y,node:null}].sort((a,b)=>a.y-b.y);
    for(const obj of objects){if(obj.node){const n=obj.node;if(n.respawn>0){c.fillStyle='#18283b';c.beginPath();c.ellipse(n.x,n.y,n.size,8,0,0,Math.PI*2);c.fill();continue;}const color=n.kind===1?z.secondary:z.color;this.crystal(c,n.x,n.y,n.size,color,t);if(n===this.target&&this.active){c.strokeStyle=z.color;c.lineWidth=1.5;c.beginPath();c.ellipse(n.x,n.y,n.size+13,(n.size+13)*.5,0,0,Math.PI*2);c.stroke();c.fillStyle='#090f25';c.fillRect(n.x-25,n.y-n.size*2.1-15,50,5);c.fillStyle=z.color;c.fillRect(n.x-25,n.y-n.size*2.1-15,50*n.progress,5);}}else this.mech(c,t);}
    if(this.active&&this.input.drill&&this.target){const n=this.target;c.save();c.shadowColor=z.color;c.shadowBlur=17;c.strokeStyle=z.color;c.lineWidth=4;c.beginPath();c.moveTo(this.x+19,this.y-26);c.lineTo(n.x,n.y-25);c.stroke();c.strokeStyle='#efffff';c.lineWidth=1.4;c.stroke();c.restore();}
    if(this.pulse>0){c.strokeStyle=z.color;c.globalAlpha=this.pulse*.55;c.lineWidth=3;c.beginPath();c.ellipse(this.x,this.y,(1-this.pulse)*(110+this.save.upgrades.magnet*65),(1-this.pulse)*(110+this.save.upgrades.magnet*65)*.65,0,0,Math.PI*2);c.stroke();c.globalAlpha=1;}
    for(const s of this.shards){c.save();c.shadowColor=z.color;c.shadowBlur=12;c.fillStyle=z.color;this.poly(c,[[s.x,s.y-8+Math.sin(s.phase*3)*3],[s.x+5,s.y],[s.x,s.y+6],[s.x-5,s.y]]);c.restore();}
    for(const p of this.particles){c.globalAlpha=p.life/p.max;c.fillStyle=p.color;c.fillRect(p.x,p.y,3,3);}c.globalAlpha=1;c.restore();
    const vignette=c.createRadialGradient(w*.5,h*.5,w*.2,w*.5,h*.5,w*.7);vignette.addColorStop(0,'#03081700');vignette.addColorStop(1,'#03081799');c.fillStyle=vignette;c.fillRect(0,0,w,h);
  }
  poly(c:CanvasRenderingContext2D,points:[number,number][]) {c.beginPath();points.forEach(([x,y],i)=>i?c.lineTo(x,y):c.moveTo(x,y));c.closePath();c.fill();}
  crystal(c:CanvasRenderingContext2D,x:number,y:number,size:number,color:string,t:number){c.save();c.translate(x,y);const glow=c.createRadialGradient(0,-10,0,0,-10,size*2.3);glow.addColorStop(0,color+'28');glow.addColorStop(1,color+'00');c.fillStyle=glow;c.fillRect(-size*2.3,-size*2.5,size*4.6,size*4);c.fillStyle='#0b152966';c.beginPath();c.ellipse(0,4,size*1.1,size*.35,0,0,Math.PI*2);c.fill();for(let j=0;j<3;j++){const dx=(j-1)*size*.53,dy=j===1?-size*1.85:-size*(1.05+j*.12);c.fillStyle=color;c.globalAlpha=.85;this.poly(c,[[dx,dy],[dx+size*.3,dy+size*.35],[dx+size*.25,-3],[dx,-1],[dx-size*.28,-7],[dx-size*.3,dy+size*.3]]);c.globalAlpha=1;c.fillStyle='#ffffff44';this.poly(c,[[dx,dy],[dx+size*.3,dy+size*.35],[dx+size*.25,-3],[dx,-1]]);c.strokeStyle='#efffff88';c.lineWidth=.7;c.beginPath();c.moveTo(dx,dy);c.lineTo(dx,-1);c.stroke();}c.fillStyle='#ecffff';c.globalAlpha=.5+.5*Math.sin(t*2+x);c.fillRect(-2,-size*1.9-8,3,3);c.restore();}
  mech(c:CanvasRenderingContext2D,t:number){const x=this.x,y=this.y;const bob=this.reduced?0:Math.sin(t*3)*2;c.save();c.translate(x,y+bob);c.fillStyle='#040c1a77';c.beginPath();c.ellipse(0,6,29,12,0,0,Math.PI*2);c.fill();if(this.active&&(Math.hypot(this.vx,this.vy)>12||this.input.boost)){c.fillStyle='#63f5ed';c.shadowColor='#63f5ed';c.shadowBlur=16;this.poly(c,[[-16,-12],[-9,-12],[-12,13+Math.random()*13]]);this.poly(c,[[10,-12],[17,-12],[14,13+Math.random()*13]]);c.shadowBlur=0;}c.fillStyle='#748497';c.fillRect(-22,-34,10,25);c.fillRect(13,-34,10,25);c.fillStyle='#9ba6ae';c.fillRect(-15,-12,12,15);c.fillRect(5,-12,12,15);c.fillStyle='#e6d9c2';c.beginPath();c.roundRect(-18,-43,36,34,8);c.fill();c.strokeStyle='#fff7da';c.lineWidth=2;c.stroke();c.fillStyle='#152c3e';c.beginPath();c.roundRect(-13,-38,26,14,5);c.fill();c.fillStyle='#79fff0';c.shadowColor='#79fff0';c.shadowBlur=8;c.fillRect(-9,-34,18,5);c.shadowBlur=0;c.fillStyle='#b9a98c';c.fillRect(-13,-18,26,6);c.fillStyle='#f2e3c6';c.beginPath();c.roundRect(18,-28,15,12,4);c.fill();c.fillStyle='#647b91';this.poly(c,[[31,-29],[43,-24],[31,-17]]);c.fillStyle='#faac69';c.fillRect(-5,-23,10,3);c.restore();}
}