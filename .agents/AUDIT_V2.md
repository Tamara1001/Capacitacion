# AUDIT V2 — De prototipo a producción

Auditoría del 2026-12-24 sobre `main` (`7394013`) y la build web del 18/10.
Estado: **propuesta**. Las decisiones abiertas están al final; cuando se cierren pasan a `DECISIONS.md` y las fases a `ROADMAP.md`.

Cómo se verificó: **[C]** lectura de código o assets, **[V]** visto en la build web, **[T]** tests, **[E]** criterio técnico que tiene que validar un especialista en seguridad.

## 1. Qué sirve y se conserva
- Lógica separada de la entrada: el mundo sólo conoce `IInteractor`, y el test de recorrido completo ya usa un interactor sin mouse ni teclado. Es la base correcta para VR. [C]
- Procedimiento, errores y diálogos definidos como datos. [C]
- `PumpModel` y `ProcedureProgress` son C# puro, con tests. [C]
- Web liviana (12 MB) y modo guiado / evaluación funcionando.

## 2. Hallazgos

### 2.1 Evaluación: hoy se puede aprobar o avanzar mal (prioridad máxima)
| # | Problema | Evidencia |
|---|----------|-----------|
| E1 | **Se puede trabajar sin bloqueos sin que cuente como trabajo inseguro.** `IsVerified()` sólo mira si alguna vez se leyó 0 bar (`S6.gauge`); no revisa el estado actual de candados, seccionador ni presión. | [C] `HazardMonitor.cs` |
| E2 | **La prueba de arranque se aprueba aunque la bomba arranque.** La tarea sólo espera la señal `control.start`, no que el equipo haya quedado quieto. | [C] `ControlStation.PressStart`, paso S6 |
| E3 | **El cambio de sello se puede hacer con la bomba en marcha.** Suma un error crítico, pero el trabajo se completa igual y la tarea queda hecha por adelantado. | [C] `PumpCasing.Interact` |
| E4 | Las tareas cumplidas no se invalidan si después se deshacen (volver a abrir una válvula, sacar un candado). | [C] `ProcedureProgress` |
| E5 | Cada tipo de error cuenta una sola vez; se aprueba con hasta 6 errores menores, incluido trabajar sin EPP. | [C] `AssessmentTracker`, `SessionReport` |
| E6 | Sólo hay reporte si se termina todo. Quien abandona o se traba no deja resultado. | [C] |
| E7 | En evaluación los carteles de acción dan la respuesta ("Primero colocá el bloqueo de válvula"). | [C] `LotoSocket.CanPlace` |

### 2.2 Realismo del procedimiento
| # | Problema | |
|---|----------|--|
| R1 | Cerrar la **descarga** con la bomba en marcha es error crítico. En bombas centrífugas es habitual estrangular o cerrar la descarga justo antes de parar; lo grave es cerrar la **succión**. Un técnico lo va a objetar. | [E] |
| R2 | Falta comprobar **ausencia de tensión** con detector o multímetro (probar el instrumento, medir, volver a probar). | [E] |
| R3 | Guantes dieléctricos para toda la tarea, incluida la mecánica. Lo creíble es EPP por etapa: eléctrico para el tablero, mecánico para la bomba. | [E] |
| R4 | Los "auriculares de música" son un distractor, pero el modelo parece un protector auditivo, que sí es EPP válido junto a una bomba en marcha. | [V][E] |
| R5 | No hay permiso de trabajo, registro de bloqueo ni datos que complete la persona en la etiqueta. | [C] |
| R6 | No se comprueba el bloqueo intentando mover la palanca con el candado puesto. | [C] |
| R7 | El trabajo mecánico es un fundido a negro. | [C] |
| R8 | El operador es estático y no reacciona; no hay consecuencias visibles ante un error grave. | [C][V] |
| R9 | Todo se resuelve con un click: válvulas, seccionador y candados no tienen gesto propio. | [C] |

### 2.3 Arte y presentación
- **Cero texturas**: los 23 materiales son color plano, todos con metalicidad 0 (el acero incluido). [C]
- **Sin luz horneada, sondas de reflexión ni sondas de luz.** Una luz direccional tipo sol y 4 puntuales, todo en tiempo real; proyecta sombras incoherentes para un interior. [C][V]
- Sin antialiasing MSAA; bordes dentados y rótulos chicos ilegibles a distancia. [C][V]
- Sala de cajas y cilindros: sin juntas, soportes, desagüe, cables ni desgaste. Carteles de seguridad que son placas con texto, sin pictogramas normalizados. [V]
- Errores visibles: "ESTACIÓN DE BLOQUEO" se sale del cartel, "P-101" flota en el aire, un caño tapa el título de la sala, el operador no tiene cara, y el texto de acción se superpone a lo que se está mirando. [V]
- Menú sin imagen de fondo; dice "Demo v0.2" y la página "v0.1.0". [V]

### 2.4 Preparación para VR
La lógica está lista. **La capa de presentación no**:
- No hay ningún paquete XR instalado. [C]
- HUD, briefing, diálogos, pausa, reporte y fundido usan canvas de pantalla, que no sirve en visor. Hay que rehacerlos en el mundo. [C]
- Diálogos y tablet se manejan con teclas 1–3; no hay botones que se puedan tocar. [C]
- No hay objetos que se agarren: el kit es un contador, no candados físicos. [C]
- `LotoSim/Outline` no tiene soporte de instancing estéreo: fallaría en un ojo. [C]
- Android está en IL2CPP pero con API mínima 25 y entrada en modo "Both"; ambas cosas hay que ajustarlas para Quest. [C]
- El presupuesto gráfico de un visor autónomo obliga a hornear la luz. Es la misma tarea que pide la mejora visual, así que conviene hacerla una sola vez.

### 2.5 Mantenibilidad
- **Cero prefabs.** La escena se genera con un script de 988 líneas que **borra todo y la reconstruye**: cualquier ajuste hecho a mano se pierde. Bloquea el trabajo de arte. [C]
- `HazardMonitor` tiene fijos los ids de la P-101: un segundo equipo obliga a programar. [C]
- Paquetes a revisar porque ningún asmdef del proyecto los usa: `collab-proxy`, `ai.navigation`, `timeline`. `ai.assistant` (preliminar) y `pipeline` (experimental) son herramientas de desarrollo: confirmar que no entren en la build antes de decidir. Los ejemplos de TextMesh Pro también sobran. [C]

### 2.6 Pruebas
- Edit Mode: 16 de 16 en verde. Play Mode: 7 de 8; falló `PressingW_MovesPlayerForward`. Al repetir sólo los 3 tests de movimiento, fallaron los 3 y en la corrida siguiente pasaron los 3, sin cambios de código: **son intermitentes**. El recorrido completo pasó. Causa sin confirmar; miden distancia en 0,6–0,8 s de juego, así que se sospecha del ritmo de frames en modo batch. Se corrige en F0, antes de armar la CI. [T]
- De los 19 errores del catálogo, los tests de escena comprueban **3**. No hay tests de E1–E4. [C]
- No hay integración continua, tests visuales ni medición en una notebook de oficina o en un visor. [C]
- Si el navegador rechaza la captura del mouse, la página muestra un `alert` de Unity aunque el juego sigue. Visto en un navegador embebido; falta probarlo en itch.io. [V]
- La baja automática de calidad se activó sola (midió 4 FPS) en una pestaña que no estaba a la vista, en una PC con RTX 3080. Probablemente cuenta los FPS frenados por el navegador: falta confirmarlo. [V]

### 2.7 Para venderlo o usarlo en una empresa
No existe: guardado de resultados, reporte exportable, certificado, integración con LMS (SCORM/xAPI), marca del cliente, ni validación firmada por un profesional de higiene y seguridad. Esto último es lo único que no se resuelve con desarrollo.

## 3. Propuesta

**Dirección visual, "realista simplificado":** formas limpias, materiales PBR con textura real (acero pintado con bordes gastados, hormigón, goma), luz horneada y poca suciedad. Texturas compartidas (trim sheets y atlas de 1–2K) para que la misma sala corra en web y en visor.

**Una base, dos versiones:** escritorio/web y VR comparten escena, procedimiento y evaluación; cambia sólo jugador, interacción e interfaz.

### Fases
Cada una termina con algo que se puede jugar y con los tests en verde.

| Fase | Contenido | Listo cuando |
|------|-----------|--------------|
| **F0 — Base** | Corregir E1–E7; test por cada error del catálogo; pasar de escena generada a prefabs; limpiar paquetes; CI | Ningún camino inseguro aprueba; los 19 errores con test |
| **F1 — Procedimiento v2** | Guion nuevo (R1–R9): permiso, EPP por etapa, ausencia de tensión, comprobación del bloqueo, etiqueta, consecuencias, reacción del operador | Guion validado por un especialista y jugable con el arte actual |
| **F2 — Corte vertical de arte** | Sólo la zona de la bomba y el tablero, con calidad final: modelos, texturas, luz horneada, sonido | Aprobás el estilo en capturas antes de hacer el resto |
| **F3 — VR** | OpenXR + XR Interaction Toolkit, manos, agarre de candados, palancas físicas, interfaz en el mundo, teleport y opciones de confort | Recorrido completo en el visor con fluidez estable |
| **F4 — Arte completo** | Resto de la sala, operador, EPP, señalética, interfaz y menú | Toda la sala al nivel de F2, dentro del presupuesto gráfico |
| **F5 — Producto** | Guardado, reporte exportable, y LMS y marca si se confirman | Un tercero puede usarlo y entregar el resultado |
| **F6 — Pruebas y lanzamiento** | Pruebas con usuarios sin experiencia, rendimiento en equipos reales, accesibilidad, build candidata | Criterios de salida cumplidos |

Por qué VR (F3) va antes del arte completo (F4): fija las medidas, los agarres y el presupuesto gráfico. Al revés habría que rehacer modelos.

### Criterios de salida propuestos
- Web: ≥ 30 FPS en notebook con GPU integrada. VR: frecuencia nativa del visor (72 FPS o más) sin caídas sostenidas.
- 0 errores críticos conocidos y ninguna forma de aprobar con el equipo sin aislar.
- 5 personas sin experiencia completan el modo guiado sin ayuda.
- Procedimiento revisado por un profesional de higiene y seguridad.

## 4. Decisiones abiertas

> **Cerradas el 2026-12-24.** Las respuestas están en [DECISIONS.md](DECISIONS.md) (sección V2). La fase F0 está en curso: ver [ROADMAP.md](ROADMAP.md).
1. **Visor**: Quest autónomo, PC VR o ambos.
2. **Destino**: producto para vender, pieza de portfolio o cliente concreto.
3. **Norma y país** de referencia (hoy OSHA, EE. UU.).
4. **Continuidad de la versión web**.
5. **Validación**: quién revisa el procedimiento.
6. **Trabajo mecánico**: jugable o resumido.
7. **Consecuencias**: cuán explícitas.
8. **Resultados**: en pantalla, PDF o LMS.
9. **Origen del arte**: propio, CC0, IA o comprado.
