// node sin_voz.mjs : arma las versiones de Tera sin locución. La imagen no cambia: rehace la mezcla (música y efectos) y la une al video ya renderizado.
import { spawnSync } from 'node:child_process'; import fs from 'node:fs'; import os from 'node:os'; import path from 'node:path'; import { pathToFileURL } from 'node:url';
const M = path.join(os.homedir(), '.claude/skills/trailers/motor'), { cargar } = await import(pathToFileURL(path.join(M, 'plan.mjs'))), S = path.join(import.meta.dirname, 'salida');
const correr = (c, a) => { const r = spawnSync(c, a, { stdio: 'inherit' }); if (r.status !== 0) throw new Error(`${c} terminó con ${r.status}`); };
for (const [plan, fo, nom] of [['plan-tera', 'h', 'horizontal'], ['plan-tera', 'v', 'vertical'], ['plan-tera-corto', 'corto-v', 'corto']]) {
  const L = cargar(path.join(import.meta.dirname, plan + '.json'), fo), lin = path.join(S, `sin-voz-${nom}.json`), wav = path.join(S, `sin-voz-${nom}.wav`);
  fs.writeFileSync(lin, JSON.stringify({ ...L.audio, voz: [] })); correr('python', [path.join(M, 'audio.py'), 'mezclar', lin, wav]);
  correr('ffmpeg', ['-v', 'error', '-y', '-i', path.join(S, `${plan}-${fo}.mp4`), '-i', wav, '-map', '0:v', '-map', '1:a', '-c:v', 'copy', '-c:a', 'aac', '-b:a', '256k', '-t', String(L.dur), '-movflags', '+faststart', path.join(S, `Tera-Simulador-LOTO-${nom}-sin-voz.mp4`)]);
}
