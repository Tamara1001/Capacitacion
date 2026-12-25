"""Locución de la versión Tera con el Qwen3-TTS local (el de AItuber, sólo lectura).
Diseña una voz sintética con una frase corta y con esa muestra lee cada frase por separado; Whisper comprueba que diga lo pedido.
Uso: D:/Archivos/AItuber/.venv/Scripts/python locucion.py   -> tomas/voz/<n>.wav y tomas/voz/frases.json"""
import os, sys, json, re, time, difflib, unicodedata, subprocess
os.environ.update(HF_HOME='D:/Archivos/AItuber/.cache/hf', HF_HUB_OFFLINE='1', TRANSFORMERS_OFFLINE='1')
import numpy as np, soundfile as sf
sys.stdout.reconfigure(encoding='utf-8')
AQUI = os.path.dirname(os.path.abspath(__file__)); V = AQUI + '/tomas/voz/'; os.makedirs(V, exist_ok=True)
plan = json.load(open(AQUI + '/plan-tera.json', encoding='utf-8'))
F = [(e['id'], f.strip()) for e in plan['escenas'] if e.get('locucion')
     for f in ([e['locucion']] if e['id'] != 'arma' else re.findall(r'[^.?]+[.?]', e['locucion']))]
VOZ = ("Voz femenina. Mujer argentina de unos 32 años, voz de mujer clara, cálida y cercana, tono medio agudo, amable y segura. "
       "Hablante nativa de español rioplatense de Buenos Aires, Argentina, acento porteño natural, usa el voseo. "
       "Locutora de video institucional, dicción impecable, ritmo tranquilo, sin exagerar.")
MUESTRA = 'Antes de abrir una bomba, hay que estar seguro. Se corta la corriente, se pone el candado y se comprueba que no quede energía.'
INTENTOS = 3
norm = lambda s: re.sub(r'[^a-z0-9]', '', unicodedata.normalize('NFD', s.lower()).encode('ascii', 'ignore').decode())

def modelo(n):
    import torch
    from qwen_tts import Qwen3TTSModel
    return torch, Qwen3TTSModel.from_pretrained('Qwen/Qwen3-TTS-12Hz-' + n, device_map='cuda:0', dtype=torch.bfloat16, attn_implementation='sdpa')

if '--muestra' in sys.argv:
    torch, m = modelo('1.7B-VoiceDesign'); torch.manual_seed(11); t = time.time()
    w, sr = m.generate_voice_design(text=MUESTRA, language='Spanish', instruct=VOZ, max_new_tokens=220)
    sf.write(V + 'muestra.wav', w[0], sr); print(f'muestra {len(w[0]) / sr:.1f}s en {time.time() - t:.0f}s', flush=True); sys.exit()
if '--frases' in sys.argv:
    torch, m = modelo('1.7B-Base'); p = m.create_voice_clone_prompt(ref_audio=V + 'muestra.wav', ref_text=MUESTRA); t = time.time()
    for n in range(INTENTOS):
        torch.manual_seed(100 + n)
        for i in range(0, len(F), 6):
            T = [f for _, f in F[i:i + 6]]
            w, sr = m.generate_voice_clone(text=T, language=['Spanish'] * len(T), voice_clone_prompt=p, max_new_tokens=90)
            for j, x in enumerate(w): sf.write(f'{V}{i + j:02d}_{n}.wav', x, sr)
        print(f'vuelta {n + 1} a los {time.time() - t:.0f}s', flush=True)
    sys.exit()

# Cada modelo en su proceso: al terminar, la placa de video queda libre
if not os.path.exists(V + 'muestra.wav'): subprocess.run([sys.executable, os.path.abspath(__file__), '--muestra'], check=True)
if '--elegir' not in sys.argv: subprocess.run([sys.executable, os.path.abspath(__file__), '--frases'], check=True)
print('placa libre', flush=True)

from faster_whisper import WhisperModel
W = WhisperModel('small', device='cpu', compute_type='int8'); sal = []
for k, (id, f) in enumerate(F):
    op = []
    for n in range(INTENTOS):
        x, sr = sf.read(f'{V}{k:02d}_{n}.wav'); oye = ' '.join(q.text.strip() for q in W.transcribe(f'{V}{k:02d}_{n}.wav', language='es')[0])
        op.append((round(difflib.SequenceMatcher(None, norm(oye), norm(f), autojunk=False).ratio(), 2), -len(x), n, x, oye))
    par, _, n, x, oye = max(op, key=lambda o: o[:2])   # la que mejor se entiende y, a igualdad, la más corta
    v = int(sr * .04); a = np.convolve(np.abs(x), np.ones(v) / v, 'same'); h = np.where(a > a.max() * .04)[0]
    x = x[max(0, h[0] - int(sr * .04)):h[-1] + int(sr * .1)].copy(); c = int(sr * .02); x[:c] *= np.linspace(0, 1, c); x[-c:] *= np.linspace(1, 0, c)
    x *= .11 / np.sqrt((x[np.abs(x) > .01] ** 2).mean())   # todas las frases al mismo volumen
    sf.write(f'{V}{k:02d}.wav', np.clip(x, -.98, .98), sr)
    sal.append({'escena': id, 'texto': f, 'archivo': f'tomas/voz/{k:02d}.wav', 'dur': round(len(x) / sr, 2)}); print(k, id, sal[-1]['dur'], par, f, '' if par > .93 else f'   OYE: {oye}')
json.dump(sal, open(V + 'frases.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
