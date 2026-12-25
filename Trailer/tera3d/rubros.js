// Depósito, línea de producción y obra: las piezas caen, la principal se pinta y todo sube para dejar lugar a la siguiente. Ejemplos ilustrativos, no trabajos hechos.
import { T, V, e, cam, luz, modelo, persona, lim, paso, sale, mix, mirar, dibujar } from './comun.js';
luz({ radio: 10, niebla: [20, 44] }); export const D = 4.2; const G = [[], [], []];
const pon = async (i, n, x, z, giro = 0, t0 = 0, y = 0, extra = {}) => { const g = n === 'persona' ? await persona() : await modelo(n, extra.alto); g.position.set(x, y, z); g.rotation.y = giro * Math.PI / 180; e.add(g); G[i].push({ g, y, t0, x, z, ...extra }); return g; };
const P = { mueve: null };
// Depósito
await pon(0, 'estanteria', -1.6, -2.6, 0, 0); await pon(0, 'estanteria', 3.5, -2.6, 0, .08);
for (const [k, x] of [-3.2, -1.6, .1, 1.9, 3.6, 5].entries()) await pon(0, 'caja_stock_' + 'ab'[k % 2], x, -2.6, 0, .3 + k * .05, [1.06, 1.88, .32, 1.06, 1.88, .32][k] + .25);
await pon(0, 'pallet_cajas', -4.3, .2, 8, .35); await pon(0, 'cono_transito', -2.6, 2.1, 0, .5); await pon(0, 'cono_transito', -1.6, 2.4, 0, .55);
await pon(0, 'autoelevador', .4, .5, -90, .2, 0, { pinta: [1.1, 2], alto: 2.4, anda: (t, o) => { o.g.position.x = mix(-1.3, .5, paso(.9, 3.9, t)); } });
await pon(0, 'pallet_cajas', 0, 0, 90, .2, .12, { anda: (t, o) => { o.g.position.x = mix(-1.3, .5, paso(.9, 3.9, t)) + 1.62; o.g.position.z = .5; } });
await pon(0, 'persona', 4.7, 1.7, -100, .45, 0, { pose: 0 });
// Línea de producción
await pon(1, 'cinta_larga', .4, .3, 0, 0); await pon(1, 'inyectora', -3, -2.1, 0, .15); await pon(1, 'prensa', 2.7, -2.4, 0, .25, 0, { pinta: [1.1, 2], alto: 3.2 });
for (let k = 0; k < 7; k++) await pon(1, 'caja_stock_' + 'ab'[k % 2], 0, .3, 0, .35 + k * .05, 1.12, { anda: (t, o) => { o.g.scale.setScalar(.62); o.g.position.x = -6 + k * 1.75 + t * .38; } });
await pon(1, 'persona', -1.6, 1.75, 180, .4, 0, { pose: 0 }); await pon(1, 'persona', 2.6, 1.75, 180, .5, 0, { pose: 0, fase: .8 });
// Obra
await pon(2, 'camion_grua', V ? -2.3 : -4.7, V ? -3.7 : -4.3, V ? 86 : 82, .05); await pon(2, 'pila_canos', 4.7, -2.3, -14, .3); await pon(2, 'retroexcavadora', 1.2, .5, 58, .2, 0, { pinta: [1.1, 2], alto: 3, anda: (t, o) => { const d = paso(.9, 4, t) * .8; o.g.position.x = o.x - .5 + d * .85; o.g.position.z = o.z - .3 + d * .53; } });
for (const [k, [x, z, a]] of [[-3.4, 2.5, 12], [-1.7, 2.85, 6], [0, 3, 0]].entries()) await pon(2, 'valla_obra', x, z, a, .4 + k * .07); await pon(2, 'cono_transito', -4.6, 1.5, 0, .55); await pon(2, 'cono_transito', 1.3, 3.2, 0, .6);
await pon(2, 'persona', 5.1, .6, -110, .5, 0, { pose: 0, fase: .4 });
document.head.insertAdjacentHTML('beforeend', '<style>@font-face{font-family:Bariol;src:url(../marca-tera/bariol.woff2)}</style>');
const nota = document.createElement('div'); nota.textContent = 'Ejemplos ilustrativos'; nota.style.cssText = `position:fixed;font-family:Bariol;color:#5f5a52;font-size:${Math.min(innerWidth, innerHeight) * (V ? .032 : .028)}px;` + (V ? 'left:0;right:0;text-align:center;top:13%' : 'right:4.5%;top:6%'); document.body.append(nota); await document.fonts.load('30px Bariol');
window.seek = (t) => { const i = lim(Math.floor(t / D), 0, 2), u = t - i * D;
  G.forEach((l, j) => l.forEach((o) => { const s = j === i ? u : j === i - 1 ? 9 : -1; o.g.visible = j === i; if (!o.g.visible) return; const fin = i < 2 ? paso(D - .34, D, u) ** 2 : 0; if (o.anda) o.anda(u, o); if (o.pose !== undefined) o.g.pose(o.pose, u + (o.fase ?? 0)); if (o.pinta) o.g.pintar(paso(...o.pinta, u));
    o.g.position.y = o.y + 9 * (1 - sale((u - o.t0 + .12) / .7)) + fin * 11; o.g.visible = u > o.t0 - .12;
    const da = fin < .12; if (o.da !== da) { o.da = da; o.g.traverse((m) => { if (m.isMesh) m.castShadow = da; }); } })); // al irse, la sombra no queda sola en el piso
  const a = mix(-.42, .3, t / (3 * D)) + (i - 1) * .06, d = (V ? 16.5 : [12.6, 12.6, 14][i]) - u * .22, foco = V ? [.6, .8, -.2] : [.1, 1.05, -.4]; mirar(foco[0] + Math.sin(a) * d, V ? 7.4 : 5.4, foco[2] + Math.cos(a) * d, ...foco); dibujar(); };
window.listo = true;
