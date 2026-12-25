# Página de itch.io: textos y configuración

Página: https://tamara1001.itch.io/capacitacion-loto. Las imágenes se arman con `node Trailer/itchio/hacer.mjs` y quedan en `Trailer/salida/itchio/`.

## 1. Primero: que se juegue la versión nueva
La build nueva (0.2.0) ya está subida con butler, en el canal `html5`. En **Edit game → Uploads**:
1. En `capacitacion-loto-html5.zip`, marcar **This file will be played in the browser**.
2. En el archivo viejo, subido a mano, desmarcar esa casilla y tildar **Hide this file and prevent it from being downloaded** (o borrarlo).
3. **Save** y abrir la página: abajo a la izquierda del juego tiene que decir **v0.2.0**.

Se hace una sola vez. Las próximas subidas con butler reemplazan solas a la anterior.

## 2. Textos

**Title**
```
Simulador LOTO
```

**Short description or tagline**
```
Aprendé a bloquear una máquina antes de repararla. Capacitación 3D de seguridad industrial, en el navegador.
```

**Description** (en el editor, botón `<>` para pegar como HTML)
```html
<p><strong>Hay que cambiarle el sello a una bomba. Antes de meter las manos, tenés que asegurarte de que nadie pueda encenderla.</strong></p>
<p>Simulador LOTO es una capacitación en 3D sobre bloqueo y etiquetado de energías peligrosas (en inglés, <em>lockout/tagout</em>). Hacés el trabajo completo en una sala de bombas virtual, donde equivocarse no lastima a nadie.</p>
<h2>Qué vas a hacer</h2>
<ul>
<li>Firmar el permiso de trabajo y ponerte el equipo de protección.</li>
<li>Avisarle al operador y detener la bomba.</li>
<li>Cortar la electricidad, poner tu candado y tu etiqueta, y medir que no quede tensión.</li>
<li>Cerrar y bloquear las válvulas, y liberar la presión que quedó atrapada.</li>
<li>Cambiar el sello, retirar los bloqueos y devolver el equipo en servicio.</li>
</ul>
<h2>Dos modos</h2>
<ul>
<li><strong>Guiado:</strong> te indica cada paso y te explica los errores en el momento.</li>
<li><strong>Evaluación:</strong> sin ayudas. Al final ves el puntaje, el tiempo y qué hiciste mal.</li>
</ul>
<h2>Controles</h2>
<ul>
<li><strong>WASD</strong> y <strong>mouse</strong>: moverte y mirar</li>
<li><strong>Click</strong>: usar (algunas acciones piden mantenerlo apretado)</li>
<li><strong>1, 2, 3</strong>: candado, etiqueta y bloqueo de válvula</li>
<li><strong>R</strong>: guardar lo que tenés en la mano</li>
<li><strong>G</strong>: cambiar los guantes</li>
<li><strong>T</strong>: mapa · <strong>Tab</strong>: tablet · <strong>Esc</strong>: pausa</li>
</ul>
<p>Se juega en computadora, con teclado y mouse, en Chrome, Edge o Firefox. Si va lento, bajá la calidad en Opciones.</p>
<h2>¿Querés una capacitación así para tu empresa?</h2>
<p>Este simulador es una muestra. El mismo sistema se puede adaptar a otros equipos y procedimientos: tus máquinas, tus pasos y tus criterios de evaluación. Si te interesa, dejame un comentario o escribime.</p>
<p><em>Es una demostración basada, de forma simplificada, en la Ley 19.587, el Decreto 351/79 y la norma OSHA 1910.147. No reemplaza una capacitación ni certifica a quien la usa.</em></p>
<p><small>Créditos: tipografía Barlow (The Barlow Project Authors, OFL). Sonidos de Kenney (CC0). Esqueleto y animaciones del operador de Quaternius (CC0).</small></p>
```

## 3. Opciones
| Campo | Valor |
|---|---|
| Kind of project | HTML |
| Release status | Released (o Prototype, si preferís que se note que es una demo) |
| Pricing | No payments |
| Genre | Educational |
| Tags | `3d`, `first-person`, `simulation`, `training`, `safety`, `industrial`, `serious-game` (elegir la sugerida por itch.io cuando exista; no repetir idioma, motor ni cantidad de jugadores, que van en Metadata) |
| Embed | 1280 × 720, *Fullscreen button* sí, *Click to launch* sí, *Mobile friendly* no |
| Languages | Spanish (Latin America) o Spanish |
| Inputs | Keyboard, Mouse |
| Comments | activados |

**AI disclosure:** hoy dice "AI Assisted, Code". También hubo asistencia de IA en los modelos 3D y texturas (scripts de Blender), en los sonidos de ambiente (script propio) y en los textos: corresponde revisar si marcar *Graphics*, *Sound* y *Text & Dialog*. La declaración es de la dueña de la página.

## 4. Imágenes (`Trailer/salida/itchio/`)
| Dónde | Archivo |
|---|---|
| Edit game → Cover image | `portada.gif` (630×500). `portada-quieta.png` si hace falta sin movimiento |
| Edit game → Screenshots | `captura-1…` a `captura-5…`, en ese orden (itch.io recomienda entre 3 y 5) |
| Edit theme → Banner | `banner.jpg` (reemplaza al título) |
| Edit theme → Background | `fondo-pagina.png` (mosaico de 512×512): repetir en las dos direcciones (*Repeat / Tile*) |
| Edit theme → Embed BG | `fondo-embed.jpg` (1280×720, lo que se ve antes de apretar *Run game*) |
| Favicon (si tu cuenta lo ofrece) | `favicon-32.png`; en grande, `favicon-180.png` o `icono-512.png` |
| Para otros usos | `logo-claro.png` (fondos oscuros), `logo-oscuro.png` (fondos claros), `compartir.jpg` (1200×630, redes) |

## 5. Colores (Edit theme)
| Campo | Color |
|---|---|
| BG | `#1b1f24` |
| BG2 | `#23272e` |
| Text | `#f3f1ec` |
| Link | `#f2be2e` |
| Button | `#d8322b` |

## 6. Video
itch.io no aloja videos: pide un enlace de YouTube o Vimeo en **Gameplay video or trailer**. Subir `Trailer/salida/Simulador-LOTO-horizontal.mp4` a YouTube (público u oculto) y pegar el enlace.
