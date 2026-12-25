// Mundo de maqueta gris para las escenas 3D del video de Tera: mismo piso y mismo gris que las tomas de Unity. Todo se calcula a partir de t.
import * as T from 'three'; import { FBXLoader } from 'three/addons/loaders/FBXLoader.js'; import { clone } from 'three/addons/utils/SkeletonUtils.js';
export { T }; const Q = new URLSearchParams(location.search); export const W = +(Q.get('w') ?? 1920), H = +(Q.get('h') ?? 1080), V = H > W;
export const PISO = '#dcd7ce', GRIS = '#dfdbd3', VIOLETA = '#5b51a3';
export const lim = (x, a = 0, b = 1) => Math.min(b, Math.max(a, x)), paso = (a, b, t) => { const x = lim((t - a) / (b - a)); return x * x * (3 - 2 * x); }, sale = (x) => 1 - (1 - lim(x)) ** 3, mix = (a, b, x) => a + (b - a) * x;
document.head.insertAdjacentHTML('beforeend', `<style>html,body{margin:0;overflow:hidden;background:${PISO}}canvas{display:block}</style>`);
export const r = new T.WebGLRenderer({ antialias: true, preserveDrawingBuffer: true }); r.setPixelRatio(devicePixelRatio); r.setSize(W, H); document.body.append(r.domElement); r.shadowMap.enabled = true; r.shadowMap.type = T.PCFSoftShadowMap; r.toneMapping = T.NoToneMapping;
export const e = new T.Scene(); e.background = new T.Color(PISO); export const cam = new T.PerspectiveCamera(V ? 42 : 32, W / H, .05, 200);
export function luz({ sol = [6, 11, 7], radio = 9, niebla = [22, 46] } = {}) {
  e.fog = new T.Fog(PISO, ...niebla); e.add(new T.HemisphereLight('#ffffff', '#c4bcaf', 2.1)); const s = new T.DirectionalLight('#fff6e8', 1.75); s.position.set(...sol); s.castShadow = true; s.shadow.mapSize.set(4096, 4096); s.shadow.radius = 5; s.shadow.bias = -.0004; s.shadow.normalBias = .02 * radio / 9;
  Object.assign(s.shadow.camera, { left: -radio, right: radio, top: radio, bottom: -radio, near: .1, far: radio * 5 }); e.add(s, s.target);
  const p = new T.Mesh(new T.PlaneGeometry(200, 200), new T.MeshBasicMaterial({ color: PISO })); p.rotation.x = -Math.PI / 2; e.add(p); // piso sin luz propia: el color queda igual al fondo; la sombra va aparte
  const q = new T.Mesh(new T.PlaneGeometry(200, 200), new T.ShadowMaterial({ opacity: .2 })); q.rotation.x = -Math.PI / 2; q.position.y = .001; q.receiveShadow = true; e.add(q); return s;
}
// Gris de maqueta que se pinta de abajo hacia arriba con los colores del modelo: k 0 = gris, 1 = pintado.
export function barro(conColor, color = GRIS) {
  const m = new T.MeshStandardMaterial({ color: '#ffffff', roughness: .82, vertexColors: conColor }), u = m.userData.u = { uK: { value: 0 }, uAlto: { value: 3 }, uGris: { value: new T.Color(color) } };
  m.onBeforeCompile = (s) => { Object.assign(s.uniforms, u); s.vertexShader = s.vertexShader.replace('#include <common>', '#include <common>\nvarying float vAlto;').replace('#include <project_vertex>', '#include <project_vertex>\nvAlto=(modelMatrix*vec4(transformed,1.)).y;');
    s.fragmentShader = s.fragmentShader.replace('#include <common>', '#include <common>\nvarying float vAlto;uniform float uK,uAlto;uniform vec3 uGris;').replace('#include <color_fragment>', conColor ? 'float kk=smoothstep(0.,.16,uK*1.16-vAlto/uAlto);vec3 cc=vColor.rgb;cc=mix(vec3(dot(cc,vec3(.3,.59,.11))),cc,.82);diffuseColor.rgb=mix(uGris,cc,kk);' : 'diffuseColor.rgb=uGris;'); }; return m;
}
const carga = new FBXLoader(), hechos = {}; const pedir = (n) => hechos[n] ??= carga.loadAsync('modelos/' + n + '.fbx');
export async function modelo(n, alto = 3) { const o = clone(await pedir(n)); let m; o.traverse((x) => { if (x.isLight) x.visible = false; if (x.isMesh) { x.castShadow = x.receiveShadow = true; x.frustumCulled = false; m ??= barro(!!x.geometry.attributes.color); x.material = m; } }); const g = new T.Group(); g.add(o); g.pintar = (k) => { m.userData.u.uK.value = k; }; m.userData.u.uAlto.value = alto; return g; }
// El modelo trae cuatro vestuarios encimados (Worker, Casual, Casual2, Suit) y caras de repuesto: se deja uno solo.
export async function persona(tipo = 'Worker', color = '#bdb7ad') { const f = await pedir('CH_Operator'), o = clone(f), m = barro(false, color); o.traverse((x) => { if (x.isMesh) { x.visible = x.name.startsWith(tipo + '_') && !/Face[BC]$/.test(x.name); x.castShadow = x.receiveShadow = true; x.frustumCulled = false; x.material = m; } }); const g = new T.Group(), x = new T.AnimationMixer(o); g.add(o); const acc = f.animations.map((a) => { const c = x.clipAction(a); c.play(); c.weight = 0; return c; }); g.pose = (i, t) => { acc.forEach((c, j) => { c.weight = +(i === j); c.time = 0; }); x.setTime(((t % acc[i].getClip().duration) + 9) % acc[i].getClip().duration); }; return g; }
export const caja = (w, h, d, color = GRIS) => { const m = new T.Mesh(new T.BoxGeometry(w, h, d), new T.MeshStandardMaterial({ color, roughness: .82 })); m.castShadow = m.receiveShadow = true; return m; };
export function mirar(x, y, z, a, b, c) { cam.position.set(x, y, z); cam.lookAt(a, b, c); }
export const dibujar = () => { r.render(e, cam); r.getContext().finish(); };
// Sienta a la persona con las manos en el teclado: gira huesos alrededor del eje lateral de la persona (frente = +Z).
const q1 = new T.Quaternion(), q2 = new T.Quaternion(), v1 = new T.Vector3();
export function sentar(g, mano = 0) { const h = {}; g.traverse((o) => { if (o.isBone) h[o.name] = o; }); const gira = (n, a, eje = [1, 0, 0]) => { const b = h[n]; if (!b) return console.error('sin hueso ' + n); g.updateMatrixWorld(true); b.parent.getWorldQuaternion(q1).invert(); v1.set(...eje).applyQuaternion(g.getWorldQuaternion(q2)).applyQuaternion(q1).normalize(); b.quaternion.premultiply(q2.setFromAxisAngle(v1, a)); };
  for (const s of ['L', 'R']) { gira('UpperLeg' + s, -1.45); gira('LowerLeg' + s, 1.45); gira('UpperArm' + s, -.62); gira('LowerArm' + s, -.85 + (s === 'R' ? mano : -mano) * .06); } gira('Neck', .1); g.children[0].position.y = -.43; }
