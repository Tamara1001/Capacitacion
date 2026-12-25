"""Borrador: arma una toma por escena con imágenes fijas y las pone en plan.json, con cámara suave y sonidos del simulador."""
import json, os, subprocess
A = '../Assets/_Project/Audio/'
S = lambda n: A + 'SFX/' + n
# escena: imágenes con el segundo en que entran, y sonidos (segundo, archivo, volumen)
E = {
 'chispa': ([('01a_palanca', 0), ('01b_chispa', 1.7), ('01a_palanca_off', 1.95)], [(1.6, S('SFX_SwitchLever_0.ogg'), .9), (1.7, S('SFX_Spark.wav'), 1)]),
 'reaccion': ([('02_operador', 0)], []),
 'titulo': ([('01a_palanca_off', 0), ('01b_chispa', .4), ('01a_palanca', .52), ('03_sala', 1)], [(0, 'fx:reversa', .6)]),
 'avisa': ([('04_dialogo', 0)], [(2.6, A + 'UI/UI_Click.ogg', .8)]),
 'detiene': ([('05_detenida', 0)], [(.5, S('SFX_Button.ogg'), .9)]),
 'bloquea': ([('01a_palanca', 0), ('06_candado', 1.6)], [(1.5, S('SFX_SwitchLever_1.ogg'), .9), (2.6, S('SFX_PadlockClose_0.ogg'), 1)]),
 'etiqueta': ([('07_etiqueta', 0)], [(.3, S('SFX_TagAttach_0.ogg'), .9)]),
 'mide': ([('08_mide', 0)], [(1.8, A + 'UI/UI_Confirm.ogg', .7)]),
 'purga': ([('09a_presion', 0), ('09b_purga', 1.2), ('09c_cero', 2.8)], [(1.2, S('SFX_WaterBleed.wav'), .8)]),
 'trabaja': ([('10a_trabajo', 0), ('10b_trabajo', 2.5)], [(2.5, S('SFX_PickUp_0.ogg'), .9)]),
 'reporte': ([('11_reporte', 0)], [(.2, A + 'UI/UI_Report.ogg', .8)]),
 'medida': ([('12a_gris', 0), ('12b_bomba', 2)], [(1.6, 'fx:aparece', .5)]),
}
C = {  # encuadres propios: dejan afuera los paneles que no importan
 'avisa': [(0, .5, .6, 1.5), (4.8, .5, .6, 1.58)],
 'mide': [(0, .66, .345, 1.46), (4.8, .66, .345, 1.52)],
 'reporte': [(0, .5, .5, 1), (1, .5, .5, 1), (2.2, .5, .4, 1.24), (5.2, .5, .4, 1.28)],
 'etiqueta': [(0, .5, .5, 1.05), (3.8, .5, .45, 1.35)],
}
p = json.load(open('plan.json', encoding='utf-8'))
os.makedirs('tomas/borrador', exist_ok=True)
for e in p['escenas']:
    if e['id'] not in E: continue
    fotos, son = E[e['id']]
    fin, cmd, f = e['dur'] + 1, ['ffmpeg', '-v', 'error', '-y'], ''
    for i, (n, t) in enumerate(fotos):
        d = (fotos[i + 1][1] if i + 1 < len(fotos) else fin) - t
        cmd += ['-loop', '1', '-framerate', '30', '-t', f'{d:.3f}', '-i', f'fotos/{n}.png']
        f += f'[{i}:v]'
    out = f"tomas/borrador/{e['id']}.mp4"
    subprocess.run(cmd + ['-filter_complex', f'{f}concat=n={len(fotos)}:v=1,format=yuv420p[v]', '-map', '[v]', '-crf', '14', out], check=True)
    e['fuente'] = {'tipo': 'video', 'archivo': out, 'desde': 0}
    e['camara'] = [{'t': 0, 'x': .5, 'y': .5, 'z': 1.02}, {'t': e['dur'], 'x': .5, 'y': .5, 'z': 1.1}]
    if e['id'] in C: e['camara'] = [dict(zip('txyz', k)) for k in C[e['id']]]
    e['sonidos'] = [{'t': t, 'fx': a[3:], 'vol': v} if a.startswith('fx:') else {'t': t, 'archivo': a, 'vol': v} for t, a, v in son]
json.dump(p, open('plan.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
