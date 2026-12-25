// La misma práctica en realidad virtual: una persona con visor y, a su alrededor, la máquina que aparece en color.
import { T, V, e, luz, persona, huesos, sentar, reposo, apunta, gira, mano, armable, vestir, traer, lim, paso, sale, mix, mirar, dibujar, VIOLETA } from './comun.js';
luz({ sol: [2.5, 6, 5], radio: 3.6, niebla: [9, 22] });
const a = armable(), bomba = new T.Group(); e.add(bomba); bomba.position.set(.75, 0, -.15);
const pon = async (n, x, y, z) => { const o = await traer(n), g = new T.Group(); g.add(vestir(o, a)); g.position.set(x, y, z); bomba.add(g); return g; };
await pon('SM_PumpSkid', 0, 0, 0); await pon('SM_PumpCasing', -.4, .6, 0); const acople = await pon('SM_Coupling', .22, .6, 0);
const tubo = (r, h, x, y, z, tono) => { const m = new T.Mesh(new T.CylinderGeometry(r, r, h, 40)); m.userData.tono = tono; m.position.set(x, y, z); bomba.add(vestir(m, a)); return m; };
tubo(.082, 1.5, -.4, 1.83, 0, '#4d9a62'); tubo(.14, .045, -.4, 1.1, 0, '#4d9a62'); tubo(.012, .12, -.4, 1.5, .13, '#b4bac0').rotation.x = Math.PI / 2;
await pon('SM_Gauge', -.4, 1.5, .24); const aguja = await pon('SM_GaugeNeedle', -.4, 1.5, .262);
// Persona con visor y mandos
const h = await persona('Casual2', '#c9c3b8'); h.position.set(-1.12, 0, .3); h.rotation.y = 1.3; e.add(h); const H = huesos(h);
const plastico = new T.MeshStandardMaterial({ color: '#33363d', roughness: .45 }), claro = new T.MeshStandardMaterial({ color: '#f1efea', roughness: .5 }), pieza = (g, m, x, y, z) => { const o = new T.Mesh(g, m); o.position.set(x, y, z); o.castShadow = true; return o; };
const redonda = (w, alto, f, r) => { const s = new T.Shape(), x = w / 2, y = alto / 2; s.moveTo(-x + r, -y).lineTo(x - r, -y).quadraticCurveTo(x, -y, x, -y + r).lineTo(x, y - r).quadraticCurveTo(x, y, x - r, y).lineTo(-x + r, y).quadraticCurveTo(-x, y, -x, y - r).lineTo(-x, -y + r).quadraticCurveTo(-x, -y, -x + r, -y); return new T.ExtrudeGeometry(s, { depth: f, bevelEnabled: true, bevelSize: .008, bevelThickness: .008, bevelSegments: 4, curveSegments: 10 }); };
const visor = new T.Group(); visor.add(pieza(redonda(.165, .088, .062, .03), claro, 0, 0, 0), pieza(redonda(.145, .066, .006, .024), plastico, 0, 0, .066));
const cinta = pieza(new T.TorusGeometry(.1, .011, 10, 48), plastico, 0, .004, -.062); cinta.rotation.x = Math.PI / 2; cinta.scale.set(.86, 1.06, 1.7); visor.add(cinta); visor.matrixAutoUpdate = false; e.add(visor);
reposo(h); h.updateMatrixWorld(true); const OJOS = [0, 1.662, .212], enCabeza = H.Head.matrixWorld.clone().invert().multiply(h.matrixWorld.clone().multiply(new T.Matrix4().makeTranslation(...OJOS)));
const mando = () => { const g = new T.Group(), m = pieza(new T.CapsuleGeometry(.017, .085, 6, 16), claro, 0, 0, 0), aro = pieza(new T.TorusGeometry(.04, .006, 10, 32), plastico, 0, .062, .016); m.rotation.x = -.25; aro.rotation.x = 1.1; g.add(m, aro); g.matrixAutoUpdate = false; e.add(g); return g; }; const mandos = { L: mando(), R: mando() };
const m4 = new T.Matrix4(), pos = (n) => H[n].getWorldPosition(new T.Vector3());
// Cierra la mano sobre el mando: los dedos doblan alrededor de la línea de los nudillos.
const agarrar = (s, k) => { h.updateMatrixWorld(true); const w = pos('Wrist' + s), f = pos('Middle2' + s).sub(w).normalize(), n = pos('Pinky2' + s).sub(pos('Index2' + s)).normalize(); f.addScaledVector(n, -f.dot(n)).normalize(); const palma = new T.Vector3().crossVectors(n, f).multiplyScalar(k), local = n.clone().applyQuaternion(h.quaternion.clone().invert()).toArray();
  for (const d of ['Index', 'Middle', 'Ring', 'Pinky']) for (const [i, x] of [[2, 1.1], [3, 1.3], [4, .5]]) if (H[d + i + s]) gira(h, d + i + s, k * x * (d === 'Index' && i > 2 ? .7 : 1), local);
  const y = n.clone().negate(), x = new T.Vector3().crossVectors(y, f); m4.makeBasis(x, y, f).setPosition(w.addScaledVector(f, .088).addScaledVector(palma, .026)); mandos[s].matrix.copy(m4); };
const aro = new T.Mesh(new T.RingGeometry(.985, 1, 96), new T.MeshBasicMaterial({ color: VIOLETA, transparent: true, fog: false })); aro.rotation.x = -Math.PI / 2; aro.position.set(-.3, .004, .1); e.add(aro);
window.seek = (t) => { const sube = paso(.1, .95, t), arma = paso(.75, 2.5, t), agarra = paso(2.6, 3.5, t);
  reposo(h); gira(h, 'Abdomen', .05 + agarra * .06 + Math.sin(t * 1.5) * .008); gira(h, 'Neck', mix(.16, .02, sube) + agarra * .12); gira(h, 'Head', mix(-.1, .22, paso(1, 2.4, t)) - agarra * .2, [0, 1, 0]);
  mano(h, 'L', .19, mix(.92, 1.12, sube), mix(.2, .36, sube), .2); mano(h, 'R', mix(-.2, -.12, agarra), mix(.92, 1.16, sube) + agarra * .08 + Math.sin(t * 2) * .006, mix(.2, .35, sube) + agarra * .1, .2);
  agarrar('L', 1); agarrar('R', -1); h.updateMatrixWorld(true);
  visor.matrix.multiplyMatrices(H.Head.matrixWorld, enCabeza);
  a.u.uTope.value = arma * 2.75 - .02; bomba.visible = arma > 0; acople.rotation.x = Math.max(0, t - 2.6) ** 2 * 3; aguja.rotation.z = -mix(-2.3, .5, sale((t - 2.7) / 1.4)); const o = sale((t - .7) / 1.5); aro.scale.setScalar(Math.max(.001, o * 2.3)); aro.material.opacity = .9 * (1 - paso(1.6, 3, t) * .55);
  const k = paso(0, 5.2, t); V ? mirar(mix(-.9, -.1, k), mix(1.55, 1.75, k), mix(5, 6.4, k), mix(-.75, -.32, k), 1.05, 0) : mirar(mix(-.75, .5, k), mix(1.5, 1.7, k), mix(3.1, 4.3, k), mix(-.55, .05, k), mix(1.2, 1.02, k), 0); dibujar(); }; window.listo = true;
