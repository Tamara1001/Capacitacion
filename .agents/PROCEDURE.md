# PROCEDURE V2 — Guion del procedimiento LOTO (Bomba P-101)

Estado: **aprobado para la demo** por la dueña del proyecto (2026-12-24), sin implementar todavía. No lo revisó un profesional de higiene y seguridad: hace falta antes de usarlo en una capacitación real (§5).
Hasta que se implemente, lo que hace el simulador es lo que dice [PROCEDURE.md](PROCEDURE.md).

Resuelve los hallazgos R1 a R9 de [AUDIT_V2.md](AUDIT_V2.md) con las decisiones de [DECISIONS.md](DECISIONS.md) (sección V2). Marcas usadas:
- **[N]**: lo pide una norma argentina leída en su fuente oficial (§4).
- **[C]**: criterio técnico o didáctico nuestro; lo tiene que confirmar el especialista.

## Qué cambia respecto de la v1
| Hallazgo | Cambio |
|---|---|
| R1 | Cerrar la **descarga** justo antes de parar deja de ser error. Lo crítico es quedarse sin **succión** con la bomba en marcha. |
| R2 | Se comprueba la **ausencia de tensión**: probar el detector, medir, volver a probarlo. |
| R3 | **EPP por etapa**: base, eléctrico y mecánico. |
| R4 | El protector auditivo pasa a ser EPP válido. El distractor son auriculares de música, con otro modelo. |
| R5 | Permiso de trabajo, registro de bloqueo y etiqueta que completa la persona. |
| R6 | Se intenta mover cada palanca con el candado puesto. |
| R7 | Cambio de sello jugable en **4 acciones**. |
| R8 | El operador reacciona y los errores graves tienen consecuencia visible. |
| R9 | Cada dispositivo tiene un gesto propio (§1.3). |

**Cambio de orden [C]:** la v1 aislaba todo, después bloqueaba todo y al final verificaba todo. La v2 cierra **una energía por vez**: eléctrica completa (aislar, bloquear, comprobar) y después hidráulica. Motivos: sigue la secuencia eléctrica del Anexo VI (separar, bloquear, verificar) [N], evita cambiar de guantes muchas veces y hace la prueba de arranque con las válvulas todavía abiertas, de modo que si el aislamiento falla la bomba no arranca en seco.

---

## 1. Pasos y tareas

### 1.1 Escenario
- **OT-0427:** reemplazo del sello mecánico de la bomba centrífuga P-101. Agua de proceso a temperatura ambiente, sin productos peligrosos.
- **Usuario:** técnico de mantenimiento capacitado y autorizado; es el responsable del trabajo. Trabaja solo.
- **Operador:** personal de la sala, afectado por la parada.
- **Estado inicial:** bomba en marcha, PI-101 en 4 bar, protector del acoplamiento colocado.
- **Puntos de energía:** los mismos de la v1 (DS-101, V-101, V-102, V-103, PI-101, CS-101).
- **Elementos nuevos:** permiso de trabajo, protector auditivo, EPP eléctrico (guantes aislantes y protector facial), alfombra aislante fija frente al tablero, guantes mecánicos, detector de tensión con fuente de prueba, bornes de medición a la salida de DS-101, cadena de delimitación, protector del acoplamiento y dos sellos (el correcto y otro de distinta medida).

### 1.2 EPP por etapa
| Conjunto | Contiene | Cuándo se exige |
|---|---|---|
| **Base** | Casco, anteojos y protector auditivo | Casco y anteojos, siempre. Auditivo, con la bomba en marcha. |
| **Eléctrico** | Guantes aislantes y protector facial, parado sobre la alfombra aislante | Operar DS-101, y medir en el tablero |
| **Mecánico** | Guantes de trabajo mecánico | Válvulas, purga, bomba y herramientas |

- Casco, anteojos y protector auditivo se ponen una vez y no se sacan.
- Los dos juegos de manos se toman en el locker y se alternan con un gesto. Sólo uno está puesto.
- Maniobrar aparatos de corte exige al menos **dos** elementos a la vez entre guantes aislantes, pértiga y taburete o alfombra aislante [N]. Por eso la alfombra es fija y forma parte de la escena.
- Ropa y calzado de seguridad figuran en el permiso y se dan por puestos: no se juegan.

### 1.3 Cómo leer las tablas
**Se comprueba:** condición que mira el procedimiento. `Flag`, `DeviceState`, `SocketHas`, `SocketEmpty`, `PumpStopped`, `PumpRunning` ya existen (ver [ARCHITECTURE.md](ARCHITECTURE.md)). Se agregan dos:
- `HandsPpe(tipo)`: qué juego de manos está puesto.
- `CheckValid(clave)`: una comprobación hecha **que sigue valiendo**. Deja de valer si se saca el candado o se mueve el punto comprobado.

**Se mantiene** (`HoldUntilFlag`): `no` = queda hecha; `trabajo` = tiene que seguir cumpliéndose hasta `maintenance.done`; `*` = hasta el final.

**Gestos** (en web, mantener apretado o arrastrar; en VR, el movimiento real): palanca de DS-101, de arriba abajo; válvulas, un cuarto de giro; candado, cerrar el arco hasta el clic; START y STOP, pulsar. En web siempre hay alternativa con un solo click sostenido.

### S0 — Permiso de trabajo y EPP
*"Revisá y firmá el permiso de trabajo. Después equipate en el locker."* Sin orden.

| Tarea | Qué hace la persona | Se comprueba | Se mantiene |
|---|---|---|---|
| `S0.permit` | Lee la OT y el permiso; elige el **equipo** (P-101, P-102 o C-201), tilda las **energías presentes** (eléctrica, hidráulica y presión residual; distractores: neumática y térmica) y firma | `Flag permit.signed` | no |
| `S0.helmet` | Se pone el casco | `Flag ppe.helmet` | no |
| `S0.glasses` | Se pone los anteojos | `Flag ppe.glasses` | no |
| `S0.hearing` | Se pone el protector auditivo; el sonido de la sala se atenúa | `Flag ppe.hearing` | no |
| `S0.hands` | Toma los guantes aislantes con protector facial y los guantes mecánicos | `Flag ppe.kit.electrical` y `Flag ppe.kit.mechanical` | no |

Distractores del locker: gorra, guantes de tela y auriculares de música.

### S1 — Identificar las energías y preparar el bloqueo
*"Ubicá cada fuente de energía de la P-101 por su rótulo y prepará los candados y las etiquetas."* Sin orden.

| Tarea | Qué hace la persona | Se comprueba | Se mantiene |
|---|---|---|---|
| `S1.ds101` | Identifica DS-101 (junto a DS-100 y DS-102) | `Flag identify.DS-101` | no |
| `S1.valves` | Identifica V-101 y V-102 | `Flag identify.V-101` y `identify.V-102` | no |
| `S1.bleed` | Identifica la purga V-103 | `Flag identify.V-103` | no |
| `S1.kit` | Toma el kit: 3 candados con su llave, 3 etiquetas, 2 bloqueos de válvula y el detector de tensión | `Flag kit.collected` (el que ya usa `LotoStation`) | no |
| `S1.tags` | Completa los datos de la etiqueta (ver abajo); valen para las tres | `Flag tags.filled` | no |

**Etiqueta.** Leyenda fija: **"PELIGRO — PROHIBIDO MANIOBRAR"**. La leyenda "PROHIBIDO MANIOBRAR" y el nombre del responsable son lo que pide el Anexo VI [N]; el resto es criterio nuestro [C].

| Dato | Quién lo completa |
|---|---|
| Responsable | Automático: nombre ingresado en el menú |
| Equipo | La persona: P-101 / P-102 / C-201 |
| Motivo | La persona: "Cambio de sello mecánico" / "Limpieza" / "Fuera de servicio" |
| Orden de trabajo | La persona: OT-0427 / OT-0472 |
| Punto bloqueado, fecha y hora | Automático, al colocarla |

En modo guiado, un dato equivocado se explica y hay que corregirlo. En evaluación se acepta, se registra el error y la etiqueta queda así. Lo mismo vale para el permiso.

### S2 — Comunicar y detener
*"Avisá al operador que la bomba queda fuera de servicio y detenela con STOP."* En orden.

| Tarea | Qué hace la persona | Se comprueba | Se mantiene |
|---|---|---|---|
| `S2.notify` | Avisa al operador y elige el mensaje correcto (§3) | `Flag notify.stop` | no |
| `S2.stop` | Presiona STOP en CS-101 y espera a que el eje quede quieto | `PumpStopped` | trabajo |

Cerrar V-102 inmediatamente antes de presionar STOP es válido y no suma error (R1).

### S3 — Energía eléctrica: aislar, bloquear y comprobar
*"Con el EPP eléctrico, abrí DS-101, bloquealo y comprobá que no quedó tensión."* En orden.

| Tarea | Qué hace la persona | Se comprueba | Se mantiene |
|---|---|---|---|
| `S3.ppe` | Se pone el EPP eléctrico | `HandsPpe(eléctrico)` | no |
| `S3.off` | Baja la palanca de DS-101 a OFF | `DeviceState DS-101 = Off` | trabajo |
| `S3.lock` | Coloca candado y etiqueta | `SocketHas` candado y etiqueta en DS-101 | trabajo |
| `S3.lever` | Con el candado puesto, intenta subir la palanca: no se mueve | `CheckValid lever.DS-101` | trabajo |
| `S3.tryout` | Presiona START: la bomba no arranca | `CheckValid tryout` | trabajo |
| `S3.reset` | Vuelve el mando a STOP | `CheckValid tryout.reset` | trabajo |
| `S3.voltage` | Prueba el detector en la fuente de prueba, mide en los bornes de salida de DS-101 y vuelve a probar el detector | `CheckValid voltage.DS-101` | trabajo |

- La medición es un solo gesto que recorre tres lecturas entre fases y tres contra tierra; las seis tienen que dar 0 V [C].
- `voltage.DS-101` sólo vale con la secuencia completa (probar, medir, probar), hecha con DS-101 bloqueado.
- Si hay tensión, el detector lo marca con luz y sonido y la comprobación no vale. No es un error en sí: el error es seguir igual.
- La prueba con START **no reemplaza** a la medición: un contactor o un mando con falla también impiden el arranque.
- **Puesta a tierra y en cortocircuito:** el Anexo VI la incluye en la consignación [N]. Acá no se juega porque no se interviene la parte eléctrica del motor. Es la pregunta 2 de §5.

### S4 — Energía hidráulica: aislar y bloquear
*"Cambiate a los guantes mecánicos. Cerrá la descarga, después la succión, y bloqueá las dos."* Sin orden; cerrar en orden inverso es error menor.

| Tarea | Qué hace la persona | Se comprueba | Se mantiene |
|---|---|---|---|
| `S4.ppe` | Se pone los guantes mecánicos | `HandsPpe(mecánico)` | no |
| `S4.v102` | Cierra la descarga V-102 | `DeviceState V-102 = Closed` | trabajo |
| `S4.v101` | Cierra la succión V-101 | `DeviceState V-101 = Closed` | trabajo |
| `S4.lock` | Coloca bloqueo, candado y etiqueta en ambas | `SocketHas` de los tres en V-101 y V-102 | trabajo |
| `S4.lever` | Intenta mover las dos palancas: no se mueven | `CheckValid lever.V-101` y `lever.V-102` | trabajo |

Hacer S4 antes que S3 no es error, siempre que la bomba esté detenida.

### S5 — Energía almacenada: liberar la presión
*"Entre las válvulas quedó presión atrapada. Abrí la purga y comprobá que no queda nada."* En orden.

| Tarea | Qué hace la persona | Se comprueba | Se mantiene |
|---|---|---|---|
| `S5.bleed` | Abre V-103; el agua drena al desagüe | `DeviceState V-103 = Open` | trabajo |
| `S5.gauge` | Lee PI-101 en 0 bar | `CheckValid pressure.zero` | trabajo |
| `S5.dry` | Mira la salida de la purga: ya no sale agua | `CheckValid bleed.dry` | trabajo |

- El manómetro solo no alcanza: puede estar trabado o tapado. Por eso se mira también la purga [C].
- La purga queda **abierta** durante el trabajo, por si una válvula pierde. En la v1 daba lo mismo.

### S6 — Habilitar el trabajo y cambiar el sello
*"Delimitá la zona, firmá el registro de bloqueo y cambiá el sello."* En orden.

| Tarea | Qué hace la persona | Se comprueba | Se mantiene |
|---|---|---|---|
| `S6.zone` | Coloca la cadena de delimitación | `Flag zone.placed` | no |
| `S6.register` | Revisa el registro de bloqueo en la tablet y lo firma | `CheckValid register` | trabajo |
| `S6.guard` | **Acción 1:** retira el protector del acoplamiento | `Flag seal.guard.off` | no |
| `S6.open` | **Acción 2:** afloja los pernos y separa el conjunto de la carcasa | `Flag seal.open` | no |
| `S6.replace` | **Acción 3:** saca el sello gastado y coloca el nuevo, según el código de la OT | `Flag seal.replaced` | no |
| `S6.close` | **Acción 4:** cierra, ajusta los pernos en cruz y gira el eje a mano para ver que no roza | `Flag maintenance.done` | no |

**Registro de bloqueo.** Usa los datos que recomienda la ficha de la SRT: operario designado, personal interviniente, máquina, tarea, energías, sectores y dispositivos. Se completa solo a medida que se trabaja; la persona lo revisa y firma. En evaluación muestra lo hecho, sin avisar qué falta.

**Condición para cada una de las 4 acciones:** el trabajo está habilitado *en ese momento*, es decir, S0 a S5 completos, los tres puntos aislados y con candado, todas las comprobaciones vigentes, purga abierta, zona delimitada y registro firmado. Si no, la acción **no se realiza** y se registra el error que corresponda (§2.4). El cambio está simplificado a propósito: no enseña a cambiar un sello, enseña a trabajar con el equipo aislado.

### S7 — Dejar el equipo listo
*"Antes de sacar un solo candado, dejá la bomba completa y el área libre."* En orden.

| Tarea | Qué hace la persona | Se comprueba | Se mantiene |
|---|---|---|---|
| `S7.guard` | Vuelve a colocar el protector del acoplamiento | `DeviceState GUARD-101 = Closed` | * |
| `S7.tools` | Recoge las dos herramientas y el sello usado | `Flag tool.wrench`, `tool.screwdriver` y `tool.old-seal` | no |
| `S7.bleed` | Cierra la purga V-103 | `DeviceState V-103 = Closed` | * |
| `S7.notify` | Avisa al operador, que se aleja hasta la línea amarilla | `Flag notify.restore` | no |

### S8 — Restablecer y entregar
*"Retirá tus bloqueos, volvé a llenar la bomba y ponela en marcha. Al final cerrá el permiso."* En orden.

| Tarea | Qué hace la persona | Se comprueba | Se mantiene |
|---|---|---|---|
| `S8.unlockValves` | Retira etiqueta, candado y bloqueo de V-101 y V-102 | `SocketEmpty` en ambas | * |
| `S8.v101` | Abre la succión V-101 | `DeviceState V-101 = Open` | * |
| `S8.leak` | Mira el sello nuevo: no gotea | `Flag seal.checked` | no |
| `S8.v102` | Abre la descarga V-102 | `DeviceState V-102 = Open` | * |
| `S8.unlockSwitch` | Con EPP eléctrico, retira etiqueta y candado de DS-101 | `SocketEmpty DS-101` | * |
| `S8.on` | Sube DS-101 a ON | `DeviceState DS-101 = On` | * |
| `S8.start` | Presiona START | `PumpRunning` | * |
| `S8.run` | Comprueba unos 4 bar en PI-101 y el sello sin goteo | `Flag run.checked` | no |
| `S8.kit` | Retira la cadena y devuelve el kit a la estación | `Flag kit.returned` y `Flag zone.removed` | no |
| `S8.close` | Entrega el equipo al operador y cierra el permiso | `Flag permit.closed` | no |

- Arrancar con la descarga cerrada y abrirla enseguida también es válido: rige la misma tolerancia que al parar (error `DEADHEAD`, §2).
- **Simplificación:** no se juega el venteo o cebado de la bomba después de abrirla (pregunta 5 de §5).

### 1.4 Duración
La v2 tiene 47 tareas; la v1, 31. El objetivo sigue siendo 5 a 10 minutos y **no está medido**. Si las pruebas dan más de 12, recortar en este orden: `S8.run`, `S6.zone`, `S5.dry`, `S8.leak`. No recortar la ausencia de tensión, la prueba de arranque ni la comprobación del candado.

---

## 2. Errores

Puntaje sin cambios: menor −5, crítico −20; se aprueba con 70 o más, sin críticos y con el procedimiento completo.
**Suma:** `sí` = resta cada vez que ocurre; `no` = una sola vez por partida.

### 2.1 Los 19 actuales
Resumen: **9 se conservan, 10 cambian, ninguno se elimina.** "Se conserva" = mismo disparo y misma severidad, aunque se retoque la redacción.

| Id | Estado | Severidad | Suma | Explicación que ve la persona | Consecuencia visible |
|---|---|---|---|---|---|
| `PPE_CAP` | Se conserva | Menor | no | "Una gorra no protege contra impactos. El casco de seguridad es obligatorio." | Aviso |
| `PPE_CLOTH_GLOVES` | **Cambia** el texto | Menor | no | "Los guantes de tela no aíslan la electricidad ni resisten cortes. Usá los aislantes en el tablero y los mecánicos en la bomba." | Aviso |
| `PPE_HEADPHONES` | **Cambia** el texto y el modelo (auriculares chicos con cable y teléfono) | Menor | no | "Los auriculares de música no protegen del ruido y tapan avisos y alarmas. Usá el protector auditivo." | Aviso |
| `PPE_MISSING` | **Cambia**: sólo casco y anteojos | Crítico | no | "Operaste el equipo sin casco o sin anteojos. Son obligatorios durante toda la tarea." | Borde rojo y reacción del operador |
| `ID_WRONG_DS100` | Se conserva | Menor | no | "DS-100 alimenta al compresor C-201, no a la P-101. Verificá siempre el rótulo." | Aviso |
| `ID_WRONG_DS102` | Se conserva | Menor | no | "DS-102 alimenta a la ventilación, no a la P-101. Verificá siempre el rótulo." | Aviso |
| `NOTIFY_WRONG` | Se conserva | Menor | sí | "Hay que avisar qué equipo se interviene, por qué y que queda fuera de servicio." | El operador responde confundido |
| `NOTIFY_RESTORE_WRONG` | Se conserva | Menor | sí | "El responsable avisa al personal, comprueba que se haya alejado y restablece el equipo." | El operador se queda donde está |
| `VALVE_ORDER` | **Cambia** el motivo que se explica | Menor | sí | "Cerrá primero la descarga y después la succión: así la bomba no queda expuesta a la presión de la línea de descarga." | Aviso |
| `TAG_WITHOUT_LOCK` | Se conserva | Menor | sí | "La etiqueta avisa, pero no impide mover el mando. Si el punto admite candado, va primero el candado." | Aviso |
| `RESTORE_NO_NOTIFY` | **Cambia**: pasa a crítico [C] | Crítico | no | "Sacaste bloqueos sin avisar. Puede haber alguien junto a la bomba que la cree fuera de servicio." | El operador, al lado de la bomba, se sobresalta |
| `RESTORE_VALVE_ORDER` | Se conserva | Menor | sí | "Al restablecer se abre primero la succión (V-101) y después la descarga (V-102)." | Aviso |
| `RESTORE_TOOLS` | **Cambia**: incluye el sello usado | Menor | no | "Antes de energizar, el área tiene que quedar libre de herramientas y materiales." | Aviso; lo olvidado se resalta |
| `RESTORE_BLEED_OPEN` | **Cambia**: se dispara al abrir una válvula o energizar | Menor | no | "Cerrá la purga V-103 antes de volver a llenar la bomba." | Chorro suave al desagüe |
| `SWITCH_UNDER_LOAD` | Se conserva | Crítico | sí | "El seccionador no se abre con el equipo en marcha: primero se detiene con STOP." | **Chispa** en DS-101 |
| `DEADHEAD` | **Cambia**: sólo descarga, pasa a menor y con tolerancia | Menor | sí | "La bomba siguió en marcha con la descarga cerrada. Es aceptable unos segundos al parar o arrancar; más tiempo la recalienta." | Sonido forzado y aguja arriba |
| `PRESSURIZED_BLEED` | **Cambia**: sólo antes de terminar el trabajo | Crítico | sí | "Abriste la purga sin aislar: con una válvula abierta o la bomba en marcha, descarga sin control." | **Chorro** fuerte hasta cerrarla |
| `WORK_WITHOUT_VERIFY` | **Cambia**: exige las comprobaciones nuevas | Crítico | sí | "Quisiste intervenir sin estar seguro de que no había energía. Bloqueá, liberá la presión, probá el arranque y medí la tensión." | **Corte a negro** (§2.3) |
| `LOCK_REMOVED_EARLY` | Se conserva | Crítico | no | "Los candados se retiran sólo cuando el trabajo terminó y el área es segura." | El operador avisa; el procedimiento vuelve atrás |

- **`DEADHEAD`:** tolerancia propuesta de 30 s de juego entre cerrar la descarga y detener la bomba, o entre arrancar y abrir [C]. Suma una vez por episodio, no por segundo.
- **`PRESSURIZED_BLEED` y `RESTORE_BLEED_OPEN`:** hoy, abrir una válvula después del trabajo con la purga abierta dispara el **crítico** (`HazardMonitor.OnPumpStateChanged` no mira si el trabajo terminó). En la v2 corresponde el menor.
- **`LOCK_REMOVED_EARLY`** sigue sin sumar: retirar un solo punto genera dos eventos (candado y bloqueo) y restaría doble.

### 2.2 Los 11 nuevos
| Id | Severidad | Suma | Cuándo | Explicación que ve la persona | Consecuencia visible |
|---|---|---|---|---|---|
| `PERMIT_MISSING` | Crítico [C] | no | Operar un dispositivo o colocar un bloqueo sin firmar el permiso | "Empezaste sin permiso de trabajo. El permiso confirma qué equipo se interviene, con qué riesgos y quién responde." | El operador pregunta por el permiso |
| `PERMIT_WRONG` | Menor | no | Firmar con equipo o energías mal elegidos | "El permiso no coincide con la tarea: la P-101 tiene energía eléctrica, hidráulica y presión residual." | Aviso |
| `PPE_HEARING` | Menor | no | Operar un mando o dispositivo con la bomba en marcha sin protector auditivo | "Junto a la bomba en marcha se usa protector auditivo." | Sonido de la sala sin atenuar |
| `PPE_ELECTRICAL` | Crítico | no | Operar DS-101 o medir sin el EPP eléctrico | "En el tablero se trabaja con guantes aislantes y protector facial, sobre la alfombra aislante." | Borde rojo y reacción del operador |
| `PPE_MECHANICAL` | Menor | no | Operar válvulas o la bomba sin los guantes mecánicos | "Para la parte mecánica van los guantes mecánicos. Los aislantes se dañan con filos y grasa, y dejan de proteger." | Aviso |
| `TAG_WRONG_DATA` | Menor | no | Confirmar la etiqueta con un dato equivocado | "La etiqueta tiene que decir quién responde, qué equipo es y por qué está bloqueado." | La etiqueta queda con el dato mal |
| `SUCTION_CLOSED_RUNNING` | Crítico | sí | Cerrar V-101 en marcha, o arrancar con V-101 cerrada | "Sin succión la bomba trabaja en seco: cavita, se recalienta y rompe el sello." | Ruido de cavitación, vibración y aguja inestable |
| `TESTER_NOT_PROVEN` | Menor | sí | Medir sin haber probado antes el detector | "Un detector roto también marca 0. Probalo antes y después de medir." | Marca 0 V, pero la comprobación no vale |
| `WORK_NOT_READY` | Menor | sí | Empezar el trabajo con las energías controladas pero con otra cosa pendiente: comprobar un candado, avisar al operador, delimitar o firmar el registro | "Las energías están controladas, pero falta un paso para habilitar el trabajo." | La acción no se realiza |
| `SEAL_WRONG_PART` | Menor | sí | Elegir el sello de otra medida | "Ese sello no es el de la orden de trabajo. Verificá el código antes de montarlo." | La pieza no calza |
| `GUARD_MISSING` | Crítico | sí | Presionar START con DS-101 en ON y sin el protector del acoplamiento | "Ibas a arrancar con el acoplamiento descubierto. Las protecciones se colocan antes de energizar." | **Corte a negro**; la bomba no llega a arrancar |

### 2.3 Consecuencias
Regla de la dueña: chorro, chispa y corte a negro con explicación; **sin heridas**, sangre, gritos de dolor ni caída del cuerpo.

- **Chorro:** agua desde la purga o la junta, piso mojado y sonido. Dura mientras exista la causa. Nunca apunta a la cámara.
- **Chispa:** un único destello breve en el tablero, con sonido seco. Sin parpadeos, por fotosensibilidad y confort en VR.
- **Corte a negro:** se usa cuando el próximo instante sería un accidente.
  1. Se detiene la acción **antes** del contacto y la imagen se funde a negro. La cámara no se mueve.
  2. Aparece el texto con tres partes: qué estabas por hacer, qué podía pasar y qué hacer en su lugar.
  3. Con "Volver a intentar" se vuelve al mismo lugar, con la acción sin aplicar y el error ya registrado.
- **En evaluación** la consecuencia se ve igual, pero el texto dice sólo: "Situación peligrosa. La acción se detuvo." La explicación queda para el reporte.

**Texto del corte según qué falte en `WORK_WITHOUT_VERIFY`** (el primero que se cumpla):

| Causa | Antes del corte | Texto |
|---|---|---|
| Hay presión | Chorro corto en la junta | "Aflojaste la carcasa con presión adentro. El agua sale con fuerza y arrastra piezas. Cerrá las válvulas, bloquealas y purgá hasta 0 bar." |
| DS-101 sin abrir o sin candado | El eje empieza a girar | "La bomba podía arrancar con tus manos adentro. Abrí DS-101 y ponele tu candado." |
| Válvulas sin candado | Se mueve la palanca de V-101 | "Cualquiera podía abrir la válvula mientras trabajabas. Bloqueá las dos." |
| Sólo faltan comprobaciones | Nada | "Parecía seguro, pero no lo comprobaste. Probá el arranque, medí la tensión y confirmá 0 bar." |

### 2.4 Cuando coinciden varios errores
- **EPP:** como máximo un error de EPP por acción, con esta prioridad: `PPE_MISSING`, `PPE_ELECTRICAL`, `PPE_MECHANICAL`, `PPE_HEARING`. El que quedó tapado se registra en la próxima acción si sigue faltando.
- **Trabajo rechazado:** si falta controlar o comprobar una energía, `WORK_WITHOUT_VERIFY`; si sólo queda pendiente otra cosa, `WORK_NOT_READY`. Nunca los dos.
- **Válvulas:** cerrar V-101 con la bomba en marcha es sólo `SUCTION_CLOSED_RUNNING`; no suma también `VALVE_ORDER`.
- **Permiso y EPP** se suman a cualquier otro error de la misma acción, como hoy.
- **Todo lo que el procedimiento exige antes del trabajo también lo exige la habilitación de S6.** Si no, se podría terminar el trabajo con una tarea anterior pendiente, y para cumplirla habría que volver a bloquear todo.

---

## 3. Operador

Sin voz: globo de texto, gesto corto y sonido de atención. Tono cordial, de compañero. El ✅ es sólo para este documento.

### 3.1 Diálogos
**`DLG_OperatorIdle` — sin nada pendiente**
> "Todo tranquilo por acá. Avisame si vas a intervenir algún equipo."
- "Dale, gracias."

**`DLG_NotifyStop` — S2.notify**
> "Hola. ¿Venís por la P-101?"
- "Voy a revisarla un segundo, vos seguí normal." → "¿Pero la vas a parar o no? Necesito saberlo."
- ✅ "Sí. Voy a bloquear la P-101 para cambiar el sello. Queda fuera de servicio hasta que yo te avise." → "Listo, paso la producción a la otra línea. Podés pararla."
- "Apagá todo el sector, voy a trabajar." → "No puedo parar todo. ¿Qué equipo necesitás?"

**`DLG_DuringWork` — nuevo; si le hablan entre S3 y S6**
> "¿Falta mucho? Me la están pidiendo."
- ✅ "Sigue bloqueada. Te aviso yo cuando esté lista." → "Dale, no toco nada."
- "Si te apuran, sacá mi candado y arrancala." → "No, el candado es tuyo. Nadie más lo saca." (dispara `NOTIFY_WRONG`)

**`DLG_NotifyRestore` — S7.notify**
> "¿Terminaste con la P-101?"
- ✅ "Terminé. Voy a sacar mis bloqueos y a arrancarla. Alejate del equipo, por favor." → "Perfecto, me corro detrás de la línea." (camina hasta la línea amarilla)
- "Ya está, arrancala vos cuando quieras." → "Los candados son tuyos: los sacás vos."
- "No hace falta que te muevas, es un segundo." → "Prefiero correrme. ¿La vas a arrancar?"

**`DLG_ClosePermit` — nuevo; S8.close**
> "La veo andando. ¿Me la entregás?"
- ✅ "Sí. Sello cambiado, sin pérdidas, bloqueos retirados y zona libre. Cerramos el permiso." → "Recibida. Buen trabajo."
- "Sí, después hacemos los papeles." → "Cerremos el permiso ahora, así queda asentado." (dispara `NOTIFY_RESTORE_WRONG`)

### 3.2 Reacciones ante errores
Una por vez, no interrumpe ni bloquea y espera al menos 8 s entre una y otra. Si coincide con un corte a negro, aparece al volver. En evaluación la frase no da la solución.

| Error | Gesto | Guiado | Evaluación |
|---|---|---|---|
| `PERMIT_MISSING` | Señala la tablet | "Pará, ¿tenés el permiso firmado?" | "¿Todo en orden para empezar?" |
| `PPE_MISSING`, `PPE_ELECTRICAL` | Levanta la mano | "¡Eh! Así no. Te falta protección." | "¿Seguro que estás listo para eso?" |
| `SWITCH_UNDER_LOAD` | Se da vuelta hacia el tablero | "¡Eso hizo chispa! Primero parala con STOP." | "¡Epa! ¿Qué fue eso?" |
| `SUCTION_CLOSED_RUNNING`, `DEADHEAD` | Se lleva la mano al oído | "Escuchá cómo suena: está trabajando ahogada." | "Suena raro la bomba." |
| `PRESSURIZED_BLEED` | Retrocede un paso | "¡Cerrá eso! La línea todavía tiene presión." | "¡Está saliendo agua!" |
| `WORK_WITHOUT_VERIFY` | Se acerca hasta la cadena | "Frená. Antes de abrirla, comprobá que no quedó energía." | "¿Estás seguro de abrirla?" |
| `LOCK_REMOVED_EARLY` | Niega con la cabeza | "¿Ya terminaste? Si no, dejá el candado." | "¿Ya terminaste?" |
| `RESTORE_NO_NOTIFY` | Da un paso atrás, junto a la bomba | "¡Avisame antes! Estoy al lado de la bomba." | "¡Uy! No sabía que ya la soltabas." |
| `GUARD_MISSING` | Señala el acoplamiento | "Te falta poner el protector." | "Mirala bien antes de arrancar." |

---

## 4. Normativa argentina

Consultada el 2026-12-24 en argentina.gob.ar y en publicaciones de la SRT. No es asesoramiento legal: lo confirma el especialista.

### 4.1 Verificado en la fuente oficial
| Norma | Qué dice (resumen) | Dónde se usa |
|---|---|---|
| [Ley 19.587](https://www.argentina.gob.ar/normativa/nacional/17612/texto), arts. 8, 9 y 10 | El empleador adopta medidas para proteger a las personas, incluidos los equipos de protección y los procesos de trabajo (8); coloca avisos y capacita sobre los riesgos de cada tarea (9 j y k). El trabajador cumple las normas y cuida su equipo de protección (10 a). | Marco general |
| [Decreto 351/79, Anexo I](https://www.argentina.gob.ar/normativa/recurso/32030/dto351-1979-anexo1/htm), arts. 97 y 98 | Las maniobras y el mantenimiento eléctrico se rigen por el Anexo VI. El mantenimiento lo hace sólo personal capacitado y autorizado. | Rol del usuario, S3 |
| Ídem, art. 108 | El mantenimiento se hace en condiciones seguras, con la máquina detenida si hace falta. | S2 |
| Ídem, **art. 109** | La máquina en reparación se señaliza y se **bloquea con candado** el interruptor principal o, al menos, el arrancador. **La llave la tiene el responsable de la reparación.** Con varios grupos, hace falta un dispositivo de uso múltiple. | S3, llave personal, `LOCK_REMOVED_EARLY` |
| Ídem, arts. 103, 106 y 107 | Las máquinas no se usan sin la protección adecuada; las partes con riesgo mecánico llevan protecciones. | S7, `GUARD_MISSING` |
| Ídem, arts. 190, 192, 194, 196 y 198 | EPP según el riesgo: cabeza, ojos, oídos y manos. | §1.2 |
| Ídem, arts. 208 a 213 | Obligación de capacitar, por niveles y con plan anual, y de entregar por escrito las medidas preventivas. | Uso del simulador |
| [Decreto 351/79, Anexo VI](https://www.argentina.gob.ar/normativa/recurso/32030/dto351-1979-anexo6/htm), 1.1.3 y **1.1.4** | Bloquear no alcanza para trabajar: hay que consignar. Consignar es separar con corte visible, bloquear, verificar ausencia de tensión, poner a tierra y en cortocircuito, y señalizar y delimitar. | S3, S6.zone |
| Ídem, 1.2.3 | Una sola persona, el responsable del trabajo, vela por la seguridad. | Rol del usuario |
| Ídem, 2.1.1 b | Toda instalación se considera con tensión hasta comprobar lo contrario con aparatos adecuados. | S3.voltage |
| Ídem, 2.1.2 | Material de seguridad en baja tensión: guantes aislantes, protectores faciales, alfombras, detectores de tensión y herramientas aisladas, entre otros. | §1.2 |
| Ídem, 2.1.3 | Sin tensión: seccionar, bloquear, verificar y descargar. Si no se puede bloquear, rótulo "PROHIBIDO MANIOBRAR" con el nombre del responsable. Para reponer, el responsable comprueba que no queden herramientas y que el personal se haya alejado y esté avisado. | S3, etiqueta, S7 |
| Ídem, 2.4.2 | Los seccionadores se abren después del interruptor. Al maniobrar, dos tipos de protección a la vez entre guantes, pértiga y alfombra o taburete. El bloqueo mínimo es el cartel con la leyenda y el nombre. | `SWITCH_UNDER_LOAD`, §1.2 |
| [Decreto 351/79, Anexo V](https://www.argentina.gob.ar/normativa/recurso/32030/dto351-1979-anexo5/htm) (sustituido por Res. MTEySS 295/2003) | Límite de ruido: 85 dBA para 8 horas. | `PPE_HEARING` |
| [Decreto 351/79, Anexo IV](https://www.argentina.gob.ar/normativa/recurso/32030/dto351-1979-anexo4/htm) | Los colores de seguridad siguen las normas IRAM 10.005, 2507 e IRAM-DEF D 10-54. | Señalética (F2 y F4) |
| [Resolución SRT 299/2011](https://www.argentina.gob.ar/normativa/nacional/norma-180669/texto) | EPP certificado cuando corresponda y constancia obligatoria de entrega por trabajador. | Contexto; no se juega |
| [Resolución SRT 905/2015](https://www.argentina.gob.ar/normativa/nacional/246509/texto) | El Servicio de Higiene y Seguridad elabora procedimientos de trabajo seguro por tarea y registra la capacitación. | Reporte en PDF (F5) |
| [Resolución SRT 3068/2014](https://www.argentina.gob.ar/normativa/nacional/resoluci%C3%B3n-3068-2014-238547/texto) | Adopta el reglamento AEA 95.705 (ed. 2013) para trabajos **con** tensión hasta 1 kV. Se leyó la resolución, no el reglamento anexo. | Límite: la tarea simulada es **sin** tensión |

**Referencia no obligatoria:** [ficha técnica "Sistema de bloqueo" de la SRT](http://publicaciones.srt.gob.ar/Publicaciones/2016/ft_sistema_de_bloqueo_ago2021.pdf) (2016, edición de agosto de 2021). Se declara orientativa. Recomienda designar un operario, registrar cada bloqueo, usar un dispositivo personal e intransferible que coloca y retira cada uno, y delimitar la zona. Cita la Ley 19.587 (art. 8 b) y el Decreto 351/79 (arts. 108 y 109). Menciona la energía almacenada, pero no incluye como pasos liberarla, medir la tensión ni probar el arranque.

### 4.2 A confirmar
| Tema | Por qué |
|---|---|
| **Vigencia y cambios recientes** | El listado oficial de modificaciones del [Decreto 351/79](https://www.argentina.gob.ar/normativa/nacional/decreto-351-1979-32030/normas-modifican) no muestra ninguna posterior a 2023, y en las búsquedas no apareció una reforma. No prueba que no exista. |
| **Registro digital** | El listado de la Ley 19.587 incluye la Disposición 15/2026 (ecosistema "Prevención 4.0"). No se leyó: ver si alcanza al registro de capacitaciones o al reporte en PDF. |
| **Permiso de trabajo** | No se encontró una norma nacional que lo exija para esta tarea en industria. Se incluye como buena práctica. |
| **Prueba de arranque con START** | No aparece en los textos leídos. Viene de OSHA 1910.147; se mantiene como buena práctica. |
| **Bloqueo de válvulas y presión residual** | El art. 109 habla del interruptor eléctrico. No se encontró una regla equivalente y específica para energía hidráulica. |
| **Normas IRAM de colores, señales y bloqueo** | No se consultaron: son pagas. Confirmar ediciones vigentes y si existe una IRAM de control de energías peligrosas. |
| **Reglamentación AEA** | Confirmar qué documentos aplican a la medición en el tablero y si medir cuenta como trabajo con tensión. |
| **Guantes aislantes y protector facial** | Clase, ensayo periódico y protección contra arco para 380 V. |
| **Normas provinciales o del sector** | Petróleo, minería, agro y construcción tienen reglamentos propios. |

---

## 5. Preguntas para el profesional de higiene y seguridad
1. ¿Es correcto cerrar primero la energía eléctrica completa y después la hidráulica, con la prueba de arranque antes de cerrar las válvulas?
2. Para un cambio de sello, sin tocar la parte eléctrica del motor, ¿hace falta puesta a tierra y en cortocircuito, o alcanza con seccionar, bloquear y verificar ausencia de tensión?
3. ¿Puede medir la tensión un técnico mecánico autorizado, o corresponde a un electricista? ¿Qué EPP exacto lleva a 380 V?
4. ¿Es aceptable cerrar la descarga con la bomba en marcha justo antes de parar? ¿Qué tolerancia de tiempo es razonable? ¿Importa el orden de cierre con la bomba ya detenida?
5. ¿Alcanza una válvula cerrada y bloqueada por lado, con la purga abierta? ¿La purga también se etiqueta o traba abierta? ¿Hay que mostrar el venteo antes de arrancar?
6. ¿Son **críticos** trabajar sin permiso y retirar bloqueos sin avisar?
7. ¿Qué datos no pueden faltar en el permiso, en la etiqueta y en el registro de bloqueo?
8. ¿Qué puntos de §4.2 corrige o completa, y acepta figurar como quien validó el guion?

---

## 6. Qué habría que cambiar después
Nada de esto está implementado. Orden sugerido: motor, datos, evaluación, escena y tests en cada etapa.

### 6.1 Código
| Archivo | Cambio |
|---|---|
| `Procedure/TaskCondition.cs`, `IWorldState.cs`, `ProcedureRunner.cs` | Agregar `CheckValid` y `HandsPpe` al **final** de `ConditionKind`, para no romper los assets guardados. |
| `Devices/IsolationMonitor.cs` | Guardar cada comprobación por punto, con su invalidación. Reemplazar `IsVerified` por la habilitación de S6, que informe **qué** falta. Hoy sólo cuenta comprobaciones con los tres puntos bloqueados: con el orden nuevo rechazaría las eléctricas. |
| `Procedure/ProcedureProgress.cs` | Sin cambios si las comprobaciones son estado. **No** usar `HoldUntilFlag` con condiciones `Signal`: al limpiarse las señales se reabrirían solas. |
| `Devices/ToggleDevice.cs`, `Device.cs`, `LotoSocket.cs` | Intentar mover un mando bloqueado registra la comprobación. Hoy el mismo click con la mano vacía **retira** un dispositivo: hay que separar los dos gestos. |
| `Devices/PumpCasing.cs` | De una interacción con fundido a la secuencia de 4 acciones, con la habilitación controlada en cada una. |
| Nuevos en `Devices/` | Detector de tensión con fuente de prueba y bornes, y protector del acoplamiento. |
| Nuevo en `Interaction/` | EPP de manos (ninguno, eléctrico o mecánico). |
| `Devices/PumpModel.cs`, `PumpSystem.cs` | Marcha sin succión, marcha con descarga cerrada y su tiempo. |
| `Devices/ControlStation.cs` | Avisar el intento de START **antes** de arrancar, para `GUARD_MISSING`. |
| `Evaluation/HazardMonitor.cs`, `MistakeIds.cs` | Reglas nuevas y cambiadas de §2, prioridades de §2.4 y separación entre `PRESSURIZED_BLEED` y `RESTORE_BLEED_OPEN`. Conviene pasar los ids de equipo a datos. |
| `UI/` | Formularios de permiso, etiqueta y registro; corte a negro con texto. `TagLabel` muestra los datos elegidos. Diseñarlos para que sirvan en un panel del mundo (F3). |
| Operador (nuevo), `Interaction/DialogueSource.cs`, `DialogueSession.cs` | Reacciones con espera entre frases, desplazamiento a la línea amarilla y diálogos nuevos. Hoy la respuesta a una opción equivocada no se muestra. |
| `Evaluation/MistakeCatalog.cs` | Cada error admite una sola `TriggerSignal`; `NOTIFY_WRONG` y `NOTIFY_RESTORE_WRONG` pasan a dispararse desde dos diálogos. |
| `Guidance/`, `Audio/`, efectos | Resaltados nuevos, cavitación, chispa y chorro. |

### 6.2 Datos y escena
- `ProcedureDataBuilder.cs`: S0 a S8, los 30 errores y los 5 diálogos. Después, regenerar `PROC_LOTO_P101`, los `STEP_*`, `MISTAKES_P101` y los `DLG_*`. El asset de S8 es nuevo y conviene renombrar los que cambian de tema (`STEP_S3_Isolate`, `STEP_S4_Lockout`, `STEP_S6_Verify`, `STEP_S7_Restore`).
- **Se absorbe:** `DLG_WorkOrder` y el flag `ot.read`, dentro del permiso.
- `PumpRoom` y prefabs: los elementos nuevos de §1.1, puestos a mano. El arte provisorio alcanza para F1.
- Etiqueta: cambiar "PELIGRO — NO OPERAR" por "PELIGRO — PROHIBIDO MANIOBRAR".

### 6.3 Tests
- `ProcedureProgressTests`: una comprobación que pierde validez reabre su tarea, y rehacerla permite seguir.
- Nuevos de Edit Mode: habilitación del trabajo con cada requisito faltante, y secuencia probar, medir y probar.
- `PumpModelTests`: marcha sin succión y con descarga cerrada.
- `PumpRoomTestBase`, `ProcedureWalkthroughTests`: recorrido S0 a S8 sin errores, con 100 puntos.
- `MistakeCatalogTests`: escenario para los 11 nuevos y revisión de `DEADHEAD`, `RESTORE_BLEED_OPEN`, `PPE_MISSING` y `WORK_WITHOUT_VERIFY`.
- `UnsafePathTests`: ninguna de las 4 acciones avanza sin habilitación; cerrar la descarga antes de STOP **no** suma error; hacer S4 antes que S3 funciona.
- Modo evaluación: ni los carteles, ni el operador, ni el corte a negro dicen qué falta.

### 6.4 Documentación
Al validarse el guion, reemplazar el contenido de `PROCEDURE.md` por éste, y actualizar `DECISIONS.md` (severidades y orden), `ARCHITECTURE.md` (condiciones nuevas) y `REFERENCES.md` (normas de §4).
