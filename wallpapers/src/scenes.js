// Computer Science wallpapers. Every scene is a pure function of time, drawn in units where the height is 1080.
const TAU=Math.PI*2, clamp=(x,a=0,b=1)=>Math.min(b,Math.max(a,x)), mix=(a,b,t)=>a+(b-a)*t;
const ss=(a,b,x)=>{const t=clamp((x-a)/(b-a));return t*t*(3-2*t)};
const hash=(...n)=>{let h=2166136261;for(const v of n){h=Math.imul(h^(v|0),16777619);h^=h>>>13;h=Math.imul(h,1540483477);h^=h>>>15}return (h>>>0)/4294967296};
const hex=h=>[1,3,5].map(i=>parseInt(h.slice(i,i+2),16));
const rgba=(c,a)=>`rgba(${c[0]|0},${c[1]|0},${c[2]|0},${a})`;
const ramp=(cs,t)=>{t=clamp(t)*(cs.length-1);const i=Math.min(cs.length-2,t|0),f=t-i;return cs[i].map((v,k)=>mix(v,cs[i+1][k],f))};
const THEME={
 dark:{dark:true,bg:['#070b1a','#0d1430','#0a1024'].map(hex),line:hex('#6f86d6'),ink:hex('#e8eeff'),cs:['#3ee6c4','#4f9dff','#8b6cff','#ff7ac6'].map(hex),wall:hex('#7d8fd0')},
 light:{dark:false,bg:['#f3f5ff','#e6ebfd','#f6eefb'].map(hex),line:hex('#5a6bb0'),ink:hex('#27315c'),cs:['#0fae9a','#2f7df0','#7450f0','#e0529c'].map(hex),wall:hex('#6b7bb8'),foot:hex('#b9c5f4'),side:hex('#4c63c4'),halo:hex('#93b0ff')}};
function layer(W,H,paint){let c,k;return g=>{const w=g.canvas.width,h=g.canvas.height;if(!c||c.width!==w||c.height!==h){c=document.createElement("canvas");c.width=w;c.height=h;const q=c.getContext("2d",{alpha:false});q.setTransform(h/H,0,0,h/H,0,0);paint(q)}g.save();g.setTransform(1,0,0,1,0,0);g.drawImage(c,0,0);g.restore()}}
function backdrop(g,W,H,th){
  const a=g.createLinearGradient(0,0,W,H);th.bg.forEach((c,i)=>a.addColorStop(i/2,rgba(c,1)));g.fillStyle=a;g.fillRect(0,0,W,H);
  for(const [x,y,r,i,k] of [[.18,.2,.75,2,.16],[.85,.75,.8,1,.14],[.7,.1,.5,0,.07]]){
    const q=g.createRadialGradient(W*x,H*y,0,W*x,H*y,H*r);q.addColorStop(0,rgba(th.cs[i],k));q.addColorStop(1,rgba(th.cs[i],0));g.fillStyle=q;g.fillRect(0,0,W,H)}
  // A blue glow from the left, behind the desktop icons, whose names are white. It is gone before the chip and faint at the bar.
  if(th.side){const c=document.createElement('canvas'),w=c.width=480,h=c.height=270,s=c.getContext('2d'),d=s.createImageData(w,h);
    for(let j=0;j<h;j++)for(let i=0;i<w;i++){const x=(i+.5)/w,y=(j+.5)/h,k=1-ss(.34,1.16,Math.hypot((x+.06)/.66,(y-.42)/1.3)),o=(j*w+i)*4;
      for(let q=0;q<3;q++)d.data[o+q]=mix(th.halo[q],th.side[q],ss(0,.8,k));d.data[o+3]=255*.86*k*(1-.72*ss(.84,.975,y))}
    s.putImageData(d,0,0);g.imageSmoothingEnabled=true;g.imageSmoothingQuality='high';g.drawImage(c,0,0,W,H)}
  // the ground the dock stands on, so that its shadow falls on colour and not on white
  if(th.foot){const f=g.createLinearGradient(0,H*.70,0,H);for(let i=0;i<=8;i++)f.addColorStop(i/8,rgba(th.foot,.75*ss(0,1,i/8)));g.fillStyle=f;g.fillRect(0,H*.70,W,H*.30)}
}
const GLOW=new Map();
function glow(g,x,y,r,c,a){const n=c.map(v=>Math.round(clamp(v/255)*15)*17),id=n.join();let p=GLOW.get(id);
  if(!p){p=document.createElement('canvas');p.width=p.height=128;const h=p.getContext('2d'),q=h.createRadialGradient(64,64,0,64,64,64);q.addColorStop(0,rgba(n,1));q.addColorStop(.35,rgba(n,.35));q.addColorStop(1,rgba(n,0));h.fillStyle=q;h.fillRect(0,0,128,128);GLOW.set(id,p)}
  const o=g.globalAlpha;g.globalAlpha=o*clamp(a);g.drawImage(p,x-r,y-r,2*r,2*r);g.globalAlpha=o}

// 1. A* finding its way through a maze, one maze after another.
function pathfinder(W,H,th){
  const S=36,C=Math.ceil(W/S),R=Math.ceil(H/S),ox=(W-C*S)/2,oy=(H-R*S)/2,N=C*R,T=15,memo=new Map();
  function solve(seed){
    if(memo.has(seed))return memo.get(seed);
    for(let k=0;;k++){
      const wall=new Uint8Array(N);
      for(let i=0;i<C*R/11;i++){let x=hash(seed,k,i,1)*C|0,y=hash(seed,k,i,2)*R|0;const d=hash(seed,k,i,3)<.5,l=2+hash(seed,k,i,4)*5|0;for(let j=0;j<l;j++){const X=x+(d?j:0),Y=y+(d?0:j);if(X<C&&Y<R)wall[Y*C+X]=1}}
      const s=(3+(hash(seed,k,7)*(R-8)|0))*C+3,e=(3+(hash(seed,k,8)*(R-8)|0))*C+C-4;wall[s]=wall[e]=0;
      const G=new Float32Array(N).fill(1e9),from=new Int32Array(N).fill(-1),order=[],done=new Uint8Array(N),open=[s];G[s]=0;
      const h=i=>.82*(Math.abs(i%C-e%C)+Math.abs((i/C|0)-(e/C|0)));
      while(open.length){let b=0;for(let i=1;i<open.length;i++)if(G[open[i]]+h(open[i])<G[open[b]]+h(open[b]))b=i;const u=open.splice(b,1)[0];if(done[u])continue;done[u]=1;order.push(u);if(u===e)break;
        const x=u%C,y=u/C|0;for(const [dx,dy] of [[1,0],[0,1],[0,-1],[-1,0]]){const X=x+dx,Y=y+dy,v=Y*C+X;if(X<0||Y<0||X>=C||Y>=R||wall[v]||done[v])continue;if(G[u]+1<G[v]){G[v]=G[u]+1;from[v]=u;open.push(v)}}}
      if(!done[e]||order.length<N*.12)continue;
      const path=[];for(let u=e;u>=0;u=from[u])path.unshift(u);
      const r={wall,order,path,G,s,e,max:G[e]};memo.set(seed,r);if(memo.size>3)memo.delete(memo.keys().next().value);return r}}
  const box=(g,i,k)=>{const s=(S-5)*k,x=ox+(i%C+.5)*S-s/2,y=oy+((i/C|0)+.5)*S-s/2;g.beginPath();g.roundRect(x,y,s,s,7*k);g.fill()};
  const base=layer(W,H,g=>{backdrop(g,W,H,th);g.fillStyle=rgba(th.line,th.dark?.20:.22);for(let i=0;i<N;i++)g.fillRect(ox+(i%C+.5)*S-1,oy+((i/C|0)+.5)*S-1,2,2)});
  return (g,t)=>{
    base(g);
    const n=Math.floor(t/T),u=t-n*T,m=solve(n+11),out=1-ss(T-1.4,T-.1,u),inn=ss(0,.9,u);
    g.fillStyle=rgba(th.wall,(th.dark?.17:.20)*out*inn);for(let i=0;i<N;i++)if(m.wall[i])box(g,i,1);
    const speed=m.order.length/7.5,head=(u-.8)*speed;
    m.order.forEach((c,i)=>{const a=(head-i)/speed;if(a<0)return;const p=clamp(a/.35),pop=p<1?1-Math.pow(1-p,3):1;
      const f=Math.exp(-a*1.5);g.fillStyle=rgba(ramp(th.cs,m.G[c]/m.max),((th.dark?.13:.17)+(th.dark?.62:.5)*f)*out);box(g,c,.45+.55*pop)});
    const pt=i=>[ox+(i%C+.5)*S,oy+((i/C|0)+.5)*S],q=ss(8.5,10.6,u)*(m.path.length-1);
    if(q>0){const k=Math.floor(q),pts=m.path.slice(0,k+1).map(pt);if(k<m.path.length-1){const a=pt(m.path[k]),b=pt(m.path[k+1]);pts.push([mix(a[0],b[0],q-k),mix(a[1],b[1],q-k)])}
      const gr=g.createLinearGradient(pt(m.s)[0],0,pt(m.e)[0],0);th.cs.forEach((c,i)=>gr.addColorStop(i/3,rgba(th.dark?c.map(v=>mix(v,255,.35)):c,out)));
      g.lineJoin=g.lineCap='round';for(const [w,a] of [[22,.12],[13,.2],[5,1]]){g.globalAlpha=a;g.strokeStyle=gr;g.lineWidth=w;g.beginPath();pts.forEach((p,i)=>i?g.lineTo(...p):g.moveTo(...p));g.stroke()}g.globalAlpha=1;
      glow(g,...pts[pts.length-1],46,th.cs[3],.55*out)}
    for(const [i,c] of [[m.s,0],[m.e,3]]){const p=pt(i),b=.5+.5*Math.sin(t*2.4);glow(g,...p,58,th.cs[c],(.35+.2*b)*out*inn);g.fillStyle=rgba(th.dark?th.ink:th.cs[c],out*inn);g.beginPath();g.arc(...p,8,0,TAU);g.fill()}
  }}

// 2. A neural network thinking: signals run from layer to layer.
function neural(W,H,th){
  const L=[6,10,13,13,10,7,4],X=i=>W*(.09+.82*i/(L.length-1)),nodes=L.map((n,i)=>Array.from({length:n},(_,j)=>{const gap=Math.min(82,840/n);return{x:X(i)+(hash(i,j,1)-.5)*44,y:H*.475+(j-(n-1)/2)*gap+(hash(i,j,2)-.5)*18,r:4.5+hash(i,j,3)*4.5}}));
  const edges=[];for(let i=0;i<L.length-1;i++)nodes[i].forEach((_,a)=>nodes[i+1].forEach((_,b)=>{const w=hash(i,a,b,9);if(w>.34)edges.push({i,a,b,w})}));
  const pos=(i,j,t)=>{const n=nodes[i][j];return[n.x+7*Math.sin(t*.4+i*2.1+j*1.7),n.y+7*Math.cos(t*.33+i*1.3+j*2.3)]},P=3.4,D=1.05;
  const lit=(i,j,k)=>hash(i,j,k,5)<.5?.25:1;
  const base=layer(W,H,g=>backdrop(g,W,H,th));
  return (g,t)=>{
    base(g);g.lineWidth=1.1;
    const p=nodes.map((l,i)=>l.map((_,j)=>pos(i,j,t))),bez=(e)=>{const a=p[e.i][e.a],b=p[e.i+1][e.b],d=(b[0]-a[0])*.45;return[a,[a[0]+d,a[1]],[b[0]-d,b[1]],b]};
    const at=(q,u)=>{const v=1-u;return[0,1].map(k=>v*v*v*q[0][k]+3*v*v*u*q[1][k]+3*v*u*u*q[2][k]+u*u*u*q[3][k])};
    const Q=edges.map(bez);
    for(let i=0;i<L.length-1;i++)for(let b=0;b<3;b++){g.strokeStyle=rgba(ramp(th.cs,(i+.5)/(L.length-1)),(th.dark?.05:.08)+(th.dark?.13:.15)*(b+.5)*.22);g.beginPath();edges.forEach((e,n)=>{if(e.i!==i||Math.min(2,(e.w-.34)/.22|0)!==b)return;const q=Q[n];g.moveTo(...q[0]);g.bezierCurveTo(...q[1],...q[2],...q[3])});g.stroke()}
    g.lineCap='butt';const heat=nodes.map(l=>l.map(()=>0)),k1=Math.floor(t/P);
    for(let k=k1-3;k<=k1;k++){const a=(t-k*P)/D;
      edges.forEach((e,n)=>{const u=a-e.i-.12*hash(n,k);if(u<0||u>1.25||hash(n,k,3)>.36*lit(e.i,e.a,k)+.04)return;const q=Q[n],c=ramp(th.cs,(e.i+clamp(u))/(L.length-1));
        for(let s=0;s<6;s++){const u0=u-s*.039,u1=u0-.039;if(u0>1||u1<0)continue;g.strokeStyle=rgba(th.dark?c.map(v=>mix(v,255,.3)):c,(1-s/6)*(th.dark?.85:.8));g.lineWidth=2.6*(1-s/8);g.beginPath();g.moveTo(...at(q,u0));g.lineTo(...at(q,u1));g.stroke()}});
      nodes.forEach((l,i)=>l.forEach((_,j)=>{const d=a-i;if(d>0)heat[i][j]+=lit(i,j,k)*Math.exp(-d*2.4)*ss(0,.12,d)}))}
    nodes.forEach((l,i)=>l.forEach((n,j)=>{const c=ramp(th.cs,i/(L.length-1)),h=clamp(heat[i][j]),q=p[i][j];glow(g,...q,24+44*h,c,(th.dark?.22:.16)+.5*h);
      g.fillStyle=rgba(ramp([c,th.dark?[255,255,255]:c],.15+.75*h),1);g.beginPath();g.arc(...q,n.r*(1+.45*h),0,TAU);g.fill();
      g.strokeStyle=rgba(c,.35+.4*h);g.lineWidth=1.2;g.beginPath();g.arc(...q,n.r+6+5*h,0,TAU);g.stroke()}));
  }}

// 3. A processor and the traces around it, with data on its way.
function circuit(W,H,th){
  const cx=W/2,cy=H*.46,B=118,tr=[],pins=11,gap=(2*B-34)/(pins-1);
  for(let side=0;side<4;side++){const hor=side%2===0,dir=side<2?1:-1,reach=hor?W/2:(dir>0?H-cy:cy);
    for(let i=0;i<pins;i++){const k=i-(pins-1)/2,o=k*gap,sg=Math.sign(k),m=Math.abs(k),l1=B+26+(5-m)*(hor?26:15),sp=m*(hor?64:112)*(1-.05*m),l2=l1+sp;
      let pts=[[B,o],[l1,o],[l2,o+sg*sp]];const r=hash(side,i,1);let end=hor?mix(.5,1.06,r)*reach:mix(.72,1.1,r)*reach;end=Math.max(end,l2+30);
      if(r>.35&&hor&&m>1){const l3=mix(l2+40,end,.45),j=24*sg;pts.push([l3,pts[2][1]],[l3+24,pts[2][1]+j])}
      pts.push([end,pts[pts.length-1][1]]);
      pts=pts.map(([a,b])=>hor?[cx+dir*a,cy+b]:[cx+b,cy+dir*a]);const len=[0];for(let q=1;q<pts.length;q++)len.push(len[q-1]+Math.hypot(pts[q][0]-pts[q-1][0],pts[q][1]-pts[q-1][1]));
      tr.push({pts,len,L:len[len.length-1],c:ramp(th.cs,(Math.atan2(pts[pts.length-1][1]-cy,pts[pts.length-1][0]-cx)/TAU+.5)),id:side*20+i})}}
  const at=(q,d)=>{d=clamp(d,0,q.L);let i=1;while(i<q.len.length-1&&q.len[i]<d)i++;const f=(d-q.len[i-1])/(q.len[i]-q.len[i-1]);return[mix(q.pts[i-1][0],q.pts[i][0],f),mix(q.pts[i-1][1],q.pts[i][1],f)]};
  const base=layer(W,H,g=>{backdrop(g,W,H,th);g.fillStyle=rgba(th.line,th.dark?.13:.15);for(let x=(W/2)%40;x<W;x+=40)for(let y=(H/2)%40;y<H;y+=40)g.fillRect(x-1,y-1,2,2);
    g.lineJoin=g.lineCap='round';for(const q of tr){g.strokeStyle=rgba(q.c,th.dark?.24:.32);g.lineWidth=2.4;g.beginPath();q.pts.forEach((p,i)=>i?g.lineTo(...p):g.moveTo(...p));g.stroke();
      const e=q.pts[q.pts.length-1];g.fillStyle=rgba(th.bg[1],1);g.strokeStyle=rgba(q.c,th.dark?.55:.6);g.lineWidth=2.6;g.beginPath();g.arc(...e,6.5,0,TAU);g.fill();g.stroke()}});
  return (g,t)=>{
    base(g);g.lineJoin='round';let busy=0;
    for(const q of tr){const e=q.pts[q.pts.length-1];
      const P=5.5+hash(q.id,2)*4,k=Math.floor(t/P+hash(q.id,4)),u=(t/P+hash(q.id,4)-k)*P;
      if(hash(q.id,k)<.72){g.lineCap='butt';const inn=hash(q.id,k,6)<.5,d=u*330;const tail=150,N=10;if(d<q.L+tail){for(let s=0;s<N;s++){const a=d-s*tail/N,b=a-tail/N;if(a<0||b>q.L)continue;const A=at(q,inn?q.L-a:a),Z=at(q,inn?q.L-b:b);g.strokeStyle=rgba(th.dark?q.c.map(v=>mix(v,255,.4*(1-s/N))):q.c,Math.pow(1-s/N,1.4));g.lineWidth=3.6-1.6*s/N;g.beginPath();g.moveTo(...A);g.lineTo(...Z);g.stroke()}
          if(d<q.L)glow(g,...at(q,inn?q.L-d:d),30,q.c,.7)}
        const hit=inn?u-q.L/330:u;if(hit>0)busy+=Math.exp(-hit*3);
        const ring=inn?u:u-q.L/330;if(ring>0&&ring<1){g.strokeStyle=rgba(q.c,.7*(1-ring));g.lineWidth=2;g.beginPath();g.arc(...e,7+20*ring,0,TAU);g.stroke()}}}
    const h=clamp(busy/5);glow(g,cx,cy,B*(2.5+.5*h),th.cs[2],(th.dark?.30:.20)+.22*h);
    const f=g.createLinearGradient(cx-B,cy-B,cx+B,cy+B);if(th.dark){f.addColorStop(0,'#1a2350');f.addColorStop(1,'#0d1230')}else{f.addColorStop(0,'#ffffff');f.addColorStop(1,'#e9edff')}
    g.fillStyle=f;g.beginPath();g.roundRect(cx-B,cy-B,2*B,2*B,26);g.fill();
    const s=g.createLinearGradient(cx-B,cy-B,cx+B,cy+B);th.cs.forEach((c,i)=>s.addColorStop(i/3,rgba(c,.75+.25*h)));g.strokeStyle=s;g.lineWidth=2.5;g.stroke();
    g.strokeStyle=rgba(th.line,.35);g.lineWidth=1.4;g.beginPath();g.roundRect(cx-B+20,cy-B+20,2*B-40,2*B-40,14);g.stroke();
    g.fillStyle=s;g.font='600 84px "Cascadia Code","Cascadia Mono",Consolas,monospace';g.textAlign='center';g.textBaseline='middle';g.fillText('</>',cx,cy+3);
  }}

// 4. A field of bits, with slow waves of light through it. On the graphics card.
function bits(W,H,th,cv){
  const gl=cv.getContext('webgl',{alpha:false,antialias:false,preserveDrawingBuffer:true});if(!gl)throw Error('no webgl');
  const G='01010101{}<>/;=+*#&%$λΣπ∂~',n=32,cell=64,a=document.createElement('canvas');a.width=n*cell;a.height=cell;const c=a.getContext('2d');c.fillStyle='#fff';c.font='500 46px "Cascadia Code","Cascadia Mono",Consolas,monospace';c.textAlign='center';c.textBaseline='middle';
  for(let i=0;i<n;i++)c.fillText(G[i%G.length],i*cell+cell/2,cell/2+3);
  const v3=c=>`vec3(${c.map(v=>(v/255).toFixed(4)).join(',')})`;
  const fs=`precision highp float;uniform vec2 res;uniform float t;uniform sampler2D at;
  float h(vec2 p){p=fract(p*vec2(123.34,456.21));p+=dot(p,p+45.32);return fract(p.x*p.y);}
  float ns(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(h(i),h(i+vec2(1,0)),f.x),mix(h(i+vec2(0,1)),h(i+vec2(1,1)),f.x),f.y);}
  float fb(vec2 p){float s=0.,a=.5;for(int i=0;i<4;i++){s+=a*ns(p);p=p*2.03+vec2(7.1,3.7);a*=.5;}return s;}
  vec3 rp(float x){x=clamp(x,0.,1.)*3.;return x<1.?mix(${v3(th.cs[0])},${v3(th.cs[1])},x):x<2.?mix(${v3(th.cs[1])},${v3(th.cs[2])},x-1.):mix(${v3(th.cs[2])},${v3(th.cs[3])},x-2.);}
  void main(){vec2 p=vec2(gl_FragCoord.x,res.y-gl_FragCoord.y)*1080./res.y;float W=res.x*1080./res.y;
    vec2 q=p/vec2(W,1080.);vec3 bg=q.x+q.y<1.?mix(${v3(th.bg[0])},${v3(th.bg[1])},q.x+q.y):mix(${v3(th.bg[1])},${v3(th.bg[2])},q.x+q.y-1.);
    vec2 S=vec2(17.,24.),id=floor(p/S),f=fract(p/S);vec2 u=id*S/1080.;
    vec2 w=vec2(fb(u*1.6+t*.035),fb(u*1.6+vec2(5.2,1.3)-t*.03));float v=fb(u*1.5+w*2.4+vec2(t*.05,-t*.025));
    float ridge=1.-abs(2.*v-1.);ridge=smoothstep(.66,.995,ridge);
    float r=h(id+.5),sp=.25+1.1*h(id+9.1),g=floor(h(id+floor(t*sp+r*9.)*.137)*32.);
    float spark=pow(max(0.,sin(t*(.4+r)+r*50.)),40.)*step(.86,h(id+3.3));
    vec2 gu=vec2((f.x-.5)*(17./24.)+.5,f.y);float m=texture2D(at,vec2((g+gu.x)/32.,gu.y)).r;
    float lum=${th.dark?'.055+.80*ridge+.55*spark':'.10+.78*ridge+.45*spark'};
    vec3 col=rp(u.x/W*1080.*.75+.35*(w.x-.3));
    ${th.dark?'vec3 o=bg+col*ridge*.10;o=mix(o,mix(col,vec3(1.),.28*ridge+.4*spark),m*min(lum,1.));':'vec3 o=mix(bg,col,ridge*.10);o=mix(o,col*.92,m*min(lum,1.));'}
    gl_FragColor=vec4(o+(h(gl_FragCoord.xy)-.5)/255.,1.);}`;
  const sh=(k,s)=>{const x=gl.createShader(k);gl.shaderSource(x,s);gl.compileShader(x);if(!gl.getShaderParameter(x,gl.COMPILE_STATUS))throw Error(gl.getShaderInfoLog(x));return x},pr=gl.createProgram();
  gl.attachShader(pr,sh(gl.VERTEX_SHADER,'attribute vec2 p;void main(){gl_Position=vec4(p,0,1);}'));gl.attachShader(pr,sh(gl.FRAGMENT_SHADER,fs));gl.linkProgram(pr);gl.useProgram(pr);
  gl.bindBuffer(gl.ARRAY_BUFFER,gl.createBuffer());gl.bufferData(gl.ARRAY_BUFFER,new Float32Array([-1,-1,3,-1,-1,3]),gl.STATIC_DRAW);gl.enableVertexAttribArray(0);gl.bindAttribLocation(pr,0,'p');gl.vertexAttribPointer(gl.getAttribLocation(pr,'p'),2,gl.FLOAT,false,0,0);
  gl.bindTexture(gl.TEXTURE_2D,gl.createTexture());gl.texImage2D(gl.TEXTURE_2D,0,gl.RGBA,gl.RGBA,gl.UNSIGNED_BYTE,a);gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_MIN_FILTER,gl.LINEAR);gl.texParameteri(gl.TEXTURE_2D,gl.TEXTURE_WRAP_S,gl.CLAMP_TO_EDGE);
  const ur=gl.getUniformLocation(pr,'res'),ut=gl.getUniformLocation(pr,'t');
  return (_,t)=>{gl.viewport(0,0,cv.width,cv.height);gl.uniform2f(ur,cv.width,cv.height);gl.uniform1f(ut,t+20);gl.drawArrays(gl.TRIANGLES,0,3)}}
const MONO='"Cascadia Code","Cascadia Mono",Consolas,monospace';
const lift=(th,c,k=.35)=>th.dark?c.map(v=>mix(v,255,k)):c, deep=(th,c)=>th.dark?c.map(v=>mix(v,255,.18)):c.map((v,i)=>mix(v,th.ink[i],.32));
const dots=(g,W,H,th,s=40)=>{g.fillStyle=rgba(th.line,th.dark?.13:.15);for(let x=(W/2)%s;x<W;x+=s)for(let y=(H/2)%s;y<H;y+=s)g.fillRect(x-1,y-1,2,2)};
const bez=(q,u)=>{const v=1-u;return[0,1].map(k=>v*v*v*q[0][k]+3*v*v*u*q[1][k]+3*v*u*u*q[2][k]+u*u*u*q[3][k])};

// 5. A language model writing: every new word looks back at the words before it, then the likeliest one is taken.
function attention(W,H,th){
  const TXT=['the cat did not cross the street because it was tired','for each new word the model looks back at every word','a network learns by making its mistakes a little smaller','to write good code read it again and make it simple'].map(s=>s.split(' '));
  const LINK={it:'cat',tired:'cat',was:'cat',looks:'model',its:'network',smaller:'mistakes',simple:'code',back:'looks',street:'cross',word:'each'};
  const VOC='data tree stack model loop graph value state input layer node queue search token field cache'.split(' ');
  const P=1.25,END=3.2,y0=H*.60,x0=W*.34,x1=W*.96,FS=27,cw=FS*.586,pad=13,gap=12;
  const plan=TXT.map(w=>{const ws=w.map(s=>s.length*cw+2*pad),all=ws.reduce((a,b)=>a+b)+gap*(w.length-1),k=Math.min(1,(x1-x0)/all);let x=(x0+x1)/2-all*k/2;
    return{w,k,box:ws.map(v=>{const b=[x,v*k];x+=(v+gap)*k;return b}),len:w.length*P+END,
      att:w.map((s,i)=>[0,1].map(h=>{const r=Array.from({length:i},(_,j)=>Math.pow(hash(i,j,h,s.length),3)*.5+.05+(LINK[s]===w[j]?1.3:0)+(j===i-1&&h?.35:0)),m=Math.max(...r,.01);return r.map(v=>v/m)})),
      cand:w.map((s,i)=>{const p=.52+.4*hash(i,s.length,3),o=[[s,p]];let q=1-p;for(let n=0;n<3;n++){const z=q*(.5+.2*hash(i,n,4));q-=z;o.push([VOC[(hash(i,s.length,5)*16+n*5|0)%16],z])}return o.sort((a,b)=>hash(a[0].length,i,a[0].charCodeAt(0))-hash(b[0].length,i,b[0].charCodeAt(0)))})}});
  const total=plan.reduce((a,p)=>a+p.len,0),base=layer(W,H,g=>{backdrop(g,W,H,th);dots(g,W,H,th)});
  return (g,t)=>{
    base(g);let u=t%total,n=0;while(u>=plan[n].len)u-=plan[n++].len;const p=plan[n],N=p.w.length,out=1-ss(p.len-.9,p.len-.1,u),mid=i=>p.box[i][0]+p.box[i][1]/2,col=i=>ramp(th.cs,i/(N-1)),cur=Math.min(N-1,u/P|0);
    g.lineCap='round';
    for(let i=1;i<N;i++){const a=u-i*P;if(a<0)break;const grow=ss(0,.62,a),fade=.10+.90*Math.exp(-Math.max(0,a-P*.95)*2.6);
      for(let h=0;h<2;h++)for(let j=0;j<i;j++){const w=p.att[i][h][j];if(w<.12)continue;const A=[mid(i),y0-34],B=[mid(j),y0-34],hh=Math.min(430,(60+Math.abs(A[0]-B[0])*.58)*(h?1:.8))*1.3,q=[A,[A[0],A[1]-hh],[B[0],B[1]-hh],B],c=lift(th,col(j),.2);
        g.strokeStyle=rgba(c,(th.dark?.16+.62*w:.2+.62*w)*fade*out);g.lineWidth=1.1+5.2*w*w;g.beginPath();const M=26,m=M*grow;for(let s=0;s<=m;s++){const z=bez(q,s/M);s?g.lineTo(...z):g.moveTo(...z)}g.stroke();
        const b=(a-.3-.12*h)/.6;if(w>.4&&b>0&&b<1)glow(g,...bez(q,1-ss(0,1,b)),13+26*w,c,.85*out)}}
    g.textBaseline='middle';g.textAlign='center';g.font=`500 ${FS*p.k}px ${MONO}`;
    for(let i=0;i<N;i++){const [x,w]=p.box[i],a=u-i*P-(i?.72:0),v=clamp(a/.28),pop=1-Math.pow(1-v,3),c=col(i),hot=Math.exp(-Math.max(0,a)*2.2)*(v>0);
      g.strokeStyle=rgba(c,.22*out);g.lineWidth=1.4;g.setLineDash([5,6]);g.beginPath();g.roundRect(x,y0-26,w,52,12);g.stroke();g.setLineDash([]);if(v<=0)continue;
      if(hot>.02)glow(g,x+w/2,y0,w*.6+60,c,.6*hot*out);
      g.save();g.translate(x+w/2,y0);g.scale(.8+.2*pop,.8+.2*pop);g.globalAlpha=pop*out;g.fillStyle=th.dark?rgba(c.map((v,k)=>mix(th.bg[1][k],v,.24+.3*hot)),1):rgba(c.map(v=>mix(255,v,.10+.22*hot)),1);g.beginPath();g.roundRect(-w/2,-26,w,52,12);g.fill();g.strokeStyle=rgba(c,.85);g.lineWidth=1.8;g.stroke();
      g.fillStyle=rgba(th.ink,1);g.fillText(p.w[i],0,1);g.restore()}
    // what could come next, and how likely it is
    if(cur>0||u<P){const i=cur,a=u-i*P,al=ss(0,.2,a)*(1-ss(P-.18,P,a))*(u<N*P?1:0)*out;if(al>0&&i>0){const w=290,x=clamp(mid(i)-w/2,x0,x1-w);g.textAlign='left';g.font=`500 21px ${MONO}`;
      p.cand[i].forEach(([s,z],r)=>{const y=y0+66+r*38,win=s===p.w[i],k=ss(.1,.6,a)*z,c=win?col(i):th.line,on=win?1:1-.55*ss(.6,.8,a);g.globalAlpha=al*on;
        g.fillStyle=rgba(th.line,.16);g.beginPath();g.roundRect(x+118,y-8,122,16,8);g.fill();g.fillStyle=rgba(c,win?.95:.6);g.beginPath();g.roundRect(x+118,y-8,Math.max(10,122*k),16,8);g.fill();
        g.fillStyle=rgba(th.ink,win?1:.75);g.fillText(s,x,y+1);g.fillText(Math.max(1,k*100|0)+'%',x+250,y+1)});g.globalAlpha=1}}
  }}

// 6. Learning: six optimisers travel over the landscape of a loss function. One landscape takes 80 seconds: they race around the bowl, three
// one way and three the other (to 24), leap from hollow to hollow in pairs and circle in each (to 46), line up on the rim and wind down in one
// long spiral to the lowest point (to 69); light runs over the land, and it turns into the next of 8.
// All of these seconds, and those below, last SLOW times as long on the clock: a bigger SLOW is calmer.
function descent(W,H,th){
  const SLOW=2.4,M=58,R=1.25,A=1.05,T=80,LANDS=8,TOUR=24,LEG=5.5,FLY=2.5,RING=46,MEET=69,NB=6,DT=1/50,lands=[],G=(x,z,[a,b,k,w])=>k*Math.exp(-((x-a)**2+(z-b)**2)*w);
  const land=n=>{n=(n%LANDS+LANDS)%LANDS;if(lands[n])return lands[n];let q,p=.6,r=3.4;
    if(n===0)q=[[-.35,.25,.30,9],[.45,-.5,.34,8],[.28,.22,-.42,7],[-.42,-.42,-.20,9],[-.62,.60,-.17,10]];
    else{const a=hash(n,31)*TAU,at=(d,e)=>[Math.cos(a+d)*e,Math.sin(a+d)*e],h=(i,lo,hi)=>mix(lo,hi,hash(n,i,32));p=h(9,0,6);r=h(10,2.6,3.8);
      q=[[...at(0,h(1,.25,.5)),-h(2,.44,.54),7],[...at(2.1,h(3,.45,.65)),-h(4,.22,.30),9],[...at(4.1,h(5,.45,.65)),-h(6,.18,.28),10],[...at(1.05,h(7,.4,.6)),h(8,.26,.38),9],[...at(3.1,h(11,.35,.6)),h(12,.24,.36),8],[...at(5.2,h(13,.5,.7)),h(14,.2,.34),10]]}
    const f=(x,z)=>q.reduce((s,g)=>s+G(x,z,g),.42*(x*x+z*z)+.16*Math.sin(3.1*x+p)*Math.cos(r*z));let lo=9,hi=-9,best;const hs=[];
    for(let j=0;j<=M;j++)for(let i=0;i<=M;i++){const x=(i/M*2-1)*R,z=(j/M*2-1)*R,h=f(x,z);hs.push(h);if(x*x+z*z<R*R)hi=Math.max(hi,h);if(h<lo){lo=h;best=[x,z]}}
    const k=A/(hi-lo);return lands[n]={f:(x,z)=>(f(x,z)-lo)*k,hs:hs.map(h=>(h-lo)*k),best,pits:q.filter(g=>g[2]<0).map(g=>[g[0],g[1]])}};
  // the ways of the six: x, z and the height above the ground, fifty times a second
  const memo=new Map(),run=n=>{if(memo.has(n))return memo.get(n);const {f,best,pits}=land(n),S=Math.ceil((MEET+6)/DT),spin=hash(n,61)<.5?1:-1,a0=hash(n,62)*TAU,W3=MEET-RING-FLY;
    // place and speed on a circle around a hollow, and on the last spiral
    const circle=(c,i,l,t)=>{const d=(i%2?1:-1)*(l%2?1:-1)*spin,r=mix(.27,.17,clamp(t/(LEG-FLY))),w=2.1+.5*clamp(t/(LEG-FLY)),a=a0+l*1.3+(i>>1)*2+(i%2)*Math.PI*.5+d*w*t;return[c[0]+r*Math.cos(a),c[1]+r*Math.sin(a)]};
    const spiral=(i,t)=>{const e=clamp(t/W3),r=1.04*(1-e),a=a0+spin*(TAU*3.6*(1-Math.pow(1-e,1.35))-i*.30*(1-ss(.8,1,e))),m=ss(0,.9,e);return[best[0]*m+r*Math.cos(a),best[1]*m+r*Math.sin(a)]};
    const way=(g,t)=>{const p=g(t),q=g(t+.01);return[p,[(q[0]-p[0])/.01,(q[1]-p[1])/.01]]};
    const r=Array.from({length:NB},(_,i)=>{const a=a0+(i+hash(n,i)*.5)/NB*TAU,q=new Float32Array(3*S+3),dir=i%2?1:-1,v0=mix(.36,.50,hash(n,i,2)),t0=.6+i*.55;let x=Math.cos(a)*1.08,z=Math.sin(a)*1.08,vx=-dir*Math.sin(a)*v0,vz=dir*Math.cos(a)*v0,leg=-1,from,speed,k0;
      for(let s=0;s<=S;s++){const t=s*DT,w=t-TOUR-(i>>1)*.35;let up=0;
        const l=w<0?-1:Math.min(4,Math.floor(w/LEG)),last=l===4;
        if(l<0){if(t>=t0){const e=.002,gx=(f(x+e,z)-f(x-e,z))/2/e,gz=(f(x,z+e)-f(x,z-e))/2/e,c=.012;let ax=-.17*gx-c*vx,az=-.17*gz-c*vz;const o=Math.hypot(x,z);if(o>1.1){ax-=(o-1.1)*9*x/o;az-=(o-1.1)*9*z/o}const D=DT*ss(0,2,t-t0+.05);vx+=ax*D;vz+=az*D;x+=vx*D;z+=vz*D}}
        else{const k=w-l*LEG;if(l!==leg){leg=l;from=[x,z];speed=[vx,vz];k0=k-DT}const F=FLY-k0,go=last?u=>spiral(i,u+(i>>1)*.35-(TOUR+4*LEG-RING)):u=>circle(pits[((i>>1)+l)%pits.length],i,l,u),px=x,pz=z;
          if(k<FLY){const [to,ve]=way(go,0),e=(k-k0)/F,h=2*e**3-3*e*e+1,j=e**3-2*e*e+e,m=-2*e**3+3*e*e,o=e**3-e*e,at=c=>h*from[c]+j*F*speed[c]+m*to[c]+o*F*ve[c],d=Math.hypot(to[0]-from[0],to[1]-from[1]);
            x=at(0);z=at(1);up=Math.max(0,mix(f(...from),f(...to),e)+4*(.13+.12*d)*e*(1-e)-f(x,z))}
          else [x,z]=go(k-FLY);
          vx=(x-px)/DT;vz=(z-pz)/DT}
        q[3*s]=x;q[3*s+1]=z;q[3*s+2]=up}return q});memo.set(n,r);if(memo.size>2)memo.delete(memo.keys().next().value);return r};
  if(W==='test')return{land,run};
  const base=layer(W,H,g=>{backdrop(g,W,H,th);glow(g,W*.5,H*.52,620,th.cs[2],th.dark?.16:.10)});
  const B=14,cx=W*.5,cy=H*.673,Z=600,cp=Math.cos(.92),sp=Math.sin(.92),C=[th.cs[3],th.cs[1],th.cs[2],th.cs[0],[255,176,72],[120,205,255]].map(c=>lift(th,c,.25));
  return (g,t)=>{
    base(g);const n=Math.floor(t/T/SLOW),u=t/SLOW-n*T,L=land(n),an=.62+t*.012,ca=Math.cos(an),sa=Math.sin(an);
    const mor=ss(T-5.5,T-.3,u),nx=mor>0?land(n+1).hs:null,hs=nx?L.hs.map((h,i)=>mix(h,nx[i],mor)):L.hs;
    const pr=(x,z,h)=>{const X=x*ca-z*sa,Y=x*sa+z*ca,d=1/(1-Y*.24);return[cx+X*Z*d,cy+(Y*sp*.62-h*.92*cp*1.15)*Z*d]};
    const P=hs.map((h,q)=>pr((q%(M+1)/M*2-1)*R,((q/(M+1)|0)/M*2-1)*R,h)),paths=Array.from({length:B*3},()=>new Path2D());
    const seg=(a,b,x,z)=>{const r=Math.hypot(x,z)/R;if(r>1)return;const p=paths[clamp(hs[a]/A*B|0,0,B-1)*3+(r<.72?2:r<.88?1:0)];p.moveTo(...P[a]);p.lineTo(...P[b])};
    for(let j=0;j<=M;j++)for(let i=0;i<=M;i++){const q=j*(M+1)+i,x=(i/M*2-1)*R,z=(j/M*2-1)*R;if(i<M)seg(q,q+1,x,z);if(j<M)seg(q,q+M+1,x,z)}
    // light climbs from the lowest point to the rim: once when the push comes, three times when all have met
    const waves=[TOUR-.4,RING-.4,MEET-.3,MEET+1.2,MEET+2.7].map(s=>(u-s)/3.2).filter(v=>v>0&&v<1);
    g.lineCap='round';g.lineWidth=1.25;for(let k=0;k<B;k++){const w=waves.reduce((s,v)=>s+Math.exp(-((((k+.5)/B-v*1.25+.1)*7)**2))*(1-v*.5),0),c=ramp(th.cs,Math.pow((k+.5)/B,.8));
      for(let e=0;e<3;e++){g.strokeStyle=rgba(lift(th,c,.4*clamp(w)),Math.min(.95,[.10,.24,.42][e]*(th.dark?1:1.15)*(1+1.1*w)));g.stroke(paths[k*3+e])}}
    const out=ss(0,1,u)*(1-ss(T-7,T-5.2,u));if(out<=0)return;
    const m=pr(...L.best,0),met=ss(RING+4,MEET,u);for(let r=0;r<3;r++){const v=(t*.16+r/3)%1,s=14+(60+90*met)*v;g.strokeStyle=rgba(lift(th,th.cs[0]),(.5+.3*met)*(1-v)*out);g.lineWidth=2;g.beginPath();g.ellipse(...m,s,s*.5,0,0,TAU);g.stroke()}
    if(met>0)glow(g,...m,150,th.cs[0],.45*met*out);
    run(n).forEach((q,i)=>{const N=q.length/3-1,hd=Math.min(N,u/DT),c=C[i],at=s=>{const k=clamp(s|0,0,N-1),e=s-k,x=mix(q[3*k],q[3*k+3],e),z=mix(q[3*k+1],q[3*k+4],e);return pr(x,z,L.f(x,z)+mix(q[3*k+2],q[3*k+5],e)+.018)};
      // the way behind it fades within a quarter of a minute
      const K=99,st=5.5/DT/K,pts=[];for(let s=0;s<=K&&hd-s*st>-st;s++)pts.push(at(Math.max(0,hd-s*st)));g.lineCap='butt';g.lineJoin='round';
      for(let b=0;b<pts.length-1;b+=3){const f=Math.pow(1-b/K,1.5)*out;for(const [w,a] of [[9,.15],[3.2,.92]]){g.strokeStyle=rgba(c,a*f);g.lineWidth=w*(.45+.55*(1-b/K));g.beginPath();g.moveTo(...pts[b]);for(let s=b+1;s<=Math.min(b+3,pts.length-1);s++)g.lineTo(...pts[s]);g.stroke()}}
      const e=at(hd);
      // a ring where it leaves the ground and where it lands
      for(let l=0;l<5;l++)for(const o of [0,FLY]){const h=TOUR+(i>>1)*.35+l*LEG+o,v=(u-h)/1.1;if(v<=0||v>=1)continue;const k=3*Math.round(h/DT),y=pr(q[k],q[k+1],L.f(q[k],q[k+1]));g.strokeStyle=rgba(c,.75*(1-v)*out);g.lineWidth=2.2;g.beginPath();g.ellipse(...y,10+46*v,(10+46*v)*.5,0,0,TAU);g.stroke()}
      glow(g,e[0],e[1]-8,44,c,.8*out);g.fillStyle=rgba(th.dark?[255,255,255]:c,out);g.beginPath();g.arc(e[0],e[1]-8,8.5,0,TAU);g.fill();if(!th.dark){g.strokeStyle=rgba([255,255,255],out);g.lineWidth=2;g.stroke()}});
  }}

// 7. An editor that writes small, well known programs.
function code(W,H,th){
  const SRC=[['search.py',`# find a value in a sorted list
def binary_search(items, target):
    low, high = 0, len(items) - 1
    while low <= high:
        mid = (low + high) // 2
        if items[mid] == target:
            return mid
        if items[mid] < target:
            low = mid + 1
        else:
            high = mid - 1
    return None`,'python -m pytest','12 passed in 0.03s'],['attention.py',`# every word looks at every other word
class Attention(nn.Module):
    def forward(self, x):
        q, k, v = self.qkv(x).chunk(3, dim=-1)
        score = q @ k.transpose(-2, -1)
        score = score / math.sqrt(k.size(-1))
        weight = score.softmax(dim=-1)
        return self.out(weight @ v)

model = Attention(dim=512, heads=8)
loss = train(model, epochs=10)`,'python train.py','epoch 10  loss 0.042'],['sort.rs',`// split around a pivot, then sort both sides
fn quicksort<T: Ord>(v: &mut [T]) {
    if v.len() <= 1 {
        return;
    }
    let p = partition(v);
    let (left, right) = v.split_at_mut(p);
    quicksort(left);
    quicksort(&mut right[1..]);
}`,'cargo test','test result: ok. 8 passed'],['graph.ts',`// the shortest way through a graph
function bfs(graph: Graph, start: string) {
  const seen = new Set([start]);
  const queue = [start];
  while (queue.length > 0) {
    const node = queue.shift();
    for (const next of graph.get(node)) {
      if (seen.has(next)) continue;
      seen.add(next);
      queue.push(next);
    }
  }
  return seen;
}`,'npm test','Tests: 9 passed, 9 total']];
  const KEY=/^(def|return|while|if|else|class|fn|let|mut|const|new|for|of|continue|function|None|self|in|not)$/,TOK=/(#.*|^\/\/ .*)|("[^"]*")|([A-Za-z_]\w*)|(\d+(?:\.\d+)?)|(\s+)|([^\sA-Za-z_\d])/g;
  const C={key:deep(th,th.cs[2]),fn:deep(th,th.cs[1]),type:deep(th,th.cs[0]),num:deep(th,th.cs[3]),com:th.dark?[122,138,190]:[116,126,168],op:th.dark?[160,174,220]:[92,104,150],id:th.ink};
  const files=SRC.map(([name,s,cmd,res])=>{let n=0;const lines=s.split('\n').map(l=>{const o=[];for(const m of l.matchAll(TOK)){const w=m[0],nx=l[m.index+w.length];o.push({s:w,x:m.index,at:n+m.index,c:m[1]?C.com:m[2]?C.type:m[3]?KEY.test(w)?C.key:nx==='('||nx==='<'?C.fn:/^[A-Z]/.test(w)?C.type:C.id:m[4]?C.num:C.op})}const r={o,at:n,len:l.length,ind:l.match(/^ */)[0].length};n+=l.length+3;return r});return{name,lines,n,cmd,res,T:n/27+7.2}});
  const X=W*.36,Y=H*.115,BW=W*.575,BH=H*.735,FS=25,cw=FS*.586,LH=37,top=Y+92,lx=X+86,total=files.reduce((a,f)=>a+f.T,0);
  const base=layer(W,H,g=>{backdrop(g,W,H,th);dots(g,W,H,th);glow(g,X+BW*.1,Y+BH*.1,560,th.cs[1],th.dark?.20:.14);glow(g,X+BW*.95,Y+BH*.95,600,th.cs[3],th.dark?.15:.12);
    g.save();g.shadowColor=th.dark?'rgba(0,0,0,.55)':'rgba(60,75,150,.30)';g.shadowBlur=70*g.canvas.height/H;g.shadowOffsetY=24*g.canvas.height/H;g.fillStyle=th.dark?'#0e1533':'#fbfcff';g.beginPath();g.roundRect(X,Y,BW,BH,20);g.fill();g.restore();
    const s=g.createLinearGradient(X,Y,X+BW,Y+BH);th.cs.forEach((c,i)=>s.addColorStop(i/3,rgba(c,.6)));g.strokeStyle=s;g.lineWidth=1.8;g.stroke();
    g.fillStyle=rgba(th.line,.10);g.beginPath();g.roundRect(X+1,Y+1,BW-2,54,[19,19,0,0]);g.fill();[3,1,0].forEach((c,i)=>{g.fillStyle=rgba(th.cs[c],.9);g.beginPath();g.arc(X+30+i*24,Y+28,7,0,TAU);g.fill()});
    g.fillStyle=rgba(th.line,.08);g.beginPath();g.roundRect(X+1,Y+BH-92,BW-2,91,[0,0,19,19]);g.fill()});
  return (g,t)=>{
    base(g);let u=t%total,n=0;while(u>=files[n].T)u-=files[n++].T;const f=files[n],al=ss(0,.4,u)*(1-ss(f.T-.6,f.T-.05,u)),k=Math.min(f.n,Math.max(0,u-.5)*27),done=u-.5-f.n/27;g.save();g.globalAlpha=al;g.textBaseline='middle';g.textAlign='left';
    // tabs
    g.font=`500 19px ${MONO}`;files.forEach((q,i)=>{const x=X+118+i*176;if(i===n){g.fillStyle=th.dark?'#0e1533':'#fbfcff';g.beginPath();g.roundRect(x,Y+10,168,46,[10,10,0,0]);g.fill();g.fillStyle=rgba(th.cs[1],1);g.fillRect(x+12,Y+10,144,2.5)}g.fillStyle=rgba(i===n?th.ink:C.com,1);g.fillText(q.name,x+18,Y+34)});
    let li=f.lines.length-1;for(let i=0;i<f.lines.length;i++)if(k<f.lines[i].at+f.lines[i].len+3){li=i;break}
    const cy=top+li*LH;g.fillStyle=rgba(th.cs[1],th.dark?.09:.07);g.fillRect(X+2,cy-LH/2,BW-4,LH);
    g.font=`400 ${FS}px ${MONO}`;f.lines.forEach((l,i)=>{const y=top+i*LH;if(i>li)return;g.textAlign='right';g.fillStyle=rgba(i===li?th.ink:C.com,i===li?.9:.65);g.fillText(i+1,lx-26,y);g.textAlign='left';
      for(let d=4;d<l.ind;d+=4){g.fillStyle=rgba(th.line,.22);g.fillRect(lx+d*cw,y-LH/2,1.2,LH)}
      for(const o of l.o){const v=k-o.at;if(v<=0||!o.s.trim())continue;g.fillStyle=rgba(o.c,1);const s=o.s.slice(0,Math.ceil(v));for(let c=0;c<s.length;c++)g.fillText(s[c],lx+(o.x+c)*cw,y)}
      // the same lines, small, at the right edge
      for(const o of l.o){if(k<=o.at||!o.s.trim())continue;g.fillStyle=rgba(o.c,.5);g.fillRect(X+BW-150+o.x*2.3,top-10+i*8,Math.min(o.s.length,k-o.at)*2.3,3.6)}});
    const cl=f.lines[li],cx=lx+clamp(k-cl.at,0,cl.len)*cw,on=done<0?1:(Math.sin(t*5)>-.2?1:0);glow(g,cx,cy,46,th.cs[1],.45*on);g.fillStyle=rgba(th.cs[1],on);g.fillRect(cx,cy-15,3,30);
    const ty=Y+BH-64;g.font=`500 21px ${MONO}`;g.fillStyle=rgba(deep(th,th.cs[0]),1);g.fillText('$',X+30,ty);const c=Math.floor(clamp((done-.5)/.9)*f.cmd.length);g.fillStyle=rgba(th.ink,.95);if(done>.5)g.fillText(f.cmd.slice(0,c),X+54,ty);
    if(done>2){const v=ss(2,2.3,done);g.globalAlpha=al*v;glow(g,X+36,ty+34,40,th.cs[0],.5*Math.exp(-(done-2)*1.2));g.fillStyle=rgba(deep(th,th.cs[0]),1);g.fillText('✓ '+f.res,X+30,ty+34)}
    g.restore();
  }}

// 8. The history of a project growing: branches leave, get their commits and come back.
function commits(W,H,th){
  const SP=118,V=30,XH=W*.80,mid=H*.47,GAP=108,LANES=[-1,1,-2,2,-3,3],NAMES='feature/search fix/login ui/dark-mode ai/agent api/v2 perf/cache docs/readme feature/chat fix/memory data/vector test/e2e ci/build'.split(' ');
  const col=l=>ramp(th.cs,(l+3)/6),Y=l=>mid+l*GAP,LEN=9;
  const branch=(l,k)=>{const o=k*LEN+Math.floor(hash(l+9,1)*LEN);if(hash(l+9,k,2)>.95)return null;const a=o+Math.floor(hash(l+9,k,3)*2.4),b=a+4+Math.floor(hash(l+9,k,4)*(LEN-6));return{l,a,b,name:NAMES[LANES.indexOf(l)+6*((k%2+2)%2)],id:hash(l+9,k,6)*1e6|0}};
  const base=layer(W,H,g=>{backdrop(g,W,H,th);dots(g,W,H,th)});
  return (g,t)=>{
    base(g);const now=t*V/SP+40,X=i=>XH+(i-now)*SP,i0=Math.floor(now-XH/SP)-1,live=[],pts=[];
    const line=(c,w,a,p)=>{g.strokeStyle=rgba(c,a);g.lineWidth=w;g.stroke(p)},fadeL=x=>.35+.65*ss(W*.16,W*.36,x);
    for(let i=i0;i<=now;i++)if(hash(i,77)<.55)pts.push([i,0]);
    g.lineCap='butt';g.save();g.beginPath();g.rect(0,0,XH,H);g.clip();
    for(const l of LANES)for(let k=Math.floor(i0/LEN)-2;k<=now/LEN+1;k++){const b=branch(l,k);if(!b||b.a>now||b.b<i0)continue;const c=col(l),p=new Path2D(),y=Y(l),s=X(b.a),e=X(b.b),r=SP*.95;
      p.moveTo(s,mid);p.bezierCurveTo(s+r*.55,mid,s+r*.45,y,s+r,y);p.lineTo(e-r,y);p.bezierCurveTo(e-r*.45,y,e-r*.55,mid,e,mid);
      const x=(s+e)/2,a=fadeL(x);line(c,11,.10*a,p);line(c,3.4,(th.dark?.78:.8)*a,p);
      pts.push([b.a,0]);if(b.b<=now)pts.push([b.b,0,1]);for(let i=b.a+1;i<b.b;i++)if(i<=now&&(i===b.a+1||hash(i,l+9,8)<.72))pts.push([i,l]);
      if(now<b.b){let yy=y;const v=(now-b.a)*SP/r,z=(b.b-now)*SP/r;const cb=q=>{let lo=0,hi=1;for(let n=0;n<14;n++){const m=(lo+hi)/2;3*(1-m)*(1-m)*m*.55+3*(1-m)*m*m*.45+m*m*m<q?lo=m:hi=m}return 3*lo*lo-2*lo*lo*lo};if(v<1)yy=mix(mid,y,cb(v));else if(z<1)yy=mix(mid,y,cb(z));live.push([l,yy,b.name,Math.min(ss(.75,1.1,v),ss(.75,1.1,z))])}}
    const p=new Path2D();p.moveTo(-9,mid);p.lineTo(XH,mid);line(lift(th,col(0),.3),14,.12,p);line(lift(th,col(0),.3),4.6,.95,p);g.restore();live.push([0,mid,'main',1]);
    const seen=new Set();for(const [i,l,mg] of pts){const id=i+'/'+l;if(seen.has(id)&&!mg)continue;seen.add(id);const x=X(i),y=Y(l),age=(now-i)*SP/V,c=col(l),v=clamp(age/.4),pop=v<1?1-Math.pow(1-v,3):1,hot=Math.exp(-age*.8),a=fadeL(x);if(x<-20)continue;
      g.globalAlpha=a;glow(g,x,y,20+46*hot,c,(th.dark?.35:.25)+.5*hot);g.fillStyle=rgba(th.dark?th.bg[1]:[255,255,255],1);g.strokeStyle=rgba(lift(th,c,.3),1);g.lineWidth=3.2;g.beginPath();g.arc(x,y,(mg?11:9)*pop,0,TAU);g.fill();g.stroke();if(mg||hot>.4){g.fillStyle=rgba(lift(th,c,.5),1);g.beginPath();g.arc(x,y,4.4*pop,0,TAU);g.fill()}
      if(age<1.4){g.strokeStyle=rgba(c,.7*(1-age/1.4));g.lineWidth=2;g.beginPath();g.arc(x,y,10+30*age,0,TAU);g.stroke()}
      if(x>W*.34&&hash(i,l+9,12)<.5){g.globalAlpha=a*pop*(th.dark?.62:.8);g.font=`400 15px ${MONO}`;g.textAlign='center';g.textBaseline='middle';g.fillStyle=rgba(th.dark?[158,174,226]:[84,96,146],1);g.fillText((hash(i,l+9,13)*0xfffffff|0).toString(16).padStart(7,'0'),x,y+27)}g.globalAlpha=1}
    g.font=`500 19px ${MONO}`;g.textAlign='left';g.textBaseline='middle';for(const [l,y,s,a] of live){const c=col(l),b=.5+.5*Math.sin(t*3+l);glow(g,XH,y,34+10*b,c,.85);g.fillStyle=rgba(lift(th,c,.6),1);g.beginPath();g.arc(XH,y,6,0,TAU);g.fill();if(a<=0)continue;const w=g.measureText(s).width+28;g.globalAlpha=a;g.fillStyle=th.dark?rgba(c.map((v,k)=>mix(th.bg[1][k],v,.22)),.95):rgba(c.map(v=>mix(255,v,.12)),.95);g.beginPath();g.roundRect(XH+24,y-18,w,36,10);g.fill();g.strokeStyle=rgba(c,.7);g.lineWidth=1.5;g.stroke();g.fillStyle=rgba(th.ink,1);g.fillText(s,XH+38,y+1);g.globalAlpha=1}
  }}

// 9. Sorting, on a ring: chaos turns into a rainbow, with another algorithm every time.
function sorting(W,H,th){
  const N=132,T=17,RUN=11.5,ALG=[['quicksort','O(n log n)'],['merge sort','O(n log n)'],['heapsort','O(n log n)'],['shellsort','O(n log² n)']];
  const shuffle=n=>{const a=Array.from({length:N},(_,i)=>i);for(let i=N-1;i>0;i--){const j=hash(n,i)*(i+1)|0;[a[i],a[j]]=[a[j],a[i]]}return a};
  const memo=new Map(),make=n=>{if(memo.has(n))return memo.get(n);const start=shuffle(n),a=start.slice(),op=[],set=(i,v)=>{a[i]=v;op.push(i,v)},look=i=>{op.push(i,a[i])},sw=(i,j)=>{const x=a[i],y=a[j];set(i,y);set(j,x)};
    [()=>{const q=(l,r)=>{if(l>=r)return;const p=a[(l+r)>>1];let i=l,j=r;while(i<=j){while(a[i]<p)look(i++);while(a[j]>p)look(j--);if(i<=j)sw(i++,j--)}q(l,j);q(i,r)};q(0,N-1)},
     ()=>{const m=(l,r)=>{if(r-l<2)return;const c=(l+r)>>1;m(l,c);m(c,r);const b=a.slice(l,r);let i=0,j=c-l;for(let k=l;k<r;k++)set(k,j>=r-l||i<c-l&&b[i]<=b[j]?b[i++]:b[j++])};m(0,N)},
     ()=>{const d=(i,n)=>{for(;;){let c=2*i+1;if(c>=n)return;if(c+1<n&&a[c+1]>a[c])c++;if(a[c]<=a[i])return;sw(i,c);i=c}};for(let i=N>>1;i>=0;i--)d(i,N);for(let e=N-1;e>0;e--){sw(0,e);d(0,e)}},
     ()=>{for(const h of [57,23,10,4,1])for(let i=h;i<N;i++){const v=a[i];let j=i;while(j>=h&&a[j-h]>v){set(j,a[j-h]);j-=h}set(j,v)}}][(n%4+4)%4]();
    const K=128,snap=[start.slice()],b=start.slice();for(let i=0;i<op.length;i+=2){b[op[i]]=op[i+1];if((i/2+1)%K===0)snap.push(b.slice())}
    const r={op,snap,K,n:op.length/2,start,end:b};memo.set(n,r);if(memo.size>2)memo.delete(memo.keys().next().value);return r};
  const cx=W/2,cy=H*.46,r0=168,r1=372,base=layer(W,H,g=>{backdrop(g,W,H,th);dots(g,W,H,th);glow(g,cx,cy,640,th.cs[2],th.dark?.22:.12);g.lineWidth=1.3;for(let i=0;i<9;i++){g.strokeStyle=rgba(ramp(th.cs,i/8),(th.dark?.20:.26)*(1-i/9.5));g.beginPath();g.arc(cx,cy,r1+34+i*i*5+i*30,0,TAU);g.stroke()}});
  return (g,t)=>{
    base(g);const n=Math.floor(t/T),u=t-n*T,m=make(n),k=Math.floor(clamp((u-.4)/RUN)*m.n),s=Math.floor(k/m.K),a=m.snap[s].slice();for(let i=s*m.K;i<k;i++)a[m.op[2*i]]=m.op[2*i+1];
    const heat=new Float32Array(N),busy=u>.4&&k<m.n;if(busy)for(let i=Math.max(0,k-26);i<k;i++)heat[m.op[2*i]]=Math.max(heat[m.op[2*i]],1-(k-i)/27);
    const fin=u-.4-RUN,mor=ss(T-1.7,T-.05,u),nx=mor>0?shuffle(n+1):null;
    const ang=i=>-Math.PI/2+(i+.5)/N*TAU,w=TAU/N*.36;
    for(let i=0;i<N;i++){const v=nx?mix(a[i],nx[i],ss(0,1,clamp(mor*1.6-.6*i/N))):a[i],q=v/(N-1),wave=fin>0&&fin<1.8?Math.exp(-Math.pow((fin/1.4-i/N)*9,2)):0,h=Math.max(heat[i],wave),c=ramp(th.cs,q),A=ang(i),L=r0+30+(r1-r0-30)*q+10*h,co=ramp([c,th.dark?[255,255,255]:th.ink],h*.65);
      g.fillStyle=rgba(co,th.dark?.92:.9);g.beginPath();g.arc(cx,cy,L,A-w,A+w);const wi=w*.8*L/r0;g.arc(cx,cy,r0,A+Math.min(wi,w*1.25),A-Math.min(wi,w*1.25),true);g.closePath();g.fill();
      if(h>.25)glow(g,cx+Math.cos(A)*L,cy+Math.sin(A)*L,34,c,.7*h)}
    if(busy&&k>1){g.lineCap='round';for(let q=0;q<7;q++){const i=k-1-q*2;if(i<1)break;const A=ang(m.op[2*i]),B=ang(m.op[2*i-2]),r=r0-9,c=ramp(th.cs,m.op[2*i+1]/(N-1));g.strokeStyle=rgba(lift(th,c),(1-q/7)*.8);g.lineWidth=2.4;g.beginPath();g.moveTo(cx+Math.cos(A)*r,cy+Math.sin(A)*r);g.quadraticCurveTo(cx+Math.cos((A+B)/2)*r*.72,cy+Math.sin((A+B)/2)*r*.72,cx+Math.cos(B)*r,cy+Math.sin(B)*r);g.stroke()}}
    const al=ss(0,.5,u)*(1-ss(T-1.2,T-.3,u)),[nm,big]=ALG[(n%4+4)%4];
    g.save();g.globalAlpha=al;const f=g.createRadialGradient(cx,cy,0,cx,cy,128);f.addColorStop(0,rgba(th.dark?th.bg[1]:[255,255,255],.92));f.addColorStop(.7,rgba(th.dark?th.bg[1]:[255,255,255],.75));f.addColorStop(1,rgba(th.dark?th.bg[1]:[255,255,255],0));g.fillStyle=f;g.beginPath();g.arc(cx,cy,128,0,TAU);g.fill();
    g.textAlign='center';g.textBaseline='middle';g.fillStyle=rgba(th.ink,1);g.font=`600 32px ${MONO}`;g.fillText(nm,cx,cy-20);g.font=`400 21px ${MONO}`;g.fillStyle=rgba(deep(th,th.cs[1]),1);g.fillText(big,cx,cy+16);g.fillStyle=rgba(th.ink,.65);g.font=`400 18px ${MONO}`;g.fillText(fin>0?'✓ '+m.n:String(k),cx,cy+48);g.restore();
  }}
// --- for the scenes in space: a point turned about the upright axis, then tipped towards the viewer; [x, y, depth -1..1, scale]
const turn=(p,a,b)=>{const x=p[0]*Math.cos(a)+p[2]*Math.sin(a),z=p[2]*Math.cos(a)-p[0]*Math.sin(a),y=p[1]*Math.cos(b)-z*Math.sin(b),d=p[1]*Math.sin(b)+z*Math.cos(b),s=3.4/(3.4+d);return[x*s,y*s,d,s]};
const near=(P,n)=>{const E=[],had=new Set();P.forEach((p,i)=>P.map((q,j)=>[(p[0]-q[0])**2+(p[1]-q[1])**2+(p[2]-q[2])**2,j]).sort((a,b)=>a[0]-b[0]).slice(1,n+1).forEach(([,j])=>{const k=Math.min(i,j)*9999+Math.max(i,j);if(!had.has(k)){had.add(k);E.push([i,j])}}));return E};
const bell=(...n)=>Math.sqrt(-2*Math.log(hash(...n,1)+1e-6))*Math.cos(TAU*hash(...n,2));

// 10. The space of meanings: words with a like sense stand together. A question travels through it and finds its neighbours.
function embedding(W,H,th){
  const K=9,M=40,C=Array.from({length:K},(_,k)=>{const y=1-2*(k+.5)/K,r=Math.sqrt(1-y*y),a=k*2.39996;return[r*Math.cos(a)*.98,y*.72,r*Math.sin(a)*.98]});
  const P=[],own=[];C.forEach((c,k)=>{for(let i=0;i<M;i++){P.push(c.map((v,d)=>v+clamp(bell(k,i,d),-2,2)*.115));own.push(k)}});
  const E=near(P,3),links=near(C,3),R=H*.40,cx=W/2,cy=H*.455,base=layer(W,H,g=>{backdrop(g,W,H,th);glow(g,cx,cy,620,th.cs[2],th.dark?.16:.10)});
  const tour=[0,3,6,1,4,7,2,5,8],LEG=7;
  const place=t=>{const u=t/LEG,i=Math.floor(u),f=ss(.12,.88,u-i),a=C[tour[i%K]],b=C[tour[(i+1)%K]],o=.32*Math.sin(Math.PI*f);return a.map((v,d)=>mix(v,b[d],f)*(1-o))};
  return (g,t)=>{
    base(g);g.lineCap='round';const a=t*.055,b=.30+.10*Math.sin(t*.05),put=p=>{const q=turn(p,a,b);return[cx+q[0]*R*1.42,cy+q[1]*R,q[2],q[3]]};
    const S=P.map(put),q=place(t),Q=put(q),col=C.map((_,k)=>lift(th,ramp(th.cs,k/(K-1)),.12)),w=P.map(p=>Math.exp(-((p[0]-q[0])**2+(p[1]-q[1])**2+(p[2]-q[2])**2)/.045));
    const O=C.map(put);g.lineWidth=1;g.setLineDash([3,9]);g.strokeStyle=rgba(th.line,th.dark?.30:.38);g.beginPath();for(const [i,j] of links){g.moveTo(O[i][0],O[i][1]);g.lineTo(O[j][0],O[j][1])}g.stroke();g.setLineDash([]);
    for(let k=0;k<K;k++)for(let z=0;z<3;z++){g.strokeStyle=rgba(col[k],(th.dark?[.42,.26,.13]:[.55,.36,.20])[z]);g.lineWidth=[1.5,1.2,1][z];g.beginPath();for(const [i,j] of E){if(own[i]!==k||Math.min(2,Math.max(0,(S[i][2]+1)*1.5|0))!==z)continue;g.moveTo(S[i][0],S[i][1]);g.lineTo(S[j][0],S[j][1])}g.stroke()}
    P.forEach((_,i)=>{if(w[i]<.06)return;g.strokeStyle=rgba(lift(th,col[own[i]],.3),clamp(w[i]*1.2)*.8);g.lineWidth=.8+1.8*w[i];g.beginPath();g.moveTo(Q[0],Q[1]);g.lineTo(S[i][0],S[i][1]);g.stroke()});
    S.map((s,i)=>[s,i]).sort((x,y)=>y[0][2]-x[0][2]).forEach(([s,i])=>{const f=clamp((1.15-s[2])/2.1),c=col[own[i]];if(w[i]>.05)glow(g,s[0],s[1],34*s[3],c,.8*w[i]);g.fillStyle=rgba(w[i]>.25?lift(th,c,.45):c,.30+.68*f);g.beginPath();g.arc(s[0],s[1],(2.3+2.9*f+2.2*w[i])*s[3],0,TAU);g.fill()});
    // where it came from
    for(let i=1;i<34;i++){const m=put(place(Math.max(0,t-i*.055)));g.fillStyle=rgba(th.dark?th.ink:th.cs[2],.30*(1-i/34));g.beginPath();g.arc(m[0],m[1],4.5*(1-i/40),0,TAU);g.fill()}
    glow(g,Q[0],Q[1],74,th.cs[2],.75);g.fillStyle=rgba(th.dark?[255,255,255]:th.cs[2],1);g.beginPath();g.arc(Q[0],Q[1],8.5,0,TAU);g.fill();
    const r=(t*.33)%1;g.strokeStyle=rgba(th.dark?th.ink:th.cs[2],.45*(1-r));g.lineWidth=1.6;g.beginPath();g.arc(Q[0],Q[1],12+66*r,0,TAU);g.stroke();
  }}

// 11. A diffusion model at work: out of pure noise, step by step, comes a form; then it dissolves and becomes the next.
function diffusion(W,H,th){
  const U=120,V=14,T=30,cx=W/2,cy=H*.44,R=H*.262;
  // every form is a net of U x V points, closed in both directions
  const tube=(f,r)=>(u,v)=>{const a=f(u),b=f(u+.001),d=b.map((x,i)=>x-a[i]),l=Math.hypot(...d),t=d.map(x=>x/l),n0=[-t[1],t[0],0],nl=Math.hypot(...n0)||1,n=n0.map(x=>x/nl),m=[t[1]*n[2]-t[2]*n[1],t[2]*n[0]-t[0]*n[2],t[0]*n[1]-t[1]*n[0]],k=TAU*v;return a.map((x,i)=>x+r*(n[i]*Math.cos(k)+m[i]*Math.sin(k)))};
  const knot=(p,q)=>u=>{const a=TAU*u,r=.78+.32*Math.cos(q*a);return[r*Math.cos(p*a)*1.05,r*Math.sin(p*a)*.9,.42*Math.sin(q*a)]};
  const forms=[tube(knot(2,3),.135),(u,v)=>{const a=TAU*u,b=TAU*v,r=.86+.36*Math.cos(b);return[r*Math.cos(a),.36*Math.sin(b),r*Math.sin(a)]},tube(knot(3,2),.115),
    (u,v)=>{const a=TAU*u,b=Math.PI*(.04+.92*(v<.5?2*v:2-2*v)),w=1+.13*Math.sin(5*a)*Math.sin(3*b);return[Math.sin(b)*Math.cos(a)*w*1.02,-Math.cos(b)*w*1.02,Math.sin(b)*Math.sin(a)*w*1.02]},tube(knot(2,5),.10)];
  const pts=forms.map(f=>Array.from({length:U*V},(_,i)=>f((i/V|0)/U,(i%V)/V))),memo=new Map();
  const noise=n=>{if(!memo.has(n)){memo.set(n,Array.from({length:U*V},(_,i)=>[bell(n,i,1)*.95,bell(n,i,2)*.55,bell(n,i,3)*.6]));if(memo.size>3)memo.delete(memo.keys().next().value)}return memo.get(n)};
  const base=layer(W,H,g=>{backdrop(g,W,H,th);glow(g,cx,cy,600,th.cs[1],th.dark?.15:.09)}),B=20;
  return (g,t)=>{
    base(g);const n=Math.floor(t/T),u=t-n*T,k=(n%forms.length+forms.length)%forms.length,F=pts[k],A=noise(n),Z=noise(n+1);
    // the share of the form in every point, as in the real thing: x = sqrt(a) form + sqrt(1-a) noise
    const al=u<20?ss(1,12,u):1-ss(24,T,u),N=u<20?A:Z,sa=Math.sqrt(al),sn=Math.sqrt(1-al),a=t*.13,b=.42+.12*Math.sin(t*.07),S=new Array(U*V);
    for(let i=0;i<U*V;i++){const p=F[i],z=N[i],q=turn([p[0]*sa+z[0]*sn*1.3,p[1]*sa+z[1]*sn*1.35,p[2]*sa+z[2]*sn],a,b);S[i]=[cx+q[0]*R*1.22,cy+q[1]*R*1.22,q[2]]}
    const net=ss(.62,.99,al);
    if(net>0)for(let c=0;c<B;c++){const cc=lift(th,ramp(th.cs,.5-.5*Math.cos(TAU*(c+.5)/B)),.10);for(let z=0;z<2;z++){g.strokeStyle=rgba(cc,net*(th.dark?[.62,.17]:[.70,.24])[z]);g.lineWidth=z?1:1.35;g.beginPath();
      for(let i=c*U/B;i<(c+1)*U/B;i++)for(let j=0;j<V;j++){const p=S[i*V+j];if((p[2]>.05?1:0)!==z)continue;const q=S[((i+1)%U)*V+j],r=S[i*V+(j+1)%V];g.moveTo(q[0],q[1]);g.lineTo(p[0],p[1]);g.lineTo(r[0],r[1])}g.stroke()}}
    for(let c=0;c<B;c++){const cc=lift(th,ramp(th.cs,.5-.5*Math.cos(TAU*(c+.5)/B)),.2);for(let z=0;z<3;z++){g.fillStyle=rgba(cc,[.95,.62,.34][z]*(1-.35*net));const s=[3.6,2.8,2.1][z]*(1-.35*net);for(let i=c*U/B*V;i<(c+1)*U/B*V;i++){const p=S[i];if(Math.min(2,Math.max(0,(p[2]+.75)*2|0))===z)g.fillRect(p[0]-s/2,p[1]-s/2,s,s)}}}
    // the steps of the way
    const x0=cx-150,on=al*24;for(let i=0;i<24;i++){g.fillStyle=rgba(i<on?lift(th,ramp(th.cs,i/23),.1):th.line,i<on?.85:.22);g.beginPath();g.roundRect(x0+i*12.7,H*.855,8,4,2);g.fill()}
  }}

// 12. A convolutional network reads a handwritten digit, step by step: pixels, edges, curves, digit. Every map is really computed. The
// likeness to ten model digits, taken from the last maps, gives the chances at the end. A round runs from second FROM to second T, times SLOW: a bigger SLOW is calmer.
// The change to the next digit is quick: the answer stays about two seconds after the last step, .8 fade it, and .8 bring the next picture.
function convolution(W,H,th){
  const SLOW=1.5,FROM=2,T=54,I=22,A=I-2,B=A/2,C=B-2,D=C/2,NK=4,NF=6,cy=612;
  // In the middle of the screen; where the panels on the right (488 points with their margin, see descent-tray) would come too near the last layers, in the middle of what they leave free;
  // with room enough, in the middle between the desktop icons on the left (330) and the panels.
  const free=W-488*H/innerHeight,full=W/1920*.95,aside=W/2+540*full+24>free,k=aside?Math.min(full,(free-90)/1094):full,mid=aside?(free-1090*k>390?(330+free)/2:free/2):W/2;
  const K1=[[-1,0,1,-2,0,2,-1,0,1],[-1,-2,-1,0,0,0,1,2,1],[0,1,2,-1,0,1,-2,-1,0],[2,1,0,1,0,-1,0,-1,-2]],K2=[[-1,2,-1,-1,2,-1,-1,2,-1],[1,1,-1,1,0,-1,-1,-1,-1],[-1,1,1,-1,0,1,-1,-1,-1],[-1,-1,-1,-1,0,1,-1,1,1],[-1,-1,-1,1,0,-1,1,1,-1],[-1,-1,-1,2,2,2,-1,-1,-1]],MIX=[[0,1],[0,1],[1,2],[0,3],[1,3],[2,3]];
  const conv=(m,n,q)=>{const o=n-2,r=new Float32Array(o*o);for(let y=0;y<o;y++)for(let x=0;x<o;x++){let s=0;for(let i=0;i<9;i++)s+=q[i]*m[(y+(i/3|0))*n+x+i%3];r[y*o+x]=s}return r};
  const unit=r=>{let M=.01;for(const v of r)M=Math.max(M,v);return r.map(v=>Math.max(0,v)/M)};
  const pool=(m,n)=>{const o=n/2,r=new Float32Array(o*o);for(let y=0;y<o;y++)for(let x=0;x<o;x++)r[y*o+x]=Math.max(m[2*y*n+2*x],m[2*y*n+2*x+1],m[(2*y+1)*n+2*x],m[(2*y+1)*n+2*x+1]);return r};
  const write=(d,turn,size,dx,dy)=>{const c=document.createElement('canvas'),Z=8;c.width=c.height=I*Z;const q=c.getContext('2d',{willReadFrequently:true});q.fillStyle='#fff';q.textAlign='center';q.textBaseline='alphabetic';q.font=`700 ${I*Z*size}px "Segoe Print","Ink Free","Comic Sans MS",sans-serif`;q.translate(I*Z/2+dx*Z,I*Z/2+dy*Z);q.rotate(turn);
    const b=q.measureText(d);q.fillText(d,0,(b.actualBoundingBoxAscent-b.actualBoundingBoxDescent)/2);const p=q.getImageData(0,0,I*Z,I*Z).data,r=new Float32Array(I*I);for(let y=0;y<I;y++)for(let x=0;x<I;x++){let s=0;for(let j=0;j<Z;j++)for(let i=0;i<Z;i++)s+=p[4*((y*Z+j)*I*Z+x*Z+i)+3];r[y*I+x]=s/255/Z/Z}return r};
  const run=im=>{const a=K1.map(q=>unit(conv(im,I,q))),b=a.map(m=>pool(m,A)),c=MIX.map(([i,j],f)=>{const p=conv(b[i],B,K2[f]),q=conv(b[j],B,K2[f]);return unit(p.map((v,n)=>v+q[n]))}),d=c.map(m=>pool(m,C)),flat=[];d.forEach(m=>flat.push(...m));return{im,a,b,c,d,flat}};
  const cen=v=>{const m=v.reduce((a,b)=>a+b)/v.length,u=v.map(x=>x-m),l=Math.hypot(...u)||1;return u.map(x=>x/l)},models=Array.from({length:10},(_,d)=>cen(run(write(d,0,1.17,0,0)).flat));
  const memo=new Map(),ORDER=[3,8,5,2,9,6,4,7,0,1],look=n=>{if(memo.has(n))return memo.get(n);const d=ORDER[n%10],r=run(write(d,(hash(n,1)-.5)*.16,1.13+.07*hash(n,2),(hash(n,3)-.5)*.8,(hash(n,4)-.5)*.8)),f=cen(r.flat),z=models.map(m=>Math.exp(8*m.reduce((s,v,i)=>s+v*f[i],0))),s=z.reduce((a,b)=>a+b);
    r.p=z.map(v=>v/s);r.top=r.p.indexOf(Math.max(...r.p));r.h=Array.from({length:HID},(_,j)=>{let q=0;f.forEach((v,i)=>q+=v*(hash(i,j,77)-.5));return q});const M=Math.max(...r.h.map(Math.abs));r.h=r.h.map(v=>clamp(.5+.5*v/M));memo.set(n,r);if(memo.size>3)memo.delete(memo.keys().next().value);return r},HID=12;
  // where everything stands, in a frame 1920 wide: centre of the column, side of one map, distance between maps
  const X={im:[534,196],a:[790,138,157],b:[932,92,157],c:[1066,88,105],d:[1170,52,105],flat:1240,hid:1318,out:1398},yy=(i,n,step)=>cy+(i-(n-1)/2)*step;
  const hue=[0,1/3,2/3,1].map(v=>ramp(th.cs,v)),hue2=Array.from({length:NF},(_,f)=>ramp(th.cs,f/(NF-1)));
  const base=layer(W,H,g=>{backdrop(g,W,H,th);glow(g,mid,H/2,640,th.cs[1],th.dark?.12:.07)});
  const card=(g,x,y,s,c,a)=>{g.fillStyle=th.dark?rgba(th.bg[0].map((v,i)=>mix(v,c[i],.09)),.92):rgba([255,255,255],.74);g.strokeStyle=rgba(lift(th,c,.1),(th.dark?.55:.7)*a);g.lineWidth=1.3;g.beginPath();g.roundRect(x-s/2-4,y-s/2-4,s+8,s+8,6);g.fill();g.stroke()};
  const BIN=7,map=(g,m,n,x,y,s,c,go,a)=>{const z=s/n,bins=Array.from({length:BIN},()=>[]);for(let i=0;i<n*n;i++){if(m[i]<.06||i>=go)continue;bins[Math.min(BIN-1,m[i]*BIN|0)].push(i)}bins.forEach((b,q)=>{if(!b.length)return;g.fillStyle=rgba(lift(th,c,.05*q),(.12+.88*(q+.5)/BIN)*a);g.beginPath();for(const i of b)g.rect(x-s/2+(i%n)*z+.4,y-s/2+(i/n|0)*z+.4,z-.8,z-.8);g.fill()})};
  const curve=(g,x0,y0,x1,y1)=>{const d=(x1-x0)*.5;g.moveTo(x0,y0);g.bezierCurveTo(x0+d,y0,x1-d,y1,x1,y1)};
  const ST=[[534,'input','22×22'],[790,'conv 3×3','4 × 20×20'],[932,'pool','4 × 10×10'],[1066,'conv 3×3','6 × 8×8'],[1170,'pool','6 × 4×4'],[1244,'flatten','96'],[1318,'dense','12'],[1420,'softmax','10']],GROUP=[[534,'Điểm ảnh'],[861,'Cạnh, nét thẳng'],[1118,'Góc, nét cong'],[1420,'Chữ số']];
  // when each step begins and how long it takes
  const S={im:[FROM,.8],a:[3,20],b:[23.5,5],c:[29,9],d:[38.5,3.5],flat:[42.3,3],hid:[45.3,2.6],out:[48,3]};
  return (g,t)=>{
    base(g);g.save();g.translate(mid,H/2);g.scale(k,k);g.translate(-981,-620); /* 981,620: the middle of the drawing */g.lineCap=g.lineJoin='round';
    t/=SLOW;const n=Math.max(0,Math.floor((t-FROM)/(T-FROM))),u=t-n*(T-FROM),R=look(n),out=1-ss(T-.8,T,u),at=q=>clamp((u-S[q][0])/S[q][1]),done=q=>u>S[q][0]+S[q][1],on=q=>u>=S[q][0]&&!done(q),see=ss(0,1,at('im'))*out;
    // the wiring, always there
    const wire=(c,a,w,f)=>{g.strokeStyle=rgba(c,a);g.lineWidth=w;g.beginPath();f();g.stroke()},dim=th.dark?.20:.30;
    const im=X.im,ax=X.a,bx=X.b,cx=X.c,dx=X.d,KX=684;
    for(let i=0;i<NK;i++){const y=yy(i,NK,ax[2]);wire(hue[i],dim+.10,1.2,()=>{curve(g,im[0]+im[1]/2+5,cy,KX-24,y);g.moveTo(KX+24,y);g.lineTo(ax[0]-ax[1]/2-5,y);g.moveTo(ax[0]+ax[1]/2+5,y);g.lineTo(bx[0]-bx[1]/2-5,y)})}
    for(let f=0;f<NF;f++){const y=yy(f,NF,cx[2]);for(const i of MIX[f])wire(hue[i],dim,1.1,()=>curve(g,bx[0]+bx[1]/2+5,yy(i,NK,bx[2]),cx[0]-cx[1]/2-5,y));wire(hue2[f],dim+.08,1.1,()=>{g.moveTo(cx[0]+cx[1]/2+5,y);g.lineTo(dx[0]-dx[1]/2-5,y)})}
    const FH=512,fy=i=>cy-FH/2+(i+.5)*FH/96,hy=j=>yy(j,HID,34),oy=d=>yy(d,10,33);
    for(let f=0;f<NF;f++)wire(hue2[f],dim,1.1,()=>{const y=yy(f,NF,dx[2]);curve(g,dx[0]+dx[1]/2+5,y-14,X.flat-6,fy(f*16+1));curve(g,dx[0]+dx[1]/2+5,y+14,X.flat-6,fy(f*16+14))});
    wire(th.line,th.dark?.13:.20,.9,()=>{for(let j=0;j<HID;j++){for(let f=0;f<NF;f++)curve(g,X.flat+7,fy(f*16+8),X.hid-9,hy(j));for(let d=0;d<10;d++)if(hash(j,d,5)>.35)curve(g,X.hid+9,hy(j),X.out-9,oy(d))}});
    // the picture
    const soft=th.dark?0:.24;card(g,im[0],cy,im[1],th.cs[0],1);map(g,R.im,I,im[0],cy,im[1],th.dark?th.ink:th.ink,1e9,see*.95);
    // the four filters: light squares look for ink, dark ones for none
    for(let i=0;i<NK;i++){const y=yy(i,NK,ax[2]),z=13,q=on('a')?1:.70+soft;card(g,KX,y,3*z-2,hue[i],.6);for(let c=0;c<9;c++){const v=K1[i][c]/2,x0=KX+(c%3-1.5)*z,y0=y+((c/3|0)-1.5)*z;g.fillStyle=v>0?rgba(lift(th,hue[i],.25),(.25+.75*v)*q):v<0?rgba(th.dark?[0,0,0]:th.ink,(.30-.35*v)*q):rgba(hue[i],.13*q);g.beginPath();g.roundRect(x0+.8,y0+.8,z-1.6,z-1.6,2);g.fill()}g.strokeStyle=rgba(lift(th,hue[i],.15),.8*q);g.lineWidth=1.2;g.beginPath();g.roundRect(KX-1.5*z-3,y-1.5*z-3,3*z+6,3*z+6,4);g.stroke()}
    // maps that fill while a window glides over what is before them
    const fill=(key,N,m,cnt,box,col)=>{const p=at(key),go=done(key)?1e9:p*N*N;for(let i=0;i<cnt;i++){const y=yy(i,cnt,box[2]);card(g,box[0],y,box[1],col[i],1);if(p>0)map(g,m[i],N,box[0],y,box[1],col[i],Math.floor(go),out)}return on(key)?[Math.min(N-1,go%N),go/N|0]:null};
    const cell=(box,y,N,x0,y0,w)=>{const z=box[1]/N;return[box[0]-box[1]/2+x0*z,y-box[1]/2+y0*z,w*z]};
    const beam=(from,to,c)=>{g.fillStyle=rgba(c,th.dark?.10:.13);g.beginPath();g.moveTo(from[0]+from[2],from[1]);g.lineTo(to[0]+to[2]/2,to[1]+to[2]/2);g.lineTo(from[0]+from[2],from[1]+from[2]);g.fill();g.strokeStyle=rgba(c,.55);g.lineWidth=1.1;g.stroke()};
    const frame=(q,c)=>{g.strokeStyle=rgba(lift(th,c,.4),1);g.lineWidth=2.2;g.beginPath();g.roundRect(q[0]-1,q[1]-1,q[2]+2,q[2]+2,3);g.stroke()};
    const spot=(q,c)=>{glow(g,q[0]+q[2]/2,q[1]+q[2]/2,q[2]*1.6+10,c,.85);g.fillStyle=rgba(lift(th,c,.6),.95);g.fillRect(...q,q[2])};
    let w=fill('a',A,R.a,NK,ax,hue);
    if(w){const q=cell(im,cy,I,w[0],w[1],3);for(let i=0;i<NK;i++){const y=yy(i,NK,ax[2]),to=cell(ax,y,A,w[0],w[1],1);g.strokeStyle=rgba(lift(th,hue[i],.2),.75);g.lineWidth=1.3;g.beginPath();curve(g,q[0]+q[2],q[1]+q[2]/2,KX-24,y);g.moveTo(KX+24,y);g.lineTo(to[0],to[1]+to[2]/2);g.stroke();spot(to,hue[i])}g.fillStyle=rgba(th.cs[1],.22);g.fillRect(...q,q[2]);frame(q,th.cs[1])}
    w=fill('b',B,R.b,NK,bx,hue);if(w)for(let i=0;i<NK;i++){const y=yy(i,NK,ax[2]),q=cell(ax,y,A,2*w[0],2*w[1],2),to=cell(bx,y,B,w[0],w[1],1);beam(q,to,hue[i]);frame(q,hue[i]);spot(to,hue[i])}
    w=fill('c',C,R.c,NF,cx,hue2);if(w){for(let f=0;f<NF;f++){const to=cell(cx,yy(f,NF,cx[2]),C,w[0],w[1],1);for(const i of MIX[f]){const q=cell(bx,yy(i,NK,bx[2]),B,w[0],w[1],3);g.strokeStyle=rgba(lift(th,hue[i],.2),.6);g.lineWidth=1.2;g.beginPath();curve(g,q[0]+q[2],q[1]+q[2]/2,to[0],to[1]+to[2]/2);g.stroke()}spot(to,hue2[f])}for(let i=0;i<NK;i++)frame(cell(bx,yy(i,NK,bx[2]),B,w[0],w[1],3),hue[i])}
    w=fill('d',D,R.d,NF,dx,hue2);if(w)for(let f=0;f<NF;f++){const y=yy(f,NF,cx[2]),q=cell(cx,y,C,2*w[0],2*w[1],2),to=cell(dx,y,D,w[0],w[1],1);beam(q,to,hue2[f]);frame(q,hue2[f]);spot(to,hue2[f])}
    // all of it in one long row
    g.fillStyle=th.dark?rgba(th.bg[0],.9):rgba([255,255,255],.74);g.strokeStyle=rgba(th.line,.6);g.lineWidth=1.2;g.beginPath();g.roundRect(X.flat-7,cy-FH/2-4,14,FH+8,5);g.fill();g.stroke();
    const fl=at('flat')*96;R.flat.forEach((v,i)=>{const f=i/16|0,j=i%16,z=clamp((at('flat')*22-j)/3);if(z<=0)return;g.fillStyle=rgba(lift(th,hue2[f],.3*v),(.10+.90*v)*z*out);g.fillRect(X.flat-4.5,fy(i)-2.2,9,4.4)});
    if(on('flat'))for(let f=0;f<NF;f++){const j=Math.min(15,at('flat')*22|0),q=cell(dx,yy(f,NF,dx[2]),D,j%4,j/4|0,1);g.strokeStyle=rgba(lift(th,hue2[f],.3),.8);g.lineWidth=1.3;g.beginPath();curve(g,q[0]+q[2],q[1]+q[2]/2,X.flat-6,fy(f*16+j));g.stroke();frame(q,hue2[f])}
    // the dense layer weighs them, and the likeliest digit wins
    const hp=at('hid'),op=at('out');if(hp>0)for(let j=0;j<HID;j++){const v=R.h[j];wire(ramp(th.cs,j/(HID-1)),.42*v*v*ss(0,.5,hp)*out,1.3,()=>{for(let f=0;f<NF;f++)curve(g,X.flat+7,fy(f*16+8),X.hid-9,hy(j))});if(hp<1)for(let f=0;f<NF;f+=2){const e=clamp(hp*1.5-.25*hash(j,f)),b=1-e,x=mix(X.flat+7,X.hid-9,e),y=mix(fy(f*16+8),hy(j),e*e*(3-2*e));if(e>0&&e<1)glow(g,x,y,9,hue2[f],.9*v)}}
    if(op>0){wire(ramp(th.cs,R.top/9),.75*ss(0,.5,op)*out,1.5,()=>{for(let j=0;j<HID;j++)if(R.h[j]>.45)curve(g,X.hid+9,hy(j),X.out-9,oy(R.top))})}
    for(let j=0;j<HID;j++){const v=R.h[j]*ss(.4,1,hp)*out,c=ramp(th.cs,j/(HID-1));if(v>.5)glow(g,X.hid,hy(j),26,c,.7*v);g.fillStyle=th.dark?rgba(th.bg[0],1):rgba([255,255,255],1);g.beginPath();g.arc(X.hid,hy(j),8,0,TAU);g.fill();g.fillStyle=rgba(lift(th,c,.2),.10+.90*v);g.fill();g.strokeStyle=rgba(lift(th,c,.1),.75);g.lineWidth=1.3;g.stroke()}
    g.textBaseline='middle';for(let d=0;d<10;d++){const y=oy(d),win=d===R.top,v=R.p[d]*ss(0,1,op),c=ramp(th.cs,d/9),hi=win&&op>.6?ss(.6,1,op)*out:0;if(hi)glow(g,X.out,y,48,c,.85*hi);g.fillStyle=th.dark?rgba(th.bg[0],1):rgba([255,255,255],1);g.beginPath();g.arc(X.out,y,8.5+2.5*hi,0,TAU);g.fill();g.fillStyle=rgba(lift(th,c,.2),(.08+.92*v*out));g.fill();g.strokeStyle=rgba(lift(th,c,.1),.8);g.lineWidth=1.3;g.stroke();
      g.textAlign='left';g.font=`${hi?700:500} ${17+5*hi}px ${MONO}`;g.fillStyle=rgba(hi?lift(th,c,.45):th.ink,.55+.45*hi);g.fillText(d,X.out+17,y+1);g.fillStyle=rgba(th.line,.20);g.beginPath();g.roundRect(X.out+36,y-4,54,8,4);g.fill();if(v*out>.01){g.fillStyle=rgba(lift(th,c,.15),.95);g.beginPath();g.roundRect(X.out+36,y-4,Math.max(8,54*v)*1,8,4);g.globalAlpha=out;g.fill();g.globalAlpha=1}
      if(hi){g.font=`600 14px ${MONO}`;g.fillStyle=rgba(th.ink,.9*hi);g.fillText(Math.round(100*R.p[d])+'%',X.out+97,y+1)}}
    // names of the steps; the one at work stands out
    const act=[on('im'),on('a'),on('b'),on('c'),on('d'),on('flat'),on('hid'),on('out')];g.textAlign='center';ST.forEach(([x,a,b],i)=>{const y=i%2&&i>3?952:952,s=i>3&&i<7?12.5:14;g.font=`600 ${s}px ${MONO}`;g.fillStyle=rgba(act[i]?lift(th,th.cs[0],.25):th.ink,act[i]?1:.58+soft);g.fillText(a,x,y);g.font=`400 ${s-2}px ${MONO}`;g.fillStyle=rgba(th.ink,.40+soft);g.fillText(b,x,y+18)});
    const gi=u<3?0:u<29?1:u<42.3?2:3;GROUP.forEach(([x,a],i)=>{g.font=`${i===gi?600:400} 16px ${MONO}`;g.fillStyle=rgba(i===gi?lift(th,th.cs[i],.25):th.ink,i===gi?1:.45+soft);g.fillText(a,x,i===3?808:272)});
    g.restore();
  }}

// 13. A classifier learning to tell two (or more) kinds of points apart: the border bends until it follows the data.
function boundary(W,H,th){
  const T=26,cx=W/2,cy=H*.46,R=H*.40,X=1.42,w=192,h=108,small=document.createElement('canvas');small.width=w;small.height=h;const q=small.getContext('2d'),im=q.createImageData(w,h);
  const sets=[[1,5.6,1],[2,4.6,-1],[1,7.2,-1],[3,4.2,1]],cl=[th.cs[0],th.cs[2]],base=layer(W,H,g=>backdrop(g,W,H,th));
  const pts=sets.map(([m,k,d],s)=>Array.from({length:230},(_,i)=>{const c=i%2,arm=hash(s,i,7)*m|0,r=.10+.86*Math.sqrt(hash(s,i,1)),a=(d*k*r+Math.PI*c+TAU*arm+bell(s,i,2)*.30)/m;return{r,a,c,x:cx+Math.cos(a)*r*R*X,y:cy+Math.sin(a)*r*R}}));
  return (g,t)=>{
    base(g);const n=Math.floor(t/T),u=t-n*T,s=n%sets.length,[m,k,d]=sets[s],out=1-ss(T-2.6,T-.6,u),inn=ss(0,2,u),see=out*inn;
    // it learns fast at first, then slower, with small doubts on the way
    const p=1-Math.pow(1-clamp((u-1.5)/16),2.6),k0=d*k*p+.16*Math.sin(u*2.3)*(1-p),off=(1-p)*.9*Math.sin(u*.55+n),sharp=.7+3.6*p;
    for(let y=0;y<h;y++)for(let x=0;x<w;x++){const X0=(x+.5)/w*W-cx,Y0=(y+.5)/h*H-cy,a=X0/(R*X),b=Y0/R,r=Math.sqrt(a*a+b*b),f=Math.tanh(sharp*Math.cos(m*Math.atan2(b,a)-k0*r-off)),c=f>0?cl[0]:cl[1],i=4*(y*w+x),z=1-ss(.62,1.22,r);im.data[i]=c[0];im.data[i+1]=c[1];im.data[i+2]=c[2];im.data[i+3]=255*z*see*(th.dark?.10+.17*Math.abs(f):.10+.20*Math.abs(f))}
    q.putImageData(im,0,0);g.imageSmoothingEnabled=true;g.imageSmoothingQuality='high';g.drawImage(small,0,0,W,H);
    g.lineCap='round';
    for(const [lv,al,lw] of [[0,.95,3],[.35,.30,1.2],[-.35,.30,1.2],[.68,.17,1],[-.68,.17,1]])for(let j=0;j<m;j++)for(const sg of [1,-1]){
      const gr=g.createRadialGradient(cx,cy,0,cx,cy,R*X);const c=lv===0?(th.dark?th.ink:th.ink):lv>0?cl[0]:cl[1];gr.addColorStop(0,rgba(c,al*see));gr.addColorStop(.72,rgba(c,al*see));gr.addColorStop(1,rgba(c,0));
      g.strokeStyle=gr;g.lineWidth=lw;g.beginPath();for(let i=0;i<=90;i++){const r=i/90*1.12,a=(k0*r+off+sg*Math.acos(lv)+TAU*j)/m,x=cx+Math.cos(a)*r*R*X,y=cy+Math.sin(a)*r*R;i?g.lineTo(x,y):g.moveTo(x,y)}g.stroke()}
    pts[s].forEach((o,i)=>{const f=Math.cos(m*o.a-k0*o.r-off),ok=(f>0)===(o.c===0),z=ss(0,.5,u-1.6*hash(i,3))*out,c=lift(th,cl[o.c],.18);if(z<=0)return;if(!ok&&p>.02){g.strokeStyle=rgba(th.cs[3],.85*z);g.lineWidth=1.8;g.beginPath();g.arc(o.x,o.y,11,0,TAU);g.stroke()}
      if(i%5===0)glow(g,o.x,o.y,20,c,.5*z);g.fillStyle=rgba(c,z);g.beginPath();g.arc(o.x,o.y,5.2*(.5+.5*z),0,TAU);g.fill();g.strokeStyle=rgba(th.dark?th.bg[0]:[255,255,255],.75*z);g.lineWidth=1.2;g.stroke()});
  }}

// 14. Fourier: circles upon circles, each at its own even speed, together draw a sign.
function fourier(W,H,th){
  const T=30,cx=W/2,cy=H*.455,S=H*.0033,N=360,TERMS=64;
  const signs=[
    [[-88,-62],[-70,-88],[92,-88],[92,-62],[52,-62],[52,46],[62,62],[84,52],[90,70],[62,90],[34,82],[24,58],[24,-62],[-20,-62],[-26,20],[-44,78],[-66,92],[-82,78],[-62,44],[-50,-10],[-48,-62]],
    [[-80,-92],[78,-92],[82,-48],[62,-48],[52,-70],[-36,-70],[28,-2],[-42,68],[56,68],[70,42],[88,42],[80,94],[-84,94],[-84,76],[-6,-2],[-80,-76]],
    [[-62,-92],[-22,-92],[-4,-74],[62,70],[78,78],[84,92],[48,94],[32,80],[-6,-10],[-46,92],[-80,92],[-20,-42],[-34,-72],[-62,-76]],
    Array.from({length:120},(_,i)=>{const a=TAU*i/120;return[118*Math.sin(a),62*Math.sin(2*a)]})];
  const plan=signs.map(P=>{const l=P.map((p,i)=>Math.hypot(P[(i+1)%P.length][0]-p[0],P[(i+1)%P.length][1]-p[1])),all=l.reduce((a,b)=>a+b),z=[];let i=0,s=0;for(let k=0;k<N;k++){const d=k/N*all;while(s+l[i]<d)s+=l[i++];const f=(d-s)/l[i],a=P[i],b=P[(i+1)%P.length];z.push([mix(a[0],b[0],f),mix(a[1],b[1],f)])}
    const o=[];for(let f=-TERMS/2;f<=TERMS/2;f++){let x=0,y=0;z.forEach(([a,b],k)=>{const w=-TAU*f*k/N,c=Math.cos(w),s=Math.sin(w);x+=a*c-b*s;y+=a*s+b*c});x/=N;y/=N;o.push({f,r:Math.hypot(x,y),a:Math.atan2(y,x)})}return o.filter(c=>c.f).sort((a,b)=>b.r-a.r)});
  const line=plan.map(c=>Array.from({length:721},(_,i)=>c.reduce((p,k)=>{const a=k.a+TAU*k.f*i/720;return[p[0]+k.r*Math.cos(a),p[1]+k.r*Math.sin(a)]},[0,0])));
  const base=layer(W,H,g=>{backdrop(g,W,H,th);glow(g,cx,cy,600,th.cs[2],th.dark?.16:.09);g.strokeStyle=rgba(th.line,th.dark?.12:.16);g.lineWidth=1;for(let r=1;r<=4;r++){g.beginPath();g.arc(cx,cy,r*112,0,TAU);g.stroke()}g.beginPath();g.moveTo(cx-560,cy);g.lineTo(cx+560,cy);g.moveTo(cx,cy-450);g.lineTo(cx,cy+450);g.stroke()});
  return (g,t)=>{
    base(g);g.lineCap='butt';g.lineJoin='round';const n=Math.floor(t/T),u=t-n*T,k=n%plan.length,C=plan[k],Z=line[k],v=clamp((u-.8)/22),out=1-ss(T-2.2,T-.3,u),arm=(1-ss(23,25,u))*ss(0,.9,u),m=Math.floor(v*720),pt=i=>[cx+Z[i][0]*S,cy+Z[i][1]*S];
    // the drawing so far
    for(const [w,a] of [[17,.10],[8,.20],[3.6,1]])for(let c=0;c<24;c++){const i0=c*30,i1=Math.min(m,i0+30);if(i1<=i0)break;g.strokeStyle=rgba(lift(th,ramp(th.cs,.5-.5*Math.cos(TAU*(c+.5)/24)),.18),a*out);g.lineWidth=w;g.beginPath();for(let i=i0;i<=i1;i++)i>i0?g.lineTo(...pt(i)):g.moveTo(...pt(i));g.stroke()}
    g.lineCap='round';if(arm>0){let x=0,y=0;const J=[[cx,cy]];C.forEach((c,i)=>{const a=c.a+TAU*c.f*v;if(c.r*S>2){g.strokeStyle=rgba(lift(th,ramp(th.cs,i/14),.1),(th.dark?.55:.6)*arm/(1+i*.10));g.lineWidth=1.5;g.beginPath();g.arc(cx+x*S,cy+y*S,c.r*S,0,TAU);g.stroke()}x+=c.r*Math.cos(a);y+=c.r*Math.sin(a);J.push([cx+x*S,cy+y*S])});
      g.strokeStyle=rgba(th.ink,.75*arm);g.lineWidth=2;g.beginPath();J.forEach((p,i)=>i?g.lineTo(...p):g.moveTo(...p));g.stroke();J.slice(0,8).forEach((p,i)=>{g.fillStyle=rgba(lift(th,ramp(th.cs,i/14),.2),arm);g.beginPath();g.arc(...p,4.5-i*.35,0,TAU);g.fill()});
      const e=J[J.length-1];glow(g,...e,52,th.cs[3],.8*arm);g.fillStyle=rgba(th.dark?[255,255,255]:th.cs[3],arm);g.beginPath();g.arc(...e,6.5,0,TAU);g.fill()}
  }}

// 15. The network of the world: a turning globe of machines, with messages leaping from one to another.
function network(W,H,th){
  const N=430,P=Array.from({length:N},(_,i)=>{const y=1-2*(i+.5)/N,r=Math.sqrt(1-y*y),a=i*2.39996+(hash(i,1)-.5)*.10;return[r*Math.cos(a),y,r*Math.sin(a)]}),E=near(P,4),cx=W/2,cy=H*.455,R=H*.29;
  const col=P.map(p=>lift(th,ramp(th.cs,clamp((p[1]+p[0]*.35+1.2)/2.4)),.10)),Q=10,own=E.map(([i])=>Math.min(Q-1,clamp((P[i][1]+P[i][0]*.35+1.2)/2.4)*Q|0));
  const base=layer(W,H,g=>{backdrop(g,W,H,th);glow(g,cx,cy,R*2,th.cs[1],th.dark?.26:.16)}),LIFE=5.2,GAP=.55;
  const slerp=(a,b,f)=>{const d=clamp(a[0]*b[0]+a[1]*b[1]+a[2]*b[2],-1,1),w=Math.acos(d),s=Math.sin(w)||1,x=Math.sin((1-f)*w)/s,y=Math.sin(f*w)/s;return a.map((v,i)=>v*x+b[i]*y)};
  const pick=n=>{const a=hash(n,1)*N|0;let b=a,bd=9;for(let k=0;k<14;k++){const c=hash(n,2,k)*N|0,d=Math.abs(Math.acos(clamp(P[a][0]*P[c][0]+P[a][1]*P[c][1]+P[a][2]*P[c][2],-1,1))-1.25);if(d<bd){bd=d;b=c}}return[a,b]};
  return (g,t)=>{
    base(g);g.lineCap='round';const a=t*.075,b=-.36,put=p=>{const q=turn(p,a,b);return[cx+q[0]*R*1.12,cy+q[1]*R*1.12,q[2],q[3]]},S=P.map(put),heat=new Float32Array(N);
    const ring=(tilt,r,c,sp,front)=>{g.strokeStyle=rgba(lift(th,c,.1),front?(th.dark?.55:.65):.18);g.lineWidth=1.5;g.beginPath();let pen=false;const at=k=>{const x=Math.cos(k)*r,z=Math.sin(k)*r;return[x*Math.cos(tilt),x*Math.sin(tilt)+z*.22,z]};for(let i=0;i<=120;i++){const p=at(TAU*i/120);if((p[2]<0)!==front){pen=false;continue}const s=3.4/(3.4+p[2]);const X=cx+p[0]*R*s,Y=cy+p[1]*R*s;pen?g.lineTo(X,Y):g.moveTo(X,Y);pen=true}g.stroke();
      for(let k=0;k<3;k++){const p=at(t*sp+TAU*k/3);if((p[2]<0)!==front)continue;const s=3.4/(3.4+p[2]),X=cx+p[0]*R*s,Y=cy+p[1]*R*s;glow(g,X,Y,34,c,front?.8:.25);g.fillStyle=rgba(lift(th,c,.5),front?1:.4);g.beginPath();g.arc(X,Y,5*s,0,TAU);g.fill()}};
    ring(-.35,1.55,th.cs[0],.16,false);ring(.30,1.7,th.cs[3],-.12,false);
    const n1=Math.floor(t/GAP),A=[];for(let n=n1-Math.ceil(LIFE/GAP);n<=n1;n++){if(n<0&&t>LIFE)continue;const u=(t-n*GAP)/LIFE;if(u<0||u>1)continue;const [i,j]=pick(n);A.push([n,i,j,u]);heat[i]+=Math.exp(-u*9);heat[j]+=u>.55?Math.exp(-(u-.55)*8):0}
    for(let c=0;c<Q;c++)for(let z=0;z<3;z++){g.strokeStyle=rgba(lift(th,ramp(th.cs,(c+.5)/Q),.08),(th.dark?[.50,.30,.09]:[.60,.40,.13])[z]);g.lineWidth=[1.4,1.2,1][z];g.beginPath();E.forEach(([i,j],e)=>{if(own[e]!==c)return;const d=(S[i][2]+S[j][2])/2;if((d<-.45?0:d<.12?1:2)!==z)return;g.moveTo(S[i][0],S[i][1]);g.lineTo(S[j][0],S[j][1])});g.stroke()}
    S.forEach((s,i)=>{const f=s[2]<.1,h=clamp(heat[i]);if(h>.05&&f)glow(g,s[0],s[1],46,col[i],.9*h);g.fillStyle=rgba(h>.3?lift(th,col[i],.5):col[i],f?.6+.4*clamp(-s[2]):.16);g.beginPath();g.arc(s[0],s[1],(f?2.5+1.6*clamp(-s[2]):1.7)+2.4*h*f,0,TAU);g.fill()});
    for(const [n,i,j,u] of A){const c=lift(th,ramp(th.cs,hash(n,4)),.25),h=ss(0,.55,u),l=ss(.42,1,u),M=30,al=1-ss(.8,1,u);let last=null;
      for(let k=0;k<=M;k++){const f=mix(l,h,k/M),q=slerp(P[i],P[j],f),o=1+.24*Math.sin(Math.PI*f),p=put(q.map(v=>v*o));if(last){const vis=p[2]<.25?1:.18;g.strokeStyle=rgba(c,(.15+.85*k/M)*vis*al);g.lineWidth=1.2+1.8*k/M;g.beginPath();g.moveTo(last[0],last[1]);g.lineTo(p[0],p[1]);g.stroke()}last=p}
      if(u<.56&&last[2]<.25){glow(g,last[0],last[1],26,c,.9);g.fillStyle=rgba(lift(th,c,.6),1);g.beginPath();g.arc(last[0],last[1],4,0,TAU);g.fill()}}
    ring(-.35,1.55,th.cs[0],.16,true);ring(.30,1.7,th.cs[3],-.12,true);
  }}

const SCENES={pathfinder,neural,circuit,bits,attention,descent,code,commits,sorting,embedding,diffusion,convolution,boundary,fourier,network};

// Puts a scene on a canvas. 30 frames a second are plenty for something behind the windows, and rest when hidden.
function show(cv,name,theme,{still=null,start=6,fps=30}={}){
  let draw,k,W,g,stop=false,last=-1e9;const th=THEME[theme];
  const fit=()=>{const r=Math.min(devicePixelRatio||1,2);cv.width=Math.max(2,Math.round(cv.clientWidth*r));cv.height=Math.max(2,Math.round(cv.clientHeight*r));k=cv.height/1080;W=cv.width/k;
    if(name==='bits'){draw=draw||bits(W,1080,th,cv)}else{g=g||cv.getContext('2d',{alpha:false});draw=SCENES[name](W,1080,th)}last=-1e9;if(still!==null)paint(still)};
  const paint=t=>{if(g){g.setTransform(k,0,0,k,0,0);g.globalAlpha=1}draw(g,t)};
  fit();let rest;const ro=new ResizeObserver(()=>{const r=Math.min(devicePixelRatio||1,2);if(cv.width===Math.max(2,Math.round(cv.clientWidth*r))&&cv.height===Math.max(2,Math.round(cv.clientHeight*r)))return;clearTimeout(rest);rest=setTimeout(fit,300)});ro.observe(cv);const t0=performance.now();
  if(still===null){const loop=n=>{if(stop)return;requestAnimationFrame(loop);if(n-last<1000/fps-3)return;last=n;paint((n-t0)/1000+start)};requestAnimationFrame(loop)}
  return {paint,end(){stop=true;ro.disconnect()}}}
