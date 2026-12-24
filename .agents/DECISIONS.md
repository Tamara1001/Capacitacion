# DECISIONS — Registro de decisiones

Decisiones acordadas con la dueña del proyecto (sesión de definición, 2026-10-16). Para cambiar una, agregar una entrada nueva abajo con fecha y motivo; no borrar las anteriores.

## Producto
| Tema | Decisión | Nota |
|------|----------|------|
| Equipo a intervenir | Bomba centrífuga + motor eléctrico (P-101) | Clásico de LOTO, cubre 3 tipos de energía. |
| Tarea que motiva el LOTO | Cambio de sello mecánico | Requiere abrir carcasa → justifica aislar todo. |
| Energías v1 | Eléctrica, hidráulica, presión residual | Decidido por el agente (la dueña delegó). |
| Alcance | 7 pasos OSHA simplificados (+ EPP) | 1–2 acciones físicas por paso. |
| Duración partida | 5–10 min | |
| Público | Clientes / empresas | Prioridad: fluidez y primera impresión. |
| Plazo | 1–2 semanas para el MVP | Priorizar jugable rápido. |
| Comunicar (paso 2) | NPC operador estático + radio | Elegir el mensaje correcto. |
| EPP | Sí, simple: locker con distractores | |
| Candado/etiqueta v1 | Candado personal con llave + etiqueta con datos | Hasp y caja grupal → v2. Decidido por el agente. |
| Guía | Modo Guiado + modo Evaluación | Construir primero Guiado. |
| Errores | Se permiten y se penalizan | Aviso + registro en reporte. |
| Evaluación | Orden de pasos, prueba de arranque, tiempo | Sin quiz en v1. |
| Resultados | Solo en pantalla | Sin persistencia. |
| Idioma / marca | Español, sin marca | Nombre genérico del simulador. |

## Experiencia
| Tema | Decisión |
|------|----------|
| Movimiento | WASD + mouse libre **y** salto rápido a estaciones |
| Interacción | Inventario (kit LOTO) + click en zona con contorno fantasma |
| UI de pasos | Tablet diegética en el mundo + HUD mínimo en pantalla |
| Pantallas | Menú, Briefing, Pausa/Opciones, Reporte final |
| Audio | SFX + ambiente, sin voz |
| Estilo | Estilizado limpio tipo video de referencia (low/mid-poly, colores planos) |
| Ambiente | Sala de bombas industrial interior |
| Escenas | Menú + 1 escena de sala |

## Técnica
| Tema | Decisión |
|------|----------|
| UI | uGUI + TextMeshPro |
| Port VR | Capa de input abstracta (`IInteractor`); sin XR instalado aún |
| Datos del procedimiento | ScriptableObjects |
| Deploy | itch.io (WebGL) |
| Hardware objetivo | Notebook de oficina, GPU integrada, ≥30 FPS, build < 50 MB |
| Assets 3D | Blender a medida + primitivas; assets gratuitos (Kenney, Poly Haven, etc.) permitidos, sobre todo para SFX, UI y ambientación |
| Git | Commits directos a `main` |
| Git LFS | Sí, para binarios |
| Paquetes a quitar | Visual Scripting, Multiplayer Center, contenido TutorialInfo/Readme |

## V2 — camino a producción (2026-12-24)
Decidido con la dueña del proyecto a partir de [AUDIT_V2.md](AUDIT_V2.md).

| Tema | Decisión | Nota |
|------|----------|------|
| Visor | Meta Quest 2 o Quest 3, autónomo | El presupuesto gráfico se fija para **Quest 2**. |
| Destino | Demo para mostrar capacidades y atraer empresas que quieran sus propias capacitaciones | Prioriza primera impresión y que se note lo adaptable. |
| Norma | Argentina | Reemplaza a OSHA como referencia principal. Las normas citadas se verifican con el especialista. |
| Validación | Guion v2 aprobado por la dueña del proyecto (2026-12-24). Un profesional de higiene y seguridad lo revisa recién si se vende una capacitación real | Es una demo para buscar clientes, no se usa para capacitar. Tiene que mostrar un aviso visible: "demostración, no certifica" |
| Versión web | Se mantiene, como demo de fácil acceso | |
| Cambio de sello | Jugable, versión corta de 3 o 4 acciones | |
| Consecuencias | Chorro, chispa y corte a negro con explicación; sin heridas | |
| Resultados | Reporte exportable en PDF; LMS sólo si un cliente lo pide | Reemplaza "solo en pantalla". |
| Arte | Realista simplificado. Modelos propios en Blender + texturas CC0; IA sólo para objetos secundarios | Reemplaza "colores planos". |
| Orden | VR antes del arte completo | Define medidas, agarres y presupuesto. |

### Evaluación (fase Base)
| Tema | Decisión |
|------|----------|
| Trabajo inseguro | El cambio de sello **no se realiza** si el aislamiento no está vigente y verificado; además es error crítico. |
| Deshacer | Si se deshace un aislamiento o bloqueo antes de terminar el trabajo, el procedimiento vuelve a ese paso y la verificación deja de valer. |
| Trabajar sin EPP | Pasa de menor a **crítico**. Se controla al operar dispositivos, colocar bloqueos o intervenir; ya no al tomar el kit. |
| Repeticiones | Los errores de acción restan cada vez que ocurren; los de estado (EPP, rótulos, avisar) cuentan una sola vez. |
| Cortar antes | Desde Pausa se puede terminar y ver el reporte: figura como incompleto y nunca aprueba. |
| Modo evaluación | Los carteles no explican qué falta. |

### Procedimiento v2 (F1)
| Tema | Decisión |
|------|----------|
| Orden | Primero todo lo eléctrico (aislar, bloquear, probar arranque y medir) y después lo hidráulico. Hacerlo al revés no es error. |
| Comprobaciones | Valen mientras siga puesto el candado del que dependen. Sacarlo invalida sólo las de ese punto. |
| Descarga cerrada en marcha | Pasa de crítico a **menor** y recién a los 30 s: cerrar la descarga un momento antes de parar es una práctica válida. Sin succión sí es crítico. |
| EPP | A lo sumo un error por acción, el más grave que no se haya registrado. |
| Formularios | En guiado un dato equivocado se explica y se corrige; en evaluación se acepta como quedó y va al reporte. |
| Un click y mantener | Con la mano vacía, un click prueba la palanca bloqueada; mantener apretado mueve palancas o retira el candado. |

### Estilo visual (2026-12-24)
| Tema | Decisión |
|------|----------|
| Referencia | Realismo simplificado al modo de `ModelosEmpresas`. Pedido de la dueña: no convencían los contornos ni el estilo anterior. |
| Contornos | Se quitan. El objeto se aclara y la guía es una etiqueta chica en el mundo. |
| Texturas | Generadas por código, sin descargas ni licencias; color en el material. |
| Calidad web | Se sube el nivel *Mobile*, que es el que usa la web: antes se veía peor que en el editor. |
| Detalle | Todo modelado por script en Blender, con bulones, rótulos y cantos biselados. El desgaste va en el color de vértice, sin texturas propias por modelo. |
