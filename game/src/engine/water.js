// Water: drawn ripples and foam that move in whole pixels, and a mirror worked out in the light pass.
import * as THREE from 'three';
import { material, VERT, FRAG, KIND, vec } from './common.js';
export function buildWater(terrain, shared) {
  const mat = material(shared, {
    uniforms: { ...terrain.uniforms, w1: { value: vec('#1f2f5c') }, w2: { value: vec('#29528a') }, w3: { value: vec('#3580b0') }, w4: { value: vec('#4fb3cc') }, w5: { value: vec('#8fdcdc') }, w6: { value: vec('#d3f5ea') } },
    vert: VERT + `in vec3 position; out vec3 P; void main(){ P=position; gl_Position=projectionMatrix*viewMatrix*vec4(P,1.); }`,
    frag: FRAG + `uniform sampler2D ground; uniform vec2 size; uniform float time; uniform vec3 w1,w2,w3,w4,w5,w6; in vec3 P;
float h(vec2 p){ vec3 q=fract(vec3(p.xyx)*.1031); q+=dot(q,q.yzx+33.33); return fract((q.x+q.y)*q.z); }
float n(vec2 p){ vec2 i=floor(p),f=fract(p); f=f*f*(3.-2.*f); return mix(mix(h(i),h(i+vec2(1,0)),f.x),mix(h(i+vec2(0,1)),h(i+vec2(1,1)),f.x),f.y); }
void main(){
  vec2 p=floor(P.xz*24.); ivec2 q=clamp(ivec2(p),ivec2(0),ivec2(size*24.)-1); vec4 g=texelFetch(ground,q,0); if(abs(floor(g.a*255.+.5)-1.-(floor(P.y+.5)*2.+1.))>.5) discard;
  float far=g.r*255., back=g.g*255., fall=step(.9,g.b), deep=fall>.5?0.:g.b*2., t=floor(time*8.)/8.;
  // Slow shapes of darker and lighter water, their edges wobbling row by row.
  float wob=floor(sin(p.y*.42+t*1.3)*1.6+sin(p.y*.17-t*.8)*1.8), a=n(vec2(p.x+wob+t*3.,p.y*1.7)/26.)+.35*n(vec2(p.x-wob-t*2.,p.y*2.)/9.); float d=far/34.+deep*.5+(a-.67)*.9;
  vec3 c=d<.22?w4:d<.74?w3:w2; float chk=mod(p.x+p.y,2.); if(abs(d-.22)<.035&&chk<1.) c=mix(w3,w4,.5); if(abs(d-.74)<.05&&chk<1.) c=mix(w2,w3,.5); if(d<.22) c=mix(c,w3,.35);
  // Ripples: short strokes that open, drift and close.
  for(int k=0;k<2;k++){ vec2 s=k==0?vec2(22.,9.):vec2(34.,14.), o=vec2(k*11,k*5), id=floor((p+o)/s), f=mod(p+o,s); float r=h(id+float(k)*17.), life=fract(t*.32+r*7.), len=(k==0?6.:11.)*sin(life*3.14159); vec2 m=vec2(4.+r*(s.x-14.)+life*4.,2.+floor(h(id+5.)*(s.y-4.))); float x=f.x-floor(m.x), y=f.y-m.y;
    if(r>.42&&abs(x)<len*.5){ float bow=abs(x)>len*.28?1.:0.; if(y==bow) c=k==0?w5:mix(w4,w5,.6); else if(y==bow+1.) c=mix(c,w2,.45); } }
  // Foam breathes along the shore, with a second thinner line farther out.
  float e=n(p/7.+vec2(t*.5,0.))*2.6, pulse=sin(t*1.6+n(p/30.)*6.)*1.1; if(far<1.4+e*.45+pulse*.5) c=w6; else { float o=6.5+pulse*1.6+e; if(abs(far-o)<.75&&n(p/5.+9.)>.42) c=w5; }
  if(fall>.5){ float z=back+n(vec2(p.x/3.+t*2.,p.y/3.-t*5.))*9.; if(z<7.) c=w6; else if(z<11.) c=w5; else if(z<18.&&n(p/2.+vec2(0.,-t*6.))>.62) c=w5; }
  else if(back<2.) c=mix(w3,w2,.6); else if(back<4.&&far>3.) c=mix(c,w2,.4);
  oColour=vec4(c,0.); oShape=vec4(far<4.5?0.:1.,h(vec2(floor(p.y),floor(t*3.))),0.,${KIND.water}./8.); }`,
  });
  const m = new THREE.Mesh(terrain.pond, mat); m.frustumCulled = false; m.matrixAutoUpdate = false; return m;
}
/** The mirror: looks up the picture from a water pixel along the reflected ray. Only what is on the screen can be seen in it. Figures have a picture of their own, and stand in front of the world's. */
export const MIRROR = `
vec4 mirror(ivec2 at, vec3 P, float jig){
  ivec2 q=at; q.x+=int(floor(sin(floor(P.z*24.)*.9+floor(time*6.)*.8)*1.4*(.4+jig)));
  for(int i=1;i<=STEPS;i++){ float t=float(i)*GAP; ivec2 s=q+ivec2(0,int(48.*t)); if(s.y>=int(full.y)) break; vec4 k=texelFetch(gShape,s,0); bool who=false; if(figures>.5){ vec4 g=texelFetch(fShape,s*int(fine),0); if(g.a>.05){ k=g; who=true; } } float kind=floor(k.a*8.+.5); if(kind<.5||kind==3.) continue; float y=who?heightOfFigure(s):heightOf(s); if(y>P.y+t-GAP*.9-.05&&y<P.y+t+GAP*1.6+.05&&y>P.y+.12) return vec4(who?texelFetch(fColour,s*int(fine),0).rgb:texelFetch(gColour,s,0).rgb,1.); }
  return vec4(0.);
}`;
