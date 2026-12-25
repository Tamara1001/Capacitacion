"""Arma los dos videos con las tomas finales: plan.json (general) y plan-tera.json (Tera, con la estructura de «La obra responde»).
Uso: python armar.py"""
import json, os, subprocess
T, SON = 'tomas/final/', 'tomas/sonidos/'
A = '../Assets/_Project/Audio/'
sfx = lambda n: A + 'SFX/' + n
ui = lambda n: A + 'UI/' + n
os.makedirs(SON, exist_ok=True)

def ff(*a): subprocess.run(['ffmpeg', '-v', 'error', '-y', *a], check=True)
def nuevo(sal, *ent): return not os.path.exists(sal) or any(os.path.getmtime(e) > os.path.getmtime(sal) for e in ent)

# Zumbido del motor que se apaga al cortar, y agua que dura lo que se ve
HUM = A + 'Ambience/AMB_MotorHum.wav'
def zumbido(n, corte):
    s = f'{SON}{n}.wav'
    if nuevo(s, HUM): ff('-stream_loop', '-1', '-i', HUM, '-t', str(corte + .9), '-af', f'afade=t=in:d=0.15,afade=t=out:st={corte}:d=0.9', s)
    return s
def agua(seg):
    s = SON + 'agua.wav'
    if nuevo(s, sfx('SFX_WaterBleed.wav')): ff('-stream_loop', '-1', '-i', sfx('SFX_WaterBleed.wav'), '-t', str(seg), '-af', f'afade=t=in:d=0.1,afade=t=out:st={seg - 1.2}:d=1.2', s)
    return s
# Título: la chispa marcha atrás y corte a la sala
def titulo(v=''):
    s, c, r = f'{T}titulo{v}.mp4', f'{T}chispa{v}.mp4', f'{T}sala{v}.mp4'
    if nuevo(s, c, r): ff('-ss', '0.4', '-t', '2.4', '-i', c, '-i', r, '-filter_complex', '[0:v]reverse,setpts=(PTS-STARTPTS)/2.4,fps=30[a];[1:v]setpts=PTS-STARTPTS[b];[a][b]concat=n=2:v=1[v]', '-map', '[v]', '-crf', '12', s)
titulo(); titulo('V')

def toma(n, desde=0): return {'tipo': 'video', 'archivo': f'{T}{n}.mp4', 'desde': desde}
def esc(id, n, dur, desde=0, texto=None, t=.5, hasta=None, pos='abajo-izq', num=None, son=(), voz=None, corto=None, entra='corte', que='', ver=None, estilo=None, posv='abajo', cam=None):
    """ver: encuadre vertical para las tomas con interfaz, que sólo existen apaisadas."""
    e = {'id': id, 'que': que, 'dur': dur, 'entra': entra, 'fuente': toma(n, desde), 'cursor': False}
    if voz: e['locucion'] = voz
    textos = []
    for x in ([texto] if isinstance(texto, str) else texto or []):
        x = {'t': t, 'texto': x, 'pos': pos} if isinstance(x, str) else {'pos': pos, **x}
        x.setdefault('dur', round((hasta or dur - .3) - x['t'], 2))
        if num: x['num'] = num
        if estilo: x['estilo'] = estilo
        textos.append(x)
    if textos: e['textos'] = textos
    if cam: e['camara'] = cam
    V = {'encuadre': ver} if ver else {'fuente': toma(n + 'V', desde)}
    if ver and cam: V['camara'] = None
    if textos: V['textos'] = [{**x, 'pos': posv} for x in textos]
    e['vertical'] = V
    if son: e['sonidos'] = [{'t': round(a, 2), 'fx': b[3:], 'vol': v} if b.startswith('fx:') else {'t': round(a, 2), 'archivo': b, 'vol': v} for a, b, v in son]
    if corto: e['corto'] = corto
    return e

LEVA, LEVA2, CANDADO, ETIQ = sfx('SFX_SwitchLever_0.ogg'), sfx('SFX_SwitchLever_1.ogg'), sfx('SFX_PadlockClose_0.ogg'), sfx('SFX_TagAttach_0.ogg')

CORTO = {'chispa': 4.4, 'reaccion': 3.8, 'titulo': 3.6, 'bloquea': 4.8, 'purga': 5.6, 'reporte': 4.4, 'cierre': 4}

def general():
    E = [
     esc('chispa', 'chispa', 5, .2, 'Cortó sin *parar la bomba*', 2.1, que='La bomba en marcha: baja la palanca y salta una chispa', voz='Cortó la corriente con la bomba en marcha.', corto=True,
         son=[(0, zumbido('motor_a', 1.4), .55), (1.4, LEVA, .9), (1.42, sfx('SFX_Spark.wav'), 1)]),
     esc('reaccion', 'reaccion', 4.8, .3, 'Acá el error *se explica*', 1.5, pos='abajo-izq', que='El operador avisa en su globo: «¡Eso hizo chispa! Primero parala con STOP»', voz='En una planta, ese error lastima. Acá, se explica.', corto=True),
     esc('titulo', 'titulo', 5, 0, 'Simulador LOTO', 1.5, pos='centro', posv='centro', estilo='gigante', que='La chispa vuelve atrás y se ve la sala entera', voz='Simulador de bloqueo y etiquetado.', corto={'dur': 3.6}, son=[(0, 'fx:reversa', .6)]),
     esc('avisa', 'avisa', 5.2, .3, 'Primero, *avisar*', .9, num=1, pos='abajo', que='Elige qué decirle al operador entre tres mensajes', voz='Primero, avisar.', ver={'x': .505, 'y': .6, 'z': 1, 'alto': .9}, cam=[{'t': 0, 'x': .5, 'y': .6, 'z': 1.45}, {'t': 5.2, 'x': .5, 'y': .6, 'z': 1.52}],
         son=[(.2, ui('UI_Open.ogg'), .6), (3.9, ui('UI_Click.ogg'), .8)]),
     esc('detiene', 'detiene', 4.6, .4, 'Detener la *bomba*', .5, num=2, que='Aprieta STOP en la botonera y la bomba se frena', voz='Detener la bomba.', son=[(0, zumbido('motor_b', 1.2), .55), (1.2, sfx('SFX_Button.ogg'), 1)]),
     esc('bloquea', 'bloquea', 5.2, .5, 'Cortar y *bloquear*', .5, num=3, que='Baja la palanca, sin chispa, y cierra el candado', voz='Cortar y bloquear.', corto=True,
         son=[(.7, LEVA2, .9), (2.2, CANDADO, 1), (3.5, ETIQ, .9)]),
     esc('etiqueta', 'etiqueta', 3.8, .3, 'La llave la tiene *quien trabaja*', .6, que='La etiqueta de cerca: PELIGRO, PROHIBIDO MANIOBRAR', voz='La llave la tiene quien trabaja.'),
     esc('mide', 'mide', 5.2, .4, 'Comprobar que *no hay tensión*', .5, num=4, que='Prueba el detector, mide y lo vuelve a probar', voz='Comprobar que no hay tensión.', cam=[{'t': 0, 'x': .67, 'y': .36, 'z': 1.4}, {'t': 5.2, 'x': .67, 'y': .34, 'z': 1.5}], pos='abajo-der', ver={'x': .745, 'y': .45, 'z': 1.1, 'alto': 1},
         son=[(.4, ui('UI_Tick.ogg'), .8), (1.8, ui('UI_Tick.ogg'), .8), (3.4, ui('UI_Confirm.ogg'), .8)]),
     esc('purga', 'purga', 5.9, .3, 'Presión en *cero*', 3.7, num=5, que='Abre la purga, sale el agua y la aguja baja a cero', voz='Bajar la presión a cero.', corto=True, son=[(.4, sfx('SFX_ValveTurn_0.ogg'), .9), (.6, agua(4), .7)]),
     esc('trabaja', 'trabaja', 6, .3, 'Recién ahora, *trabajar*', .8, num=6, que='Saca el protector, abre la bomba y cambia el sello', voz='Y recién ahora, trabajar.', son=[(.4, sfx('SFX_PickUp_1.ogg'), .9), (1.9, sfx('SFX_ValveTurn_1.ogg'), .8), (2.7, sfx('SFX_PickUp_0.ogg'), .9), (3.6, 'fx:golpe', .3), (4.3, sfx('SFX_ValveTurn_2.ogg'), .8)]),
     esc('reporte', 'reporte', 5.4, .5, 'Cada error *queda registrado*', 2.2, pos='abajo-der', entra='fundido', que='El reporte: no aprobado, con la chispa del principio anotada', voz='Al final, cada error queda registrado.', corto=True, ver={'x': .5, 'y': .5, 'z': 1, 'alto': .75},
         cam=[{'t': 0, 'x': .5, 'y': .5, 'z': 1}, {'t': 1, 'x': .5, 'y': .5, 'z': 1}, {'t': 2.2, 'x': .5, 'y': .36, 'z': 1.24}, {'t': 5.4, 'x': .5, 'y': .36, 'z': 1.28}], son=[(.1, ui('UI_Report.ogg'), .8)]),
     esc('medida', 'medida', 5.7, .3, 'Tu equipo. *Tu procedimiento.*', 1.4, entra='fundido', que='La bomba pasa de modelo gris a equipo terminado', voz='Se puede hacer con tu equipo y tu procedimiento.', son=[(1.3, 'fx:aparece', .5)]),
     {'id': 'cierre', 'que': 'Cierre: pregunta y dónde probarlo', 'dur': 4.2, 'entra': 'fundido', 'corto': True, 'locucion': '¿Qué tarea necesitás enseñar?',
      'fuente': {'tipo': 'placa', 'titulo': '¿Qué tarea necesitás enseñar?', 'bajada': 'Capacitaciones 3D a medida', 'boton': 'tamara1001.itch.io/capacitacion-loto', 'chica': 'Demo con un procedimiento simplificado'}}]
    return {'titulo': 'Simulador LOTO', 'modo': 'cine', 'fps': 30, 'estilo': {'fuente': 'marca/Barlow-SemiBold.ttf', 'css': 'marca/estilo.css', 'fondo': '#1f2328', 'texto': '#f3f1ec', 'acento': '#f2be2e', 'cartel': '#23272e', 'cartelTexto': '#f3f1ec', 'forma': 'tarjeta'},
            'musica': {'sintetica': 'tension', 'bpm': 92}, 'escenas': E}

def cinta(desde): return {'tipo': 'clip', 'archivo': 'tomas/cintas', 'desde': desde, 'desenfoque': 0, 'brillo': 1}
def placa(id, dur, desde, que, voz=None, corto=None, **k):
    f = {'tipo': 'placa', **k, 'fondo': cinta(desde)}
    e = {'id': id, 'que': que, 'dur': dur, 'entra': 'fundido', 'cursor': False, 'fuente': f, 'vertical': {'fuente': f}}
    if voz: e['locucion'] = voz
    if corto: e['corto'] = corto
    return e

def tera():
    P = [(4, '¿Está cortada *la corriente*?'), (6.2, '¿Queda *presión*?'), (8.4, '¿Quién tiene *la llave*?')]
    ap = lambda n: [{'t': t, 'dur': round(12.6 - t, 2), 'texto': x, 'apilar': (2 - i) * n + .001} for i, (t, x) in enumerate(P)]
    paso = lambda *a, **k: esc(*a, **k)
    E = [
     placa('presenta', 3.6, 0, 'Placa con las cintas de Tera', 'Tera presenta el simulador de bloqueo.', titulo='Simulador LOTO', bajada='Tera, Cooperativa de Tecnología, presenta'),
     esc('arma', 'arma', 12.8, 0, ap(1), entra='fundido', que='La bomba en maqueta gris se arma pieza por pieza y aparecen tres preguntas', voz='Antes de abrir una bomba, hay tres preguntas. ¿Está cortada la corriente? ¿Queda presión? ¿Quién tiene la llave?', corto={'dur': 12.8},
         son=[(.5, 'fx:golpe', .35), (1.3, 'fx:golpe', .4), (2.1, 'fx:golpe', .45), (3.2, 'fx:impacto', .5), (4, 'fx:aparece', .5), (6.2, 'fx:aparece', .5), (8.4, 'fx:aparece', .5)]),
     esc('marca', 'desarma', 3.5, 0, 'Se practica *antes de hacerlo*', .8, que='La maqueta se desarma', voz='Se practica antes de hacerlo.', son=[(.3, 'fx:reversa', .5)]),
     esc('rojo', 'colores', 3.8, .8, 'Rojo: *con energía*', .5, entra='fundido', que='La bomba en rojo: todavía tiene energía', voz='En rojo, un equipo con energía.'),
     esc('chispa', 'chispa', 5, .2, 'Alguien corta *sin parar la bomba*', 1.9, que='Baja la palanca con la bomba en marcha y salta una chispa', voz='Alguien corta la corriente sin parar la bomba.', corto=True,
         son=[(0, zumbido('motor_a', 1.4), .5), (1.4, LEVA, .9), (1.42, sfx('SFX_Spark.wav'), .9)]),
     esc('reaccion', 'reaccion', 4.8, .3, 'El simulador *se lo explica*', 1.4, que='El operador avisa en su globo', voz='El simulador muestra el error y lo explica.', corto=True),
     paso('avisa', 'avisa', 5.2, .3, 'Avisa *al operador*', .9, num=1, pos='abajo-izq', que='Elige qué decirle al operador', voz='Ahora, paso por paso. Avisa al operador.', ver={'x': .505, 'y': .6, 'z': 1, 'alto': .9}, cam=[{'t': 0, 'x': .5, 'y': .6, 'z': 1.45}, {'t': 5.2, 'x': .5, 'y': .6, 'z': 1.52}], son=[(3.9, 'fx:toque', .6)]),
     paso('detiene', 'detiene', 4.2, .4, 'Detiene *la bomba*', .5, num=2, que='STOP en la botonera', voz='Detiene la bomba.', son=[(0, zumbido('motor_b', 1.2), .5), (1.2, sfx('SFX_Button.ogg'), 1)]),
     paso('bloquea', 'bloquea', 5.2, .5, 'Corta *y pone el candado*', .5, num=3, que='Palanca, candado y etiqueta', voz='Corta la corriente y pone su candado.', corto=True, son=[(.7, LEVA2, .9), (2.2, CANDADO, 1), (3.5, ETIQ, .9)]),
     paso('mide', 'mide', 5, .4, 'Mide *la tensión*', .5, num=4, que='Prueba el detector, mide y lo vuelve a probar', voz='Mide, y comprueba que no hay tensión.', cam=[{'t': 0, 'x': .67, 'y': .36, 'z': 1.4}, {'t': 5.2, 'x': .67, 'y': .34, 'z': 1.5}], pos='abajo-der', ver={'x': .745, 'y': .45, 'z': 1.1, 'alto': 1}, son=[(.4, 'fx:toque', .5), (1.8, 'fx:toque', .5), (3.4, 'fx:exito', .5)]),
     paso('purga', 'purga', 5.6, .3, 'Libera *la presión*', .5, num=5, que='La aguja baja a cero', voz='Libera la presión que quedaba.', corto=True, son=[(.4, sfx('SFX_ValveTurn_0.ogg'), .9), (.6, agua(4), .6)]),
     paso('trabaja', 'trabaja', 5.8, .3, 'Recién ahora, *trabaja*', .8, num=6, que='Saca el protector y cambia el sello', voz='Y recién ahora, trabaja.', son=[(.4, sfx('SFX_PickUp_1.ogg'), .9), (1.9, sfx('SFX_ValveTurn_1.ogg'), .8), (2.7, sfx('SFX_PickUp_0.ogg'), .9), (3.6, 'fx:golpe', .3), (4.3, sfx('SFX_ValveTurn_2.ogg'), .8)]),
     esc('verde', 'colores', 4.2, 4.4, 'Verde: *sin energía*', 1.6, entra='fundido', que='La maqueta pasa de rojo a verde', voz='En verde, sin energía.', son=[(.6, 'fx:subida', .35)]),
     esc('r1', 'colores', 3.4, 8.6, '¿Está cortada la corriente?\n*Medida: 0 V*', .3, estilo='respuesta', que='Primera respuesta', voz='¿La corriente? Cortada y medida.', son=[(.3, 'fx:campana', .35)]),
     esc('r2', 'colores', 3.2, 12, '¿Queda presión?\n*0 bar*', .3, estilo='respuesta', que='Segunda respuesta', voz='¿La presión? En cero.', son=[(.3, 'fx:campana', .35)]),
     esc('r3', 'colores', 3.6, 15.2, '¿Quién tiene la llave?\n*Quien trabaja*', .3, estilo='respuesta', que='Tercera respuesta', voz='¿La llave? La tiene quien trabaja.', son=[(.3, 'fx:campana', .35)]),
     esc('reporte', 'reporte', 5.2, .5, 'Cada error *queda registrado*', 2.1, pos='abajo-der', entra='fundido', que='El reporte con la chispa del principio anotada', voz='Y cada error queda registrado.', corto=True, ver={'x': .5, 'y': .5, 'z': 1, 'alto': .75},
         cam=[{'t': 0, 'x': .5, 'y': .5, 'z': 1}, {'t': .9, 'x': .5, 'y': .5, 'z': 1}, {'t': 2, 'x': .5, 'y': .36, 'z': 1.24}, {'t': 5.2, 'x': .5, 'y': .36, 'z': 1.28}]),
     esc('medida', 'medida', 5, .5, 'Tu equipo, *tu procedimiento*', 1.2, entra='fundido', que='De la maqueta al equipo terminado', voz='Se hace con tu equipo y tu procedimiento.'),
     placa('remate', 3, 0, 'Frase final sobre las cintas', 'Que el error pase en el simulador.', titulo='El error, en el simulador.'),
     placa('cierre', 5, 3, 'Marca y una sola acción', 'Agendá una reunión con Tera.', corto={'dur': 4}, titulo='Simulador LOTO', bajada='Tera · Cooperativa de Tecnología', boton='Agendá una reunión', chica='Demo con un procedimiento simplificado')]
    for e in E:
        if e['id'] == 'arma': e['corto'] = False
    return {'titulo': 'Simulador LOTO, por Tera', 'modo': 'cine', 'fps': 30, 'estilo': {'fuente': 'marca-tera/bariol.woff2', 'css': 'marca-tera/estilo.css', 'fondo': '#d6d0c8', 'texto': '#23272e', 'acento': '#5b51a3', 'cartel': '#f1ede8', 'cartelTexto': '#23272e', 'forma': 'tarjeta'},
            'musica': {'sintetica': 'institucional', 'bpm': 100}, 'escenas': E}

def tres(id, dur, pagina, textos, que, num=None, son=()):
    """Escena 3D propia (tera3d/), la misma página para apaisado y vertical."""
    E = [{'t': t, 'dur': d, 'texto': x, 'pos': 'abajo-izq', **({'num': num} if num else {})} for t, d, x in textos]
    return {'id': id, 'que': que, 'dur': dur, 'entra': 'fundido', 'cursor': False, 'fuente': {'tipo': 'html', 'archivo': f'tera3d/{pagina}.html'}, 'textos': E,
            'vertical': {'fuente': {'tipo': 'html', 'archivo': f'tera3d/{pagina}.html'}, 'textos': [{**x, 'pos': 'abajo'} for x in E]}, 'sonidos': [{'t': round(t, 2), 'fx': f, 'vol': v} for t, f, v in son]}

def medida():
    """Tera vende simuladores a medida: el jefe ve qué gana, cómo se hace y que sirve para su rubro. La bomba es sólo el ejemplo."""
    E = [
     esc('chispa', 'chispa', 4.8, .2, 'Hay errores que no conviene\naprender *en el trabajo*', .3, que='Alguien baja una palanca y saltan chispas',
         son=[(0, zumbido('motor_a', 1.4), .5), (1.4, LEVA, .9), (1.42, sfx('SFX_Spark.wav'), .9)]),
     esc('reaccion', 'reaccion', 4.6, .3, 'En un simulador, *se corrigen*', 1.2, que='El compañero le explica qué hizo mal'),
     esc('detiene', 'detiene', 3.4, .4, 'Tu gente practica *sin riesgo*', .3, que='Ahora lo hace bien: para la máquina', son=[(0, zumbido('motor_b', 1.2), .5), (1.2, sfx('SFX_Button.ogg'), 1)]),
     esc('bloquea', 'bloquea', 3.4, 1.4, 'Repite *hasta que le sale*', .3, que='Corta la corriente y pone el candado', son=[(1.3, CANDADO, 1), (2.6, ETIQ, .9)]),
     esc('trabaja', 'trabaja', 3.8, 1.5, 'Y llega *preparada*', .3, que='Hace el trabajo', son=[(.7, sfx('SFX_ValveTurn_1.ogg'), .8), (1.5, sfx('SFX_PickUp_0.ogg'), .9), (2.4, 'fx:golpe', .3)]),
     placa('giro', 3.8, 0, 'Placa con las cintas de Tera', titulo='Hacemos el simulador\nde tu proceso', bajada='Tera · Cooperativa de Tecnología'),
     tres('papel', 4.6, 'papel', [(.4, 3.9, 'Nos mostrás *cómo se trabaja*')], 'Un instructivo sobre la mesa: se van tildando los pasos', 1, [(.9 + i * .55, 'toque', .45) for i in range(5)]),
     esc('arma', 'arma', 5, 0, 'Lo armamos *en 3D*', .5, num=2, entra='fundido', que='La máquina en maqueta gris se arma pieza por pieza', son=[(.5, 'fx:golpe', .35), (1.3, 'fx:golpe', .4), (2.1, 'fx:golpe', .45), (3.2, 'fx:impacto', .5)]),
     esc('color', 'medida', 4.2, .6, 'Con *tus equipos*', 1.1, entra='fundido', que='La maqueta toma color y queda como el equipo real', son=[(1, 'fx:aparece', .5)]),
     tres('navegador', 6.2, 'navegador', [(.5, 5.3, 'Tu equipo practica *desde el navegador*')], 'De una pantalla a tres puestos de práctica', 3),
     tres('vr', 5.6, 'vr', [(.5, 4.7, 'O adentro, con *realidad virtual*')], 'Una persona con visor y mandos: la máquina aparece a su alrededor en tamaño real', None, [(.8, 'aparece', .5), (2.5, 'golpe', .3)]),
     tres('rubros', 12.6, 'rubros', [(.7, 3.2, 'Tu *depósito*'), (4.9, 3.2, 'Tu *línea de producción*'), (9.1, 3.2, 'Tu *obra*')], 'La misma maqueta cambia de rubro: depósito, línea de producción y obra', None,
          [x for i in range(3) for x in ((i * 4.2 + .45, 'golpe', .4), (i * 4.2 + .8, 'golpe', .35), (i * 4.2 + 1.3, 'aparece', .45))]),
     tres('datos', 5.8, 'datos', [(.4, 2.4, 'Y cada práctica *deja sus datos*'), (3.1, 2.5, 'Puntaje, tiempo *y errores*')], 'Quien está a cargo mira el informe de una práctica', None, [(.3, 'campana', .3)]),
     placa('cierre', 5, 3, 'Marca y una sola acción', titulo='Capacitaciones a medida', bajada='Tera · Cooperativa de Tecnología', boton='Contanos tu proceso')]
    for e in E:
        if e['id'] == 'rubros': e['entra'] = 'corte' # dos maquetas encimadas se confunden
    return {**{k: v for k, v in tera().items() if k != 'escenas'}, 'titulo': 'Capacitaciones a medida, por Tera', 'escenas': E}

# La voz entra apenas se ve la escena; si una frase no entra, avisa para alargar la escena.
ENTRA = {'arma': [.6, 4.05, 6.25, 8.45], 'chispa': [1.75], 'reaccion': [.9], 'purga': [.6], 'remate': [.4], 'verde': [1.5], 'reporte': [1.2]}
def locutar(p):
    voz, vistos = [], {}
    for f in json.load(open('tomas/voz/frases.json', encoding='utf-8')):
        e = next(x for x in p['escenas'] if x['id'] == f['escena']); k = vistos.get(e['id'], 0); vistos[e['id']] = k + 1
        t = ENTRA.get(e['id'], [.45])[k]; largo = e['corto']['dur'] if e.get('corto') else e['dur']
        if t + f['dur'] > largo - .1: print(f"  la voz no entra en {e['id']}: {t} + {f['dur']} en {largo}")
        voz.append({'escena': e['id'], 't': t, 'archivo': f['archivo']})
    p['voz'] = voz

for n, p in (('plan.json', general()), ('plan-tera.json', tera()), ('plan-tera-medida.json', medida())):
    for e in p['escenas']:
        if e.get('corto'): e['corto'] = {'dur': CORTO[e['id']]}
    if n == 'plan-tera.json' and os.path.exists('tomas/voz/frases.json'): locutar(p)
    json.dump(p, open(n, 'w', encoding='utf-8'), ensure_ascii=False, indent=1); print(n, round(sum(e['dur'] for e in p['escenas']), 1), 's')
# El motor deja sonando en el corto la voz de escenas que ahí no están: el corto de Tera va con su propio plan.
p = json.load(open('plan-tera.json', encoding='utf-8')); si = {e['id'] for e in p['escenas'] if e.get('corto')}
p['voz'] = [v for v in p.get('voz', []) if v['escena'] in si]
json.dump(p, open('plan-tera-corto.json', 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
