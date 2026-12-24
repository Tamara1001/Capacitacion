# STRUCTURE — Organización del proyecto

## Repo (raíz)
```
Capacitacion/
├─ .agents/                 Documentación para agentes (este directorio)
├─ Assets/
│  ├─ _Project/             TODO lo propio va acá
│  ├─ Settings/             URP assets y Volume profiles (de la plantilla; se dejan en su lugar)
│  ├─ TextMesh Pro/         TMP Essential Resources (ubicación que espera TMP)
│  └─ ThirdParty/           Assets externos sin modificar (Kenney, fuentes, etc.)
├─ Blender/                 Fuentes .blend y scripts de generación (LFS) — fuera de Assets
│  ├─ scripts/              *.py ejecutables con `blender -b -P`
│  └─ *.blend
├─ Builds/                  Salida de builds (ignorado por git)
├─ Packages/  ProjectSettings/
├─ CLAUDE.md                Puntero a .agents/ para agentes
└─ .gitattributes / .gitignore
```

## Assets/_Project
```
_Project/
├─ Art/
│  ├─ Models/        FBX exportados desde Blender (SM_*.fbx)
│  ├─ Materials/     M_*.mat (Greybox/M_GB_*.mat los genera `VisualStyleBuilder`)
│  ├─ Textures/      T_*.png (las genera `SurfaceTextures`)
│  ├─ Characters/    Personaje animado: CH_*.fbx, controlador AN_*, paleta y material
│  └─ Shaders/       SurfaceLit.shader (textura en metros + resaltado), Character.shader (paleta + resaltado)
├─ Audio/
│  ├─ SFX/  Ambience/  UI/
│  ├─ Mixer/         LotoSim.mixer
│  └─ Cues/          AC_*.asset (AudioCue)
├─ Data/
│  ├─ Procedures/    PROC_LOTO_P101.asset
│  ├─ Steps/         STEP_S0_EPP.asset … STEP_S7_Restore.asset
│  ├─ Dialogues/     DLG_WorkOrder, DLG_NotifyStop, DLG_NotifyRestore, DLG_OperatorIdle
│  ├─ Mistakes/      MISTAKES_P101.asset (catálogo de errores)
├─ Input/            LotoSim.inputactions (asignado como acciones project-wide)
├─ Prefabs/
│  ├─ Devices/       PF_ElectricalPanel (con PF_DisconnectSwitch), PF_PumpP101 (con PF_BallValve_V101/V102, PF_BleedValve, PF_PressureGauge, PF_PumpCasing), PF_ControlStation, PF_IdPlate
│  ├─ Loto/          PF_LotoStation, PF_PpeArea, PF_WorkOrder
│  ├─ Environment/   PF_Room, PF_Fixtures, PF_SparePump, PF_Operator, PF_OperatorDesk
│  ├─ Player/        PF_Player
│  └─ UI/            PF_HUD
├─ Scenes/
│  ├─ Boot.unity     Bootstrap de servicios (opcional, puede fusionarse con Menu)
│  ├─ Menu.unity
│  └─ PumpRoom.unity
├─ Scripts/
│  ├─ Runtime/       LotoSim.Runtime.asmdef
│  │  ├─ Core/ Interaction/ Devices/ Procedure/ Evaluation/ Guidance/ Player/ UI/ Audio/
│  ├─ Editor/        LotoSim.Editor.asmdef (validadores, menús de utilidad)
│  └─ Tests/
│     ├─ EditMode/   LotoSim.Tests.EditMode.asmdef
│     └─ PlayMode/   LotoSim.Tests.PlayMode.asmdef
└─ UI/
   ├─ Fonts/         TMP font assets
   └─ Sprites/       Íconos (EPP, candado, etiqueta…)
```

## Prefijos de assets
| Tipo | Prefijo | Ejemplo |
|------|---------|---------|
| Static mesh (FBX) | `SM_` | `SM_PumpCentrifugal.fbx` |
| Material | `M_` | `M_Metal_Blue.mat` |
| Textura | `T_` | `T_PaletteAtlas.png` |
| Prefab | `PF_` | `PF_LeverValve.prefab` |
| Shader Graph | `SG_` | `SG_GhostOutline.shadergraph` |
| AudioClip | `SFX_` / `AMB_` / `UI_` | `SFX_PadlockClose.wav` |
| AudioCue (SO) | `AC_` | `AC_ValveTurn.asset` |
| ScriptableObject de datos | `PROC_`, `STEP_`, `TASK_`, `HZ_`, `ITEM_` | `HZ_ClosedValvesWhileRunning.asset` |
| Sprite UI | `ICO_` | `ICO_Padlock.png` |
| Animation clip | `AN_` | `AN_LeverDown.anim` |
| Animator Controller | `ANC_` | `ANC_Operator.controller` |

## Escenas
- **Menu**: cámara cinemática sobre la sala (o fondo estático), menú principal, selección de modo, opciones.
- **PumpRoom**: Briefing (overlay), juego, pausa y reporte (overlays). Jerarquía raíz:
  ```
  --- SYSTEMS ---     (Bootstrap, GameFlow, ProcedureRunner, Assessment, Guidance, Audio)
  --- PLAYER ---
  --- ENVIRONMENT --- (Static, marcar Contribute GI)
  --- DEVICES ---     (P-101, DS-101, V-101…, con DeviceId)
  --- LOTO ---        (estación, sockets)
  --- NPC ---
  --- LIGHTING ---
  --- UI ---
  ```
- Build Settings: `Menu` (0), `PumpRoom` (1).

## Datos fuera de Assets
- `Blender/` contiene fuentes; nunca importar `.blend` directo en Unity (exportar FBX).
- Material de referencia (videos, PDFs) **no** se commitea; se linkea en REFERENCES.md.
