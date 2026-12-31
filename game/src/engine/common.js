// What every part of the engine shares: the pixel size, noise, colours, and the shader pieces that write the two pictures the light works from.
import * as THREE from 'three';
export const PX = 24;                       // small-picture pixels in one unit: across, along the ground and up
export const KIND = { none: 0, solid: 1, sprite: 2, water: 3, ghost: 4, bright: 5 };
export const hex = s => [parseInt(s.slice(1, 3), 16), parseInt(s.slice(3, 5), 16), parseInt(s.slice(5, 7), 16)];
export const vec = s => new THREE.Vector3(...hex(s).map(v => v / 255));
export function hash(x, y = 0, s = 0) { let h = Math.imul(x | 0, 374761393) ^ Math.imul(y | 0, 668265263) ^ Math.imul(s | 0, 1274126177); h = Math.imul(h ^ (h >>> 13), 1274126177); return ((h ^ (h >>> 16)) >>> 0) / 4294967296; }
export function rng(seed) { let a = (seed * 2654435761) >>> 0; return () => { a = (a + 0x6D2B79F5) | 0; let t = Math.imul(a ^ (a >>> 15), 1 | a); t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t; return ((t ^ (t >>> 14)) >>> 0) / 4294967296; }; }
// Soft noise that repeats every 512 pixels, worked out once. Values run from -1 to 1.
const N = 512, made = new Map();
export function noiseTable(cell, seed) {
  const key = cell + ':' + seed; if (made.has(key)) return made.get(key);
  const t = new Float32Array(N * N), n = N / cell, at = (x, y) => hash(x % n, y % n, seed) * 2 - 1, e = v => v * v * (3 - 2 * v);
  for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) { const X = x / cell | 0, Y = y / cell | 0, a = e(x / cell - X), b = e(y / cell - Y); t[y * N + x] = (at(X, Y) * (1 - a) + at(X + 1, Y) * a) * (1 - b) + (at(X, Y + 1) * (1 - a) + at(X + 1, Y + 1) * a) * b; }
  made.set(key, t); return t;
}
export const noiseAt = (t, x, y) => t[(y & 511) * N + (x & 511)];
export function pixels(data, w, h, wrap = THREE.ClampToEdgeWrapping) { const t = new THREE.DataTexture(data, w, h, THREE.RGBAFormat); t.magFilter = t.minFilter = THREE.NearestFilter; t.wrapS = t.wrapT = wrap; t.generateMipmaps = false; t.needsUpdate = true; return t; }
export function crisp(t, wrap) { t.colorSpace = THREE.NoColorSpace; t.magFilter = t.minFilter = THREE.NearestFilter; t.generateMipmaps = false; if (wrap) t.wrapS = t.wrapT = wrap; t.needsUpdate = true; return t; }
/** The raw picture behind a canvas, an image or a canvas texture. */
export function readPixels(src) { const im = src.image || src; if (im.data && !im.getContext) return { data: im.data, w: im.width, h: im.height }; let c = im; if (!c.getContext) { c = document.createElement('canvas'); c.width = im.width; c.height = im.height; c.getContext('2d').drawImage(im, 0, 0); } return { data: c.getContext('2d').getImageData(0, 0, c.width, c.height).data, w: c.width, h: c.height }; }

/** Values every material reads. One object, changed in place, so nothing is copied per frame. */
export const makeShared = () => ({
  time: { value: 0 }, beat: { value: 0 }, sun: { value: new THREE.Vector3(-.62, .7, .35).normalize() }, shadowMap: { value: null }, shadowMatrix: { value: new THREE.Matrix4() }, shadowOn: { value: 1 }, wind: { value: 1 },
  walkers: { value: Array.from({ length: 16 }, () => new THREE.Vector4(0, 0, 0, -99)) }, stirs: { value: Array.from({ length: 6 }, () => new THREE.Vector4(0, 0, -99, 0)) }, nightGlow: { value: 0 }, clear: { value: Array.from({ length: 6 }, () => new THREE.Vector4(0, 0, 0, 0)) }, clearWide: { value: new Float32Array(6) },
  fine: { value: 2 }, worldDepth: { value: null }, worldShape: { value: null }, // for the figures: how many of their pixels go into one of the world's, and what the world has drawn
});
export const HEAD = `precision highp float; precision highp int; precision highp sampler2D;`;
export const VERT = HEAD + `
uniform mat4 projectionMatrix, viewMatrix, modelMatrix; uniform float time, beat, wind; uniform vec3 sun;
float h1(vec2 p){ p=fract(p*vec2(.1031,.1030)); p+=dot(p,p.yx+33.33); return fract((p.x+p.y)*p.x); }
// Gusts that travel over the land from the west. -1..1, changing in steps so leaves move like drawn frames.
float gust(vec2 p){ float t=beat; float g=sin(p.x*.55+p.y*.23-t*1.7)*.6+sin(p.x*1.7-p.y*.9-t*3.1)*.4; float big=.35+.65*smoothstep(-.2,.9,sin(p.x*.11+p.y*.07-t*.45)); return g*big*wind; }
`;
/** What a material writes: colour with glow, and direction with kind. */
export const FRAG = HEAD + `
layout(location=0) out vec4 oColour; layout(location=1) out vec4 oShape;
void solid(vec3 c, float glow, vec3 n){ oColour=vec4(c,glow); oShape=vec4(n*.5+.5,1./8.); }
void flatly(vec3 c, float glow, float lit, float kind){ oColour=vec4(c,glow); oShape=vec4(lit,0.,0.,kind/8.); }
`;
export const SHADOW_FRAG = HEAD + `out vec4 o;`;
/** Is a place in the sun? 1 or 0, for shaders that ask in the corner of a card. */
export const LIT = `
uniform sampler2D shadowMap; uniform mat4 shadowMatrix; uniform float shadowOn;
float litAt(vec3 p){ if(shadowOn<.5) return 1.; vec4 q=shadowMatrix*vec4(p,1.); vec3 s=q.xyz*.5+.5; if(s.x<0.||s.y<0.||s.x>1.||s.y>1.||s.z>1.) return 1.; return textureLod(shadowMap,s.xy,0.).r+.0012<s.z?0.:1.; }
`;
export function material(shared, { vert, frag, uniforms = {}, ...rest }) { return new THREE.RawShaderMaterial({ glslVersion: THREE.GLSL3, vertexShader: vert, fragmentShader: frag, uniforms: { ...shared, ...uniforms }, ...rest }); }
