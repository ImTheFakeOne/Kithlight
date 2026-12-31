// Light: the sun and its colour through the day, one pass that lights the small picture pixel by pixel, the same pass once more for the figures' finer picture, and the enlargement to the window.
import * as THREE from 'three';
import { HEAD, KIND, hex } from './common.js';
import { MIRROR } from './water.js';
// hour, height of the sun, its bearing from the south towards the west, sun colour, light in the shade, night 0..1, richness
const DAY = [
  [0, 48, 62, [.17, .23, .40], [.27, .33, .60], 1, .96], [4.6, 40, 66, [.17, .22, .38], [.28, .33, .59], 1, .96], [5.8, 25, 74, [.40, .28, .20], [.50, .48, .70], .5, 1], [7, 32, 71, [.40, .33, .16], [.58, .58, .73], .06, 1.02],
  [9, 44, 63, [.36, .34, .22], [.61, .63, .74], 0, 1], [12, 50, 60, [.36, .35, .24], [.61, .63, .74], 0, 1], [16, 42, 62, [.38, .34, .18], [.60, .60, .72], 0, 1.02], [18, 28, 69, [.44, .31, .10], [.57, .52, .70], .16, 1.04], [19.3, 22, 73, [.33, .21, .08], [.48, .46, .71], .7, 1.04], [20.6, 34, 68, [.17, .22, .38], [.31, .35, .62], 1, .98], [24, 48, 62, [.17, .23, .40], [.27, .33, .60], 1, .96],
];
/** Fills `sky` with the light of an hour. Moves in steps of three minutes so shadows do not crawl every frame. */
export function skyAt(hour, sky) {
  const t = Math.round((((hour % 24) + 24) % 24) * 20) / 20; let i = 0; while (i < DAY.length - 2 && DAY[i + 1][0] <= t) i++; const a = DAY[i], b = DAY[i + 1], k = (t - a[0]) / (b[0] - a[0]), m = (x, y) => x + (y - x) * k;
  const up = m(a[1], b[1]) * Math.PI / 180, way = m(a[2], b[2]) * Math.PI / 180; sky.dir.set(-Math.sin(way) * Math.cos(up), Math.sin(up), Math.cos(way) * Math.cos(up)); sky.sun.set(m(a[3][0], b[3][0]), m(a[3][1], b[3][1]), m(a[3][2], b[3][2])); sky.shade.set(m(a[4][0], b[4][0]), m(a[4][1], b[4][1]), m(a[4][2], b[4][2])); sky.night = m(a[5], b[5]); sky.rich = m(a[6], b[6]); return sky;
}
export const MAX_LIGHTS = 24;
const FULL = HEAD + `in vec3 position; void main(){ gl_Position=vec4(position.xy,0.,1.); }`;
export function makeLight(low) {
  const tri = new THREE.BufferGeometry(); tri.setAttribute('position', new THREE.Float32BufferAttribute([-1, -1, 0, 3, -1, 0, -1, 3, 0], 3));
  const u = {
    gColour: { value: null }, gShape: { value: null }, gDepth: { value: null }, shadowMap: { value: null }, shadowMatrix: { value: new THREE.Matrix4() }, full: { value: new THREE.Vector2() }, corner: { value: new THREE.Vector2() }, eye: { value: new THREE.Vector2() }, span: { value: new THREE.Vector2() }, sun: { value: new THREE.Vector3() }, sunColour: { value: new THREE.Vector3() }, shade: { value: new THREE.Vector3() }, night: { value: 0 }, rich: { value: 1 }, time: { value: 0 }, clouds: { value: 1 }, indoor: { value: 0 }, void_: { value: new THREE.Vector3() },
    lights: { value: Array.from({ length: MAX_LIGHTS }, () => new THREE.Vector4()) }, hues: { value: Array.from({ length: MAX_LIGHTS }, () => new THREE.Vector4()) }, warms: { value: new Float32Array(MAX_LIGHTS) }, count: { value: 0 }, flash: { value: new THREE.Vector4(0, 0, 0, 0) }, fColour: { value: null }, fShape: { value: null }, fDepth: { value: null }, fine: { value: 2 }, figures: { value: 0 },
  };
  const frag = figures => HEAD + `${figures ? '\n#define FIGURES' : ''}
uniform sampler2D gColour,gShape,gDepth,shadowMap; uniform mat4 shadowMatrix; uniform vec2 full,corner,eye,span; uniform vec3 sun,sunColour,shade,void_; uniform float night,rich,time,clouds,indoor; uniform vec4 lights[${MAX_LIGHTS}],hues[${MAX_LIGHTS}],flash; uniform float warms[${MAX_LIGHTS}]; uniform int count; uniform sampler2D fColour,fShape,fDepth; uniform float fine,figures; out vec4 o;
#define STEPS ${low ? 0 : 30}
#define GAP .125
float slant(ivec2 q){ return (corner.y+full.y-1.-float(q.y)+.5)/24.; }        // z - y
float heightFrom(float d,float s){ float sum=eye.x-1.41421356*(eye.y+d*(span.y-span.x)+span.x); return (sum-s)*.5; }
float heightOf(ivec2 q){ return heightFrom(texelFetch(gDepth,q,0).r,slant(q)); }
// A figure's depth in the middle of one of the world's pixels: between its two rows there.
float figureDepth(ivec2 f){ int n=int(fine); ivec2 a=ivec2(f.x,f.y/n*n), b=a+ivec2(0,n-1); float A=texelFetch(fDepth,a,0).r, B=texelFetch(fDepth,b,0).r; return A>=1.?B:B>=1.?A:(A+B)*.5; }
float heightOfFigure(ivec2 q){ return heightFrom(figureDepth(q*int(fine)),slant(q)); }
float h(vec2 p){ vec3 q=fract(vec3(p.xyx)*.1031); q+=dot(q,q.yzx+33.33); return fract((q.x+q.y)*q.z); }
float n(vec2 p){ vec2 i=floor(p),f=fract(p); f=f*f*(3.-2.*f); return mix(mix(h(i),h(i+vec2(1,0)),f.x),mix(h(i+vec2(0,1)),h(i+vec2(1,1)),f.x),f.y); }
float bayer(vec2 p){ ivec2 q=ivec2(mod(p,4.)); int m[16]=int[16](0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5); return (float(m[q.y*4+q.x])+.5)/16.; }
${MIRROR}
void main(){
#ifdef FIGURES
  // The figures' own picture. A plain sheet is lit in pixels of the world, like the world; a dense one in its own, evenly and without dither.
  ivec2 px=ivec2(gl_FragCoord.xy); vec4 S=texelFetch(fShape,px,0); float kind=floor(S.a*8.+.5); if(kind<.5){ o=vec4(0.); return; } vec4 A=texelFetch(fColour,px,0); bool thin=S.g>.5; ivec2 at=px/int(fine);
  vec2 on=thin?gl_FragCoord.xy/fine:vec2(at)+.5, wpx=vec2(corner.x+on.x-.5,corner.y+full.y-on.y-.5); float by=thin?.5:bayer(wpx), s=(corner.y+full.y-on.y)/24., y=heightFrom(thin?texelFetch(fDepth,px,0).r:figureDepth(px),s); vec3 P=vec3((corner.x+on.x)/24.,y,s+y);
#else
  const bool thin=false; ivec2 at=ivec2(gl_FragCoord.xy); vec4 A=texelFetch(gColour,at,0), S=texelFetch(gShape,at,0); float kind=floor(S.a*8.+.5); vec2 wpx=vec2(corner.x+gl_FragCoord.x-.5,corner.y+full.y-gl_FragCoord.y-.5); float by=bayer(wpx);
  if(kind<.5){ o=vec4(void_,1.); return; }
  float y=heightOf(at), s=slant(at); vec3 P=vec3((corner.x+float(at.x)+.5)/24.,y,s+y);
#endif
  vec3 c=A.rgb; float lit=1., face=1.; vec3 N=vec3(0,1,0);
  if(kind==1.||kind==3.){
    if(kind==1.){ N=normalize(S.rgb*2.-1.); face=clamp(dot(N,sun)/max(sun.y,.3),0.,1.25); face=floor(face*5.+.5)/5.; }
    vec3 q=(shadowMatrix*vec4(P+N*.05+sun*.05,1.)).xyz*.5+.5; if(q.x>0.&&q.y>0.&&q.x<1.&&q.y<1.&&face>0.) lit=textureLod(shadowMap,q.xy,0.).r+.0009<q.z?0.:1.;
  } else lit=step(.5,S.r);
  // Clouds: big soft-cornered shapes sailing over, with a dithered border.
  if(clouds>0.){ vec2 cp=P.xz-sun.xz*(P.y*.8)+vec2(-time*.38,time*.12); float k=n(cp*.085)+.42*n(cp*.21+7.); k=(k-.98)*22.; lit*=1.-clouds*(thin?.45*clamp(k,0.,1.):k>by?.45:0.); }
  vec3 L=shade+sunColour*(face*lit); if(kind==1.&&N.y<.5) L*=.97;
  // Lamps: rings that fall off in a few steps, their borders dithered.
  vec3 lamp=vec3(0.); float warm=0.; for(int i=0;i<count;i++){ vec4 l=lights[i]; vec3 d=l.xyz-P; if(kind==2.) d.y*=.5; d.z*=1.05; float r=length(d)/l.w; if(r<1.){ float k=(1.-r); k=k*k*1.15+k*.25; if(kind==1.) k*=.45+.55*clamp(dot(N,normalize(d+vec3(0,.35,0)))+.35,0.,1.); k=min(k,.72); k=thin?k:floor(k*7.+by*.8)/7.; lamp+=hues[i].rgb*(k*hues[i].w); warm=max(warm,k*warms[i]); } }
  L*=mix(vec3(1.),vec3(1.,.7,.3),min(warm*(kind==2.?.5:1.5),1.)); // a carried flame drives the blue of the night away, so its light is amber even on grey stone; less so on people, whose coats keep their colours
  lamp=lamp/(vec3(1.)+lamp*.62); L+=lamp;
  
#ifndef FIGURES
  if(kind==3.){ vec4 m=vec4(0.); if(STEPS>0&&S.r>.5) m=mirror(at,P,S.g); if(m.a>.5) c=mix(c,m.rgb*vec3(.62,.78,.92),.42); else if(S.r>.5) c=mix(c,vec3(.42,.42,.80),night*.12); if(S.r>.5&&dot(lamp,vec3(1))>.25&&S.g>.35) c+=lamp*.16; }
#endif
  vec3 own=mix(c,vec3(dot(c,vec3(.36,.5,.14)))*1.08,.68); vec3 col=c*(L-lamp)+own*lamp; col=mix(col,c*1.04,A.a); if(kind==4.) col=c*(shade*.8+.25)+lamp*.08; if(kind==5.) col=c;
  // A little of a lamp's own light hangs in the air around it.
  for(int i=0;i<count;i++){ vec4 l=lights[i]; vec2 d=vec2(l.x*24.,(l.z-l.y)*24.)-(wpx+.5); float r=length(d*vec2(1.,1.08))/(l.w*8.); if(r<1.&&night>.05){ float k=thin?(1.-r)*(1.-r):floor((1.-r)*(1.-r)*4.+by*.7)/4.; col+=(vec3(1.)-col*.6)*hues[i].rgb*(k*.16*hues[i].w); } }
  // Grade: deeper colour, warm lights and cool darks, then the fifteen-bit steps of old picture chips.
  float g=dot(col,vec3(.3,.55,.15)); col=max(vec3(0.),mix(vec3(g),col,rich*1.02)); col=col+(col*(1.-col))*(col-.5)*.12; col=mix(col,flash.rgb,flash.a); col=clamp(col,0.,1.); if(!thin) col=floor(col*31.+.5)/31.;
  o=vec4(col,1.); }`;
  const pass = figures => { const mat = new THREE.RawShaderMaterial({ glslVersion: THREE.GLSL3, vertexShader: FULL, fragmentShader: frag(figures), uniforms: u, depthTest: false, depthWrite: false }), mesh = new THREE.Mesh(tri, mat), scene = new THREE.Scene(); mesh.frustumCulled = false; scene.add(mesh); scene.matrixWorldAutoUpdate = false; return scene; }, scene = pass(false), people = pass(true);
  // Enlarging: whole steps, hard pixels, and the part of a pixel the camera is ahead of the picture. The figures' picture lies on top. Where its pixels don't come out whole
  // (three pixels of the window for two of theirs), a window's pixel that two of them share gets both, by how much of it each covers: every one is exactly as big as the next, and none is lost.
  const v = { picture: { value: null }, people: { value: null }, fine: u.fine, figures: u.figures, scale: { value: 3 }, shift: { value: new THREE.Vector2() }, high: { value: 0 }, tall: { value: 0 }, fade: { value: new THREE.Vector4(0, 0, 0, 0) } };
  const show = new THREE.Mesh(tri, new THREE.RawShaderMaterial({ glslVersion: THREE.GLSL3, uniforms: v, depthTest: false, depthWrite: false, vertexShader: FULL, fragmentShader: HEAD + `uniform sampler2D picture, people; uniform float scale, high, tall, fine, figures; uniform vec2 shift; uniform vec4 fade; out vec4 o;
void main(){ vec2 p=vec2(gl_FragCoord.x,high-gl_FragCoord.y)+shift; ivec2 q=ivec2(floor(p/scale)); vec3 c=texelFetch(picture,ivec2(q.x,int(tall)-1-q.y),0).rgb;
  if(figures>.5){ float k=fine/scale; vec2 m=p*k, a=floor(m-k*.5+.001), b=floor(m+k*.5-.001), w=mix(vec2(0.),(m+k*.5-b)/k,notEqual(a,b)); int H=int(tall*fine)-1; vec4 f=vec4(0.);
    if(all(equal(a,b))){ vec4 g=texelFetch(people,ivec2(int(a.x),H-int(a.y)),0); f=vec4(g.rgb*g.a,g.a); } else for(int i=0;i<4;i++){ bvec2 far=bvec2((i&1)==1,i>1); float s=(far.x?w.x:1.-w.x)*(far.y?w.y:1.-w.y); if(s<=0.) continue; vec2 t=mix(a,b,far); vec4 g=texelFetch(people,ivec2(int(t.x),H-int(t.y)),0); f+=vec4(g.rgb*g.a,g.a)*s; }
    c=c*(1.-f.a)+f.rgb; }
  o=vec4(mix(c,fade.rgb,fade.a),1.); }` })); show.frustumCulled = false;
  const screen = new THREE.Scene(); screen.add(show); screen.matrixWorldAutoUpdate = false;
  return { u, v, scene, people, screen, dispose() { tri.dispose(); for (const x of [scene, people]) x.children[0].material.dispose(); show.material.dispose(); } };
}
