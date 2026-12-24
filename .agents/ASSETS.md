# ASSETS — Lista, pipeline y licencias

## Política
1. **Greybox primero:** todo objeto interactivo existe como primitivas de Unity con el pivot y collider correctos antes de modelarse.
2. Objetos **interactivos y protagonistas** → modelados a medida en **Blender** (vía scripts Python headless cuando sea posible).
3. **Ambientación, SFX, UI e íconos** → assets gratuitos permitidos (Kenney, Poly Haven, Quaternius, Freesound CC0, Google Fonts/OFL). Preferir **CC0**.
4. Toda pieza externa se registra en la tabla de licencias de abajo.

## Modelos a medida (Blender)
Todos salen de `Blender/scripts/`: una función `@asset` por modelo, que genera `SM_<nombre>.fbx`.

| Archivo | Modelos |
|---------|---------|
| `props_pump.py` | Bomba y motor (`PumpSkid`, `PumpCasing`), acople y su protector, brida, válvula esférica con palanca aparte, purga, manómetro con aguja aparte |
| `props_electrical.py` | Tablero, seccionador con palanca aparte, botonera, pulsador, piloto, caja de bornes |
| `props_loto.py` | Candado, etiqueta, bloqueo de válvula, estación LOTO |
| `props_people.py` | Casco, anteojos, guantes, gorra y protector auditivo |
| `props_room.py` | Cañerías de succión y descarga, chapas de identificación con sus soportes, postes y cadena, caja de repuestos, sello mecánico, muebles, herramientas, portón, luminaria, bandeja, matafuego |
| `loto_lib.py` | Utilidades: torneado (`lathe`), perfil extruido (`prism`), caño (`tube`), volumen orgánico (`loft`, `capsule`), texto en relieve, tornillos, biseles y exportación |

Pendiente: `SM_Key` (llave del candado).

## Reglas de exportación Blender → Unity
- Unidades métricas, escala 1.0; **1 BU = 1 m**.
- Pivots en el punto lógico de interacción (eje de la palanca, centro de la aguja, ojal del candado).
- Aplicar transforms antes de exportar. Export FBX: *Apply Scalings: FBX All*, *Forward: -Z*, *Up: Y*, *Apply Transform* ✓, sólo mesh (sin cámaras/luces), normales con *Smoothing: Face*.
- Nombres de objetos dentro del FBX en inglés (`Lever`, `Needle`, `Shackle`) para buscarlos desde scripts/prefabs.
- UVs: no hacen falta para los materiales `LotoSim/SurfaceLit` (proyectan la textura en metros). Sin UV2 mientras la luz sea en tiempo real; si se hornea, activar `generateSecondaryUV` en `ModelImportPostprocessor`.
- **Color de vértice "Wear"**: 0 en los cantos biselados y 1 en las caras. El shader lo usa para gastar la pintura en los bordes; lo marcan solos los biseles de `loto_lib`.
- **No cambiar** el nombre del FBX, de sus objetos ni de los materiales `M_GB_*`, ni mover los pivots: los prefabs dependen de eso.
- Presupuesto: props chicos < 5k tris; piezas protagonistas (bomba, motor, operador) < 30k. Medido en la web el 2026-12-24: unos 640k triángulos dibujados por cuadro, contando sombras y profundidad. Para Quest habrá que hacer versiones livianas.
- Ejecución (todos, o sólo los nombrados al final): `blender -b --factory-startup -P Blender/scripts/build_props.py -- Assets/_Project/Art/Models [Helmet Door ...]`.

## Audio necesario
| Clip | Fuente sugerida |
|------|-----------------|
| AMB_RoomHVAC, AMB_MotorHum | Freesound CC0 / Sonniss |
| SFX_SwitchLever, SFX_ValveTurn, SFX_BleedWater, SFX_WaterSpray | Freesound CC0 |
| SFX_PadlockClose/Open, SFX_TagAttach, SFX_LockoutAttach | Kenney Impact / Freesound |
| SFX_ButtonPress, SFX_TryoutClick, SFX_Spark, SFX_RadioSquelch | Kenney / Freesound |
| UI_Hover, UI_Click, UI_Ok, UI_Error, UI_StepComplete | Kenney Interface Sounds / UI Audio |

Formato en repo: `.wav` 44.1 kHz; import en Unity: SFX cortos *Decompress On Load*, ambientes *Streaming* (en WebGL todo se decodifica; mantener clips cortos y mono para 3D).

## Fuentes e íconos
- Fuente: **Inter** (SIL OFL) → TMP SDF con rango Latin + español (á é í ó ú ñ ¿ ¡ ü).
- Íconos: Kenney Game Icons / UI Pack (CC0) o set propio lineal.

## Personaje (`Art/Characters/`)
- `CH_Operator.fbx`: el operario de ModelosEmpresas (copia de `Hombre.fbx`), con esqueleto y las animaciones Idle_Neutral y Walk. Está fuera de `Art/Models` porque `ModelImportPostprocessor` les quita la animación a los de ahí.
- El FBX trae otras ropas y tres caras encimadas: en `PF_Operator` sólo quedan las piezas `Worker_*` con **una** cara (`Worker_Face`).
- Colores: `T_OperatorPalette`, un casillero por zona (piel, chaleco, casco…). Para otro uniforme alcanza con cambiar la paleta.

## Registro de licencias
| Asset | Autor / Fuente | Licencia | URL | Usado en |
|-------|----------------|----------|-----|----------|
| Barlow (Regular/SemiBold/Bold) | The Barlow Project Authors | SIL OFL 1.1 | https://github.com/jpt/barlow | UI (TMP SDF en `UI/Fonts`). Reemplaza a Inter |
| Kenney Impact Sounds / Interface Sounds | Kenney | CC0 | https://kenney.nl | SFX y UI en `Audio/SFX`, `Audio/UI` |
| Operador (`CH_Operator`) | Malla del proyecto Metaverso (propia); esqueleto y animaciones de Quaternius | CC0 | https://quaternius.com | `PF_Operator` |
| AMB_MotorHum, AMB_RoomHVAC | Propio (`Tools/audio/synth_loops.py`) | Propio | — | Ambiente |
| Modelos `SM_*` | Propio (`Blender/scripts/`) | Propio | — | Props de la sala |

Mantener este registro actualizado; se publica como *Créditos* en el menú.
