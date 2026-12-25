// node hacer.mjs [pieza,pieza] : arma en Trailer/salida/itchio las imágenes para la página de itch.io.
// Las fotos salen de la toma E_Itch (Trailer/TomasUnity.cs.txt), en Trailer/tomas/itch.
import http from 'node:http'; import fs from 'node:fs'; import path from 'node:path'; import os from 'node:os'; import { execFileSync } from 'node:child_process'; import { createRequire } from 'node:module';
const { chromium } = createRequire(path.join(os.homedir(), '.claude/skills/trailers/motor/x.js'))('playwright-core');
const R = path.resolve(import.meta.dirname, '../..'), SAL = path.join(R, 'Trailer/salida/itchio'); fs.mkdirSync(SAL, { recursive: true });
const TIPO = { html: 'text/html', jpg: 'image/jpeg', ttf: 'font/ttf' };
const s = http.createServer((q, r) => fs.readFile(path.join(R, decodeURIComponent(q.url.split('?')[0])), (e, b) => e ? r.writeHead(404).end() : r.writeHead(200, { 'content-type': TIPO[q.url.split('.').pop()] ?? 'application/octet-stream' }).end(b)));
await new Promise((k) => s.listen(0, '127.0.0.1', k));
const PIEZAS = { isotipo: 'icono-512.png', logo: 'logo-claro.png', 'logo-oscuro': 'logo-oscuro.png', banner: 'banner.jpg', fondo: 'fondo-pagina.jpg', embed: 'fondo-embed.jpg', social: 'compartir.jpg', marco: '_marco.png' };
const pide = process.argv[2]?.split(',') ?? Object.keys(PIEZAS);
const b = await chromium.launch({ channel: 'chrome', headless: true, args: ['--force-color-profile=srgb'] }), p = await b.newPage({ viewport: { width: 2600, height: 1500 } });
p.on('requestfailed', (q) => console.log('falta', q.url())); p.on('response', (q) => q.status() >= 400 && !q.url().endsWith('ico') && console.log(q.status(), q.url())); p.on('pageerror', (e) => console.log('ERROR', e.message));
await p.goto(`http://127.0.0.1:${s.address().port}/Trailer/itchio/piezas.html`); await p.waitForFunction('window.listo');
for (const id of pide.filter((x) => PIEZAS[x])) {
  await p.evaluate((id) => document.querySelectorAll('.p').forEach((x) => x.classList.toggle('ver', x.id === id)), id); await p.evaluate(() => Promise.all([...document.querySelectorAll('.ver .foto')].map((x) => { const i = new Image(); i.src = getComputedStyle(x).backgroundImage.slice(5, -2); return i.decode().catch(() => 0); }))); await p.waitForTimeout(150);
  const f = path.join(SAL, PIEZAS[id]), jpg = f.endsWith('jpg'); await p.locator('#' + id).screenshot({ path: f, omitBackground: !jpg, ...(jpg ? { type: 'jpeg', quality: 90 } : {}) }); console.log(PIEZAS[id], Math.round(fs.statSync(f).size / 1024) + ' KB');
}
await b.close(); s.close();
// Portada animada: el tablero corrido a la izquierda, el logo quieto a la derecha y una pausa al final. itch.io acepta hasta 3 MB.
const ff = (...a) => execFileSync('ffmpeg', ['-v', 'error', '-y', ...a], { cwd: SAL }), kb = (f) => console.log(f, Math.round(fs.statSync(path.join(SAL, f)).size / 1024) + ' KB');
if (pide.includes('marco')) {
  const base = '[0]pad=1580:1000:0:0:0x1f242a,crop=1260:1000:320:0[f];[f][1]overlay,scale=630:500:flags=lanczos';
  ff('-framerate', '15', '-i', '../../tomas/itch/gif_%03d.jpg', '-i', '_marco.png', '-filter_complex', base + ',tpad=stop_mode=clone:stop_duration=1.4,split[a][b];[a]palettegen=max_colors=160:stats_mode=full[p];[b][p]paletteuse=dither=bayer:bayer_scale=4:diff_mode=rectangle', '-loop', '0', 'portada.gif');
  ff('-i', '../../tomas/itch/gif_055.jpg', '-i', '_marco.png', '-filter_complex', base, '-frames:v', '1', 'portada-quieta.png'); fs.unlinkSync(path.join(SAL, '_marco.png')); kb('portada.gif'); kb('portada-quieta.png');
}
if (pide.includes('isotipo')) { for (const n of [32, 180]) ff('-i', 'icono-512.png', '-vf', `scale=${n}:${n}:flags=lanczos`, `favicon-${n}.png`); kb('favicon-32.png'); }
// Capturas de la página, en el orden en que conviene subirlas.
if (!process.argv[2] || pide.includes('capturas')) {
  const T = '../../tomas/', q = ['-frames:v', '1', '-vf', 'scale=1920:1080:flags=lanczos', '-q:v', '2'];
  [['candado-y-etiqueta', 'itch/candado.jpg'], ['sala-de-bombas', 'itch/ui_sala.jpg'], ['liberar-la-presion', 'itch/ui_purga.jpg'], ['registro-de-bloqueo', 'itch/ui_tablet.jpg'], ['reporte-final', 'final/reporte.mp4']]
    .forEach(([n, f], i) => { const o = `captura-${i + 1}-${n}.jpg`; ff(...(f.endsWith('mp4') ? ['-sseof', '-0.6'] : []), '-i', T + f, ...q, o); kb(o); });
}
