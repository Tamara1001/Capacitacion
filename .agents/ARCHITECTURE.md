# ARCHITECTURE — Sistemas de runtime

Objetivo: lógica de capacitación **desacoplada** del input y de la presentación, para que el port a VR sólo cambie la capa de interacción/locomoción y la UI de pantalla.

```
        Input (Desktop hoy / XR mañana)
                    │
     ┌──────────────▼──────────────┐
     │  Player: Locomotion +        │   IInteractor (DesktopInteractor / XRInteractor)
     │  Interactor + HandSlot/Kit   │
     └──────────────┬──────────────┘
                    │ Interact / Place / Take
     ┌──────────────▼──────────────┐
     │  World: Devices &            │   DisconnectSwitch, LeverValve, BleedValve,
     │  IsolationPoints & Sockets   │   PressureGauge, ControlStation, LotoSocket…
     └──────────────┬──────────────┘
                    │ SimEvent (DeviceStateChanged, ItemPlaced, …)
     ┌──────────────▼──────────────┐
     │  Procedure Runner            │◄── ProcedureDefinition (ScriptableObject)
     │  + Rules / Hazard checks     │
     └──────┬───────────────┬──────┘
            │               │
   ┌────────▼───┐   ┌───────▼────────┐
   │ Evaluation │   │ Guidance        │  (highlights, ghosts, avisos)
   └────────┬───┘   └───────┬────────┘
            └──────► UI (Tablet, HUD, Report) / Audio
```

## Módulos (namespaces `LotoSim.*`)

### Core
- `GameFlow`: máquina de estados `Boot → Menu → Briefing → Playing ⇄ Paused → Report`. Maneja carga de escenas.
- `SimEvents`: bus de eventos tipado y estático (`SimEvents.Publish<T>(T evt)` / `Subscribe<T>`). Eventos son `readonly struct`. Sin dependencias a UnityEngine más allá de lo mínimo.
- `SessionContext`: modo (`Guided`/`Assessment`), nombre del usuario, hora de inicio. Vive mientras dura la partida.
- `Services`: registro simple de servicios (`Services.Get<IAudioService>()`), poblado por un `Bootstrap` en la escena. **No** usar singletons sueltos.

### Interaction (clave para VR)
- `IInteractor`: quién interactúa. Expone `HeldItem`, `Hover`, eventos. Implementaciones: `DesktopInteractor` (raycast desde el centro de la cámara) ahora; `XRInteractorAdapter` (XR Interaction Toolkit) en v2.
- `IInteractable`: `CanInteract(IInteractor)`, `Interact(IInteractor)`, `GetPrompt()` → texto "Click: Cerrar válvula".
- `IHoverable`: para resaltado (`HoverHighlight`) y prompt.
- `SignalInteractable`: interacción configurable que levanta un *flag* y/o emite una *signal* y muestra un aviso (EPP, rótulos de identificación, herramientas).
- `LotoKit`: inventario de dispositivos LOTO (candado, etiqueta, bloqueo de válvula) + ítem seleccionado ("en mano") + llave. Desktop: barra inferior y teclas 1–3; VR: cinturón/caja.
- `LotoStation`: entrega el kit y lo recibe al final (sólo con todos los dispositivos de vuelta y tras el mantenimiento).
- `IHoldInteractable`: además del click, ofrece un gesto de mantener apretado (`TryGetHold` → texto, segundos y si el click corto hace otra cosa). Lo usan palancas, retiro de candados y trabajo en la bomba.
- `HandProtection`: qué guantes lleva puestos la persona (`HandPpe`); se toman en el locker y se cambian con `Cycle()`.
- `DialogueDefinition` (SO) + `DialogueSession` + `DialogueSource`: diálogos del operador según el paso o la tarea en curso (provisto por `DialogueSource.IsCurrentProvider`, para que Interaction no dependa de Procedure).
- `FormDefinition` (SO) + `FormSession` + `FormSource`: documentos que completa la persona (permiso, etiqueta). `FormSession.Answer(clave)` devuelve lo respondido.
- `Modal`: si hay un diálogo, un formulario o un corte a negro abierto. Lo consulta todo lo que lee input.
- **Regla:** ningún Device ni el Procedure lee `Mouse`/`Keyboard`. Sólo los `Desktop*` lo hacen, vía Input System actions.

### Devices (mundo)
- `Device` (base): `DeviceId` (ej. `DS-101`), estado, publica `DeviceStateChanged`.
- `ToggleDevice` → `DisconnectSwitch` (ON/OFF) y `Valve` (abierta/cerrada; succión, descarga y purga usan la misma clase). `PressureGauge` (lee `PumpSystem`), `ControlStation` + `ControlButton` (START/STOP), `PumpCasing`, `SealPart` y `CouplingGuard` (el cambio de sello).
- `WorkGate.TryAuthorize(tarea)`: se llama en **cada** acción del trabajo. Con una energía sin controlar corta a negro (`DangerCut`, en Core); si falta otro requisito, la acción no se hace.
- `VoltageTester` + `VoltagePoint` + `VoltageCheck` (puro, testeado): probar, medir y volver a probar el detector.
- `IsolationMonitor`: estado **actual** del aislamiento (`Hazard`: qué energía falta controlar) y comprobaciones hechas (`CheckBook`, puro, testeado). Cada comprobación tiene su regla: al sacar un candado o mover un punto se caen sólo las que dependían de él. Cualquier regla sobre "¿es seguro intervenir?" lo consulta a él, no al avance del procedimiento.
- `LotoSocket` (en el mismo GameObject del `Device`): apila bloqueo de válvula → candado → etiqueta; se retiran en orden inverso y el candado requiere la llave. El `Device` decide: con un ítem en mano, el click **coloca**; con la mano vacía, el click **prueba** la palanca bloqueada y mantener apretado **retira**; si está libre, mantener apretado **opera**.
- `PumpModel` (C# puro, testeado) + `PumpSystem` (MonoBehaviour): energizado = DS-101 en ON; en marcha = energizado y orden de marcha; 4 bar en marcha (6 con la descarga cerrada, 0,6 sin succión), 2.5 bar de línea con alguna válvula abierta, presión atrapada con ambas cerradas hasta purgar. Recalcula en `LateUpdate` para que los handlers vean el estado previo a la acción.

### Procedure
- `ProcedureDefinition` (SO): lista ordenada de `StepDefinition`.
- `StepDefinition` (SO): id (`S0`…`S8`), título, descripción (guiado), lista de `TaskDefinition`.
- `TaskDefinition` (clase serializable **dentro** del `StepDefinition`, no un asset aparte): id, texto, lista de `TaskCondition` (todas deben cumplirse) e ids a resaltar. `StepDefinition.Ordered` obliga a completar las tareas en orden.
- `TaskCondition` (struct plano editable en el Inspector): `DeviceState`, `SocketHas`, `SocketEmpty`, `PumpRunning/Stopped/Depressurized`, `CheckValid` (comprobación vigente en `IsolationMonitor`), `HandsPpe` (guantes puestos), `Flag` (hito persistente, `Signals.RaiseFlag`) y `Signal` (acción momentánea, `Signals.Emit`: sólo cuenta durante el paso en curso y, en pasos ordenados, después de la tarea anterior).
- `TaskDefinition.HoldUntilFlag`: vacío = la tarea queda hecha para siempre; un flag = tiene que seguir cumpliéndose hasta que se levante; `*` = hasta el final. No combinar con condiciones `Signal`: se reabriría sola. Si se rompe, `ProcedureProgress` vuelve a ese paso, olvida lo posterior y publica `StepReopened`.
- `ProcedureProgress` (C# puro, testeado contra un `IWorldState` falso) + `ProcedureRunner` (MonoBehaviour que implementa `IWorldState` y publica `StepStarted`, `TaskCompleted`, `ProcedureCompleted`).
- `HazardRule` (SO, **M2**): condición de peligro + severidad + mensaje (ej. "purga abierta con V-101 abierta").
- Las condiciones referencian dispositivos por **`DeviceId` string**, no por referencia de escena (los SO no pueden apuntar a objetos de escena). `DeviceRegistry` resuelve el id.

### Evaluation
- `MistakeCatalog` (SO, `Data/Mistakes/MISTAKES_P101`): id, severidad, título y explicación de cada error. Si un error tiene `TriggerSignal`, se detecta solo al emitirse esa señal (EPP equivocado, rótulo equivocado, mensaje incorrecto al operador).
- `HazardMonitor`: reglas por código que dependen del estado (corte bajo carga, válvula cerrada en marcha, purga presurizada, trabajo sin verificar, bloqueo retirado antes de tiempo, orden de válvulas, etiqueta sin candado, restablecimiento sin avisar, etc.). Corre en los handlers de eventos, antes del `LateUpdate` de la bomba.
- `AssessmentTracker`: registra cada tipo de error en un `MistakeRecord` (con `Count` si `CountsRepeats`), publica `MistakeMade` y, al completar el procedimiento o cortarlo con `FinishEarly()`, arma el `SessionReport` y publica `ReportReady`.
- `MistakeDefinition.Reaction`: lo que dice el operador ante ese error, con una frase para cada modo. En evaluación nunca da la solución.
- `SessionReport` (C# puro, testeado): puntaje 100 − 5 por menor − 20 por crítico (mín. 0); aprobado con ≥ 70, sin críticos y con el procedimiento completo.

### Guidance
- `HighlightTarget`: objeto resaltable; sin ids configurados su id es el nombre del GameObject (`DS-101`, `PPE-HELMET`…). Resalta con un pulso de `_EmissionColor` vía `MaterialPropertyBlock` (los materiales greybox tienen emisión habilitada en negro).
- `GuidanceController` (sólo modo guiado): resalta los `HighlightIds` de las tareas pendientes (en pasos ordenados, sólo la siguiente) con pulso + marcador flotante; muestra fantasmas (`LotoSocket.ShowGhost`) donde se puede colocar el ítem en mano; convierte `MistakeMade` en avisos con explicación. En modo evaluación no muestra nada de esto.
- `OperatorReactions` (globo de texto y caminata del operador: gira sólo el personaje, con el parámetro `Walking` del Animator) y `HazardEffects` (chispa única, agua por la purga) funcionan en los dos modos. El agua la dibuja `WaterStream`: el origen del objeto es la boca del caño y el hilo cae desde ahí. Si se mueve el pico de `SM_BleedValve`, hay que mover también `WaterDrip` y `WaterJet` en `PF_PumpP101`.

### Player
- `FirstPersonMotor` (CharacterController, WASD o flechas, Shift para caminar rápido, sin salto). Lee `Player/Move`; si llega en cero consulta `Keyboard.current` directamente (`UsedKeyboardFallback`) y, si tampoco hay teclas físicas, usa los caracteres tipeados (`UsedTextFallback`).
- `TextKeyBridge` (Interaction): para teclados que sólo envían **texto** (teclado virtual, streaming desde el celular, escritorio remoto). Ignora el texto si hay una tecla física presionada; si no, w/a/s/d generan pulsos de movimiento y el resto de los caracteres alimentan los atajos (`Typed('t')`, dígitos de slots/diálogo, 'r', 'p', Tab, Esc). Los atajos nuevos deben usar `acción.WasPressedThisFrame() || TextKeyBridge.Typed(...)`.
- `StationTeleport`: 5 estaciones (Locker, Estación LOTO, Tablero, Bomba, Operador); `T` abre el mapa y 1–5 saltan con fundido (`ScreenFade`). Mientras el mapa está abierto `OverlayMenu.IsOpen` bloquea el interactor.
- `DesktopLook` + `CursorControl`: mouse look con pointer lock (WebGL requiere click para capturar el cursor). Si el navegador no permite el lock (iframes restringidos, vistas embebidas), pasa a un modo de respaldo: la cámara sigue al mouse sin capturarlo y se puede mover e interactuar igual.

### UI
- `HudView` (screen-space): paso actual y tareas, crosshair, prompt, barra del kit, avisos apilados (hasta 3), viñeta de error, diálogo, mapa de estaciones, pausa con opciones.
- `BriefingView` (estado `Briefing` al entrar), `ReportView` (escucha `ReportReady`), `FadeView` (implementa `ScreenFade`), `MenuController` (escena Menu).
- Regla: un componente que escucha eventos **no** puede vivir en el panel que él mismo desactiva (vive en el canvas).
- `TabletView` (world-space, `Tab`): pasos, registro de bloqueo con firma (`SignRegister`) y orden de trabajo.
- `DangerCutView`: corte a negro con la explicación.
- Las vistas **sólo leen** estado y escuchan eventos; las acciones pasan por métodos de servicios.
- `InputDebugOverlay` (F3): estado del cursor, de las acciones y del teclado (teclas presionadas, entrada aplicada por el motor, posición). Primera herramienta ante "no me responde el teclado".

### Audio
- `AudioService` con `AudioCue` (SO: clips, volumen, pitch random, 2D/3D). Bus: Master/SFX/Ambiente/UI en un AudioMixer.

## Flujo de una acción (ejemplo)
1. `DesktopInteractor` hace raycast → `LeverValve V-102` es `IHoverable` → HUD muestra "Click: Cerrar válvula de descarga".
2. Click → `LeverValve.Interact()` anima la palanca y publica `DeviceStateChanged{V-102, Closed}`.
3. `PumpSystem` recalcula; `ProcedureRunner` evalúa: tarea "Cerrar V-102" ✓, reglas de peligro (¿bomba en marcha? → `MistakeMade`).
4. `GuidanceController` mueve el resaltado a V-101; `TabletView` tilda la tarea; `AudioService` reproduce el clic.

## Preparación para VR (v2)
- Instalar XR Interaction Toolkit + OpenXR; crear `XRInteractorAdapter` que implementa `IInteractor` y mapea `Pickable`/`LotoSocket` a `XRGrabInteractable`/`XRSocketInteractor`.
- `TabletView` se ancla a la muñeca; `HudView` se desactiva.
- `StationTeleport` → teleport anchors de XRI; `FirstPersonMotor` → continuous move provider.
- El Procedure, Devices, Evaluation y Guidance **no cambian**.

## Construcción de contenido por código
- `LotoSim/Datos/Regenerar procedimiento P-101` (`ProcedureDataBuilder`): genera pasos y diálogos desde el guion. Editar ahí y regenerar, o ajustar los assets a mano.
- **PumpRoom ya no se genera por código** (2026-12-24): se edita a mano y está hecha con prefabs de `Prefabs/`. `GreyboxSceneBuilder` queda como referencia y se niega a reconstruirla para no borrar ese trabajo. El menú (`MenuSceneBuilder`) sí se sigue generando.

## Testing
- Edit Mode tests (Unity Test Framework) para `ProcedureRunner`, condiciones, `HazardRule`s y `AssessmentTracker` usando un `PumpSystem` falso.
- Play Mode, sobre la escena real (valida escena + datos + lógica). `PumpRoomTestBase` trae los pasos bien hechos (`Equip`, `LockOutSwitch`, `Bleed`, `Work`…) para armar escenarios:
  - `ProcedureWalkthroughTests`: recorrido completo sin errores.
  - `MistakeCatalogTests`: un escenario por cada error del catálogo. Agregar un error sin su escenario hace fallar el test.
  - `UnsafePathTests`: atajos inseguros que no deben completar ni aprobar.
  - `ReachTests`: cada objeto que la guía resalta se puede apuntar desde algún lugar donde la persona entra parada.
  - `PlayerMovementTests`: con paso de tiempo fijo, para que no dependan de la velocidad de la PC.
