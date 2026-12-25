# ROADMAP — Simulador LOTO

Plazo objetivo del MVP: **1–2 semanas** desde 2026-10-16. Principio: *funcionalidad primero, pulido por capas*.
Marcar `[x]` al completar. Cada hito termina con una build WebGL probada.

## M0 — Setup del proyecto (día 1)
- [x] Definir scope y documentación `.agents/`
- [x] Quitar paquetes Visual Scripting y Multiplayer Center
- [x] Borrar contenido de plantilla (`TutorialInfo/`, `Readme.asset`, `SampleScene`)
- [x] Verificar `.gitattributes` LFS (fbx, blend, png, wav, ttf…) y `.gitignore` (`Builds/`)
- [x] Crear estructura de carpetas `Assets/_Project` y `Blender/` (STRUCTURE.md)
- [x] Assembly definitions Runtime / Editor / Tests
- [x] `LotoSim.inputactions` con mapas *Player* y *UI* (DESIGN.md §Controles)
- [x] Escenas `Menu` y `PumpRoom` en Build Settings; plataforma Web; settings WebGL base
- [x] Localizar Blender y anotar ruta en WORKFLOW.md
- [x] Build WebGL vacía de prueba (11 MB, OK)

## M1 — Greybox jugable (días 2–4) ⭐ prioridad
- [x] Sala greybox con primitivas (paredes, bomba, tablero, botonera, estación LOTO, locker, operador)
- [x] `FirstPersonMotor` + `DesktopLook` con pointer lock + pausa al perder foco
- [x] Núcleo: `SimEvents`, `Services`, `GameFlow`, `SessionContext`
- [x] Interacción: `IInteractor`, `DesktopInteractor`, `IInteractable`, prompt HUD, rango "Acercate"
- [x] Devices: `PumpSystem` (+`PumpModel` puro), `DisconnectSwitch`, `Valve` (succión, descarga y purga), `PressureGauge`, `ControlStation`/`ControlButton`, `PumpCasing`, `DeviceRegistry`
- [x] LOTO: `LotoKit` (slots + llave), `LotoSocket` (apilado bloqueo→candado→etiqueta), `LotoStation`; EPP, rótulos y herramientas con `SignalInteractable`; operador y OT con `DialogueSource`
- [x] Procedure: SOs `ProcedureDefinition`/`StepDefinition`/`TaskDefinition`/condiciones + `ProcedureRunner`
- [x] Datos: `PROC_LOTO_P101` con los 8 pasos de PROCEDURE.md
- [x] HUD texto plano: paso actual, tareas, kit
- [x] Edit Mode tests del runner y del `PumpSystem`
- [x] Recorrido completo jugable de punta a punta (modo guiado sin resaltados aún)

## M2 — Loop completo de capacitación (días 5–6)
- [x] `MistakeCatalog` (19 errores) + `HazardMonitor` + `AssessmentTracker` (severidades, puntaje, tiempo; un registro por tipo de error)
- [x] `GuidanceController`: pulso de emisión + marcador flotante, fantasmas de dispositivos LOTO, explicación de errores (outline real queda para M3)
- [x] Modo Evaluación (sin guía, sin descripción ni tareas; errores sólo en el reporte)
- [x] EPP: locker con distractores
- [x] Operador NPC + diálogo con 3 opciones (radio: backlog)
- [x] Try-out y "mantenimiento realizado" con fundido y herramientas en el piso
- [x] Paso 7 completo (retiro de bloqueos con llave, restablecer, arranque)
- [x] Menú (nombre, modos, opciones, créditos), Briefing, Pausa con opciones (sensibilidad, invertir Y; guardadas en PlayerPrefs), Reporte
- [x] `Menu` como escena 0 del build (`LotoSim/Greybox/Construir todo`)
- [x] `StationTeleport` (T + 1–5) con fundido
- [x] Play Mode smoke test del procedimiento completo
- [x] Build WebGL M2 local
- [ ] Subir a itch.io (privada) — requiere cuenta/butler de la dueña del proyecto

## M3 — Arte y audio v1 (días 7–9)
- [x] **Bug WASD — causa encontrada**: el usuario juega por streaming desde el celular y el teclado virtual manda *caracteres* (eventos de texto), no teclas físicas: el Input System nunca ve la W "presionada". `TextKeyBridge` convierte w/a/s/d tipeadas en pasos cortos (0,4 s) y 1-5/t/r/p/Tab/Esc en atajos. Antes de dar con esto: no se podía reproducir con teclado real (funciona en el Editor y en Chrome). Se endureció igual: el movimiento cae al teclado directo (WASD/flechas) si la acción `Move` llega en cero, el Editor enruta el teclado al juego aunque la Game view no tenga foco (`LotoSim.inputsettings`) y F3 muestra un overlay de diagnóstico. Si el usuario lo sigue viendo, pedir una captura del F3.
- [x] Materiales con textura (`LotoSim/SurfaceLit`, 2026-12-24): reemplazan al atlas de paleta y al shader de contornos, que se quitó; ghost sigue como material transparente
- [x] Modelos Blender prioridad A (bomba, válvulas, manómetro, seccionador, botonera, candado, etiqueta, bloqueo) — falta `SM_Key`
- [x] Modelos prioridad B: estación LOTO, locker + EPP, tablero y cañerías
- [x] Segunda pasada de modelos y materiales (2026-12-24): todos rehechos con más detalle, rótulos y cantos gastados; ya no quedan piezas de cubos y cilindros sueltos en la bomba, el EPP ni la zona
- [x] Sala, ambientación y señalética; [x] operador (`CH_Operator`, el operario animado de ModelosEmpresas)
- [ ] Iluminación horneada (hoy realtime) + [x] post-procesado leve (`PP_PumpRoom`)
- [x] Tablet diegética (pestañas Pasos / Tarjeta LOTO / OT)
- [ ] UI estilizada: [x] fuente Barlow (reemplaza Inter), paneles; faltan íconos; evitar que el toast se superponga al panel de pasos en 16:10
- [x] SFX + ambiente + `SND_Library` + volumen maestro; [x] licencias registradas en ASSETS.md; [ ] mixer

## M4 — Pulido, rendimiento y entrega (días 10–12)
- [x] Build web liviana: **12 MB** (antes 13), 1 aviso (antes 354) tras quitar `com.unity.ai.inference` (Sentis, sin dependientes)
- [x] Control de calidad **Alta/Baja** (sombras, post-procesado, SSAO y MSAA) en Pausa y Opciones, con auto-detección de FPS bajos (< 24) en la build web
- [ ] Medir en una notebook de oficina real (GPU integrada): ≥ 30 FPS, carga < 20 s. Sin hardware a mano no se pudo medir; el auto-ajuste cubre el caso
- [x] Template WebGL propio (`Assets/WebGLTemplates/LotoSim`): responsive 16:9, pantalla de carga, errores sin `alert`, aviso en táctiles
- [x] Zip para itch.io generado por `LotoSim ▸ Build ▸ WebGL` y guía en [PUBLISHING.md](PUBLISHING.md)
- [ ] Subir la demo a itch.io (la hace la dueña del proyecto) y probar ya publicada
- [x] QA automatizado: 16 Edit Mode + 8 Play Mode (recorrido completo sin errores = 100 pts, errores críticos, movimiento por teclas físicas, flechas y teclados de sólo texto)
- [x] QA visual en 16:9, 16:10 y 4:3 (Chrome real); revisión de textos (tildes y voseo)
- [x] Créditos (Barlow OFL, Kenney CC0)
- [ ] Pasada final de calidad visual con la dueña del proyecto (ver backlog de arte abajo)

## V2 — a producción
Fases y motivos en [AUDIT_V2.md](AUDIT_V2.md); decisiones en [DECISIONS.md](DECISIONS.md).

### F0 — Base
- [x] Corregir la evaluación (E1 a E7): ningún atajo inseguro completa el trabajo ni aprueba
- [x] Un test por cada uno de los 19 errores + regresiones de E1 a E7
- [x] Tests de movimiento estables
- [x] PumpRoom con prefabs; el constructor viejo ya no puede pisarla
- [ ] CI: correr los tests en cada push
- [ ] Limpiar paquetes y ejemplos de TMP que no se usan (`com.unity.ai.assistant` es el que da el MCP de Unity: decidir si se queda. Con él, una corrida de tests en batch llegó a 16 GB de memoria; sin él, unos 5 GB sumando los procesos auxiliares)
- [x] Volver a generar y probar la build web (2026-12-24, 14 MB, con el guion v2 y el estilo nuevo)

### Siguientes
- [x] F1 — Procedimiento v2 (2026-12-24): 53 tests Play Mode y 29 Edit Mode
  - [x] Guion escrito, con norma argentina: [PROCEDURE.md](PROCEDURE.md)
  - [x] Guion aprobado por la dueña para la demo (2026-12-24)
  - [x] Aviso visible "demostración, no certifica" en el inicio y el reporte
  - Sólo si se vende una capacitación real: revisión de un profesional de higiene y seguridad (preguntas en §5) y resolver lo marcado "a confirmar" (§4.2)
  - [x] Implementado con arte provisorio: código, datos, escena y tests. Diferencias con el guion en su §6
  - [ ] Jugarlo a mano de punta a punta: los tests no juzgan ritmo, sonido ni claridad
  - [x] Volver a generar la build web (2026-12-24)
- [ ] F2 en adelante: ver AUDIT_V2.md §3

### Pendiente al 2026-12-25 (candado, sello, agua y video de Tera a medida)
- [x] Escenas del video: personas bien sentadas, camiones separados y realidad virtual (guion en `Trailer/guion-tera-a-medida.txt`)
- [x] Mirar en Unity (imágenes del 2026-12-25) los arreglos del candado (`SM_DisconnectSwitch`, `SM_SwitchLever`), del sello (`SealPart`) y del agua de la purga (`WaterStream`, `SM_BleedValve`): se ven bien
- [x] Texto «PELIGRO PROHIBIDO MANIOBRAR» que desaparecía según el encuadre: usaba `FontStyles.Bold`, que TextMeshPro dibuja en un hijo aparte y Unity descartaba. En textos 3D, asignar la fuente `Barlow-Bold SDF` directamente
- [x] Tomas nuevas, 82 tests en verde y build web (2026-12-25)
- [x] Render horizontal del video a medida (1:13). Después de aprobado: vertical y corto
- [x] Video general de itch.io rehecho en horizontal con el candado, el agua y la etiqueta nuevos (`Trailer/salida/Simulador-LOTO-horizontal.mp4`)
- [ ] Vertical y corto del video general y de las versiones de Tera: siguen con las tomas viejas
- [x] Web nueva (0.2.0) subida a itch.io con butler, y set de la página listo: portada GIF, logo, banner, fondos, favicon, capturas y textos ([TEXTOS.md](../Trailer/itchio/TEXTOS.md))
- [ ] En itch.io: marcar la build nueva como jugable, cargar imágenes y textos, y enlazar el video desde YouTube (lo hace Tamara)
- [ ] El cartel flotante "Operador" se lee al revés desde atrás del operador: hacer que mire a la cámara o que se vea de un solo lado
- [ ] Pasar la versión del proyecto a 0.2.0 en Player Settings antes de la próxima build
- [ ] Que Tera confirme los tres pasos, la opción de realidad virtual y la licencia de su tipografía

## Backlog v2+
- Arte: iluminación horneada, `SM_Key`, mixer de audio, íconos de UI.
- Port VR: XR Interaction Toolkit + OpenXR, `XRInteractorAdapter`, tablet en muñeca, teleport.
- Multímetro / detector de tensión en la verificación.
- Pinza multi-candado (hasp) y caja de bloqueo grupal (varios trabajadores).
- Quiz en momentos clave.
- Narración/TTS; localización (inglés/portugués).
- Exportar reporte (PDF/JSON), integración LMS (SCORM/xAPI).
- Más escenarios: cinta transportadora, equipo de pozo (Oil & Gas), tablero eléctrico.
- Mantenimiento jugable (cambio de sello real).
- Consecuencias simuladas más dramáticas (opcional).
