# PUBLISHING — Build y publicación de la demo web

## Generar la build
Desde Unity: menú **LotoSim ▸ Build ▸ WebGL** (≈ 3 minutos). Deja:
- `Builds/WebGL/` — la carpeta del juego (index.html, Build/…).
- `Builds/SimuladorLOTO-WebGL.zip` — el mismo contenido listo para itch.io (el `index.html` queda en la raíz del zip).
- `Logs/build-results.txt` — resultado, tamaño y duración.

Ambas rutas están en `.gitignore` (no se versionan).

Estado de referencia (2026-12-24): **14 MB**, 0 errores, 1 aviso. Template propio `Assets/WebGLTemplates/LotoSim` (canvas 16:9 responsive, pantalla de carga, errores sin `alert`, clic derecho y Tab sin interferir con el navegador, aviso en dispositivos táctiles).

## Subir a itch.io
Página: https://tamara1001.itch.io/capacitacion-loto. La sesión de butler ya está iniciada en la PC de Tamara; subir solo cuando ella lo pida.
```bash
butler push Builds/WebGL tamara1001/capacitacion-loto:html5 --userversion <versión> --if-changed
butler status tamara1001/capacitacion-loto
```
- 2026-12-25: subida la **0.2.0** (canal `html5`, build 2882318). La página muestra lo nuevo recién cuando ese archivo se marca como *played in the browser* (una sola vez, a mano).
- La versión del pie sale de *Player Settings ▸ Version*, que sigue en 0.1.0: en esta build se corrigió a mano en `index.html`. Subirla ahí antes de la próxima build.
- Sin SharedArrayBuffer: no hace falta activar nada extra.

## Textos, imágenes y opciones de la página
Todo está en [Trailer/itchio/TEXTOS.md](../Trailer/itchio/TEXTOS.md). Las imágenes se arman con `node Trailer/itchio/hacer.mjs` a partir de la toma `E_Itch` de `Trailer/TomasUnity.cs.txt`.

**Requisitos:** computadora con teclado y mouse, Chrome / Edge / Firefox actualizados, WebGL 2.

## Rendimiento y compatibilidad
- Calidad **Alta/Baja** en Pausa y en Opciones; en la build web, si el promedio de FPS al empezar es < 24, baja sola a *Baja* y avisa.
- Primera carga: ~12 MB comprimidos (Brotli con *decompression fallback* porque itch.io no envía el header `Content-Encoding`).
- Pendiente de medir en una notebook de oficina real (GPU integrada): objetivo ≥ 30 FPS.

## Checklist antes de compartir el link
- [ ] Jugar un recorrido completo en modo guiado y otro en evaluación en la página ya publicada.
- [ ] Probar Chrome y Edge (y Firefox si hace falta).
- [ ] Verificar que la pantalla de carga y el aviso de errores se ven bien.
- [ ] Revisar *Créditos* (Barlow OFL, Kenney CC0).
