"""Cañerías, muebles, herramientas y ambientación de la sala."""
import math

import loto_lib as L
from loto_lib import asset
from props_pump import flange

TAU = 2 * math.pi


# ------------------------------------------------------------------ Cañerías (origen en el eje de la bomba, x = 0 de la sala)

def pipe_flange(name, at, side, axis):
    """Brida soldada en la punta de un caño, con sus pernos del lado del caño."""
    obj = flange(name, 0.071, 0.13, 0.0, side, "PipeGreen", 0.022, axis=axis)
    obj.location = at
    out = {("X", 1): "-X", ("X", -1): "X", ("Z", 1): "Z", ("Z", -1): "Z"}[(axis, side)]
    x, y, z = at
    base = (x - side * 0.022, y, z) if axis == "X" else (x, y, z - (0.022 if side > 0 else -0.022))
    if axis == "Z" and side > 0:
        base = (x, y, z - 0.034)
    return [obj] + L.bolt_circle(name + "B", 8, 0.106, base, 0.016, out, "Steel", TAU / 16)


def flow_arrow(name, at, direction, turn=0.0):
    """Cinta con flecha de sentido de circulación, pegada al frente del caño."""
    shape = [(-0.075, 0.013), (0.02, 0.013), (0.02, 0.03), (0.075, 0), (0.02, -0.03), (0.02, -0.013), (-0.075, -0.013)]
    if direction == "up":
        shape = [(-v, u) for u, v in shape]
    x, y, z = at
    return L.prism(name, shape, 0.004, (x, y - 0.0695, z), "White", "Y")


def clamp(name, z, x):
    """Abrazadera colgada del techo con dos varillas."""
    return [
        L.lathe(name, [(0.071, z - 0.02), (0.078, z - 0.02), (0.078, z + 0.02), (0.071, z + 0.02)], (x, 0, 0), "Steel", "Z", 40, 0.001),
        L.box(name + "Tab", (0.05, 0.012, 0.04), (x + 0.098, 0, z), "Steel", 0.002),
        L.box(name + "Tab2", (0.05, 0.012, 0.04), (x - 0.098, 0, z), "Steel", 0.002),
        L.lathe(name + "Rod", [(0.006, z - 0.03), (0.006, 3.42)], (x + 0.105, 0, 0), "Steel", "Z", 8),
        L.lathe(name + "Rod2", [(0.006, z - 0.03), (0.006, 3.42)], (x - 0.105, 0, 0), "Steel", "Z", 8),
    ]


@asset
def SuctionLine():
    """Aspiración: baja del techo, dobla y llega a la bomba. Deja el hueco de la válvula V-101."""
    root = L.empty("SuctionLine")
    green, r = "PipeGreen", 0.07
    parts = [
        L.tube("Riser", [(-2.2, 0, 3.42), (-2.2, 0, 0), (-0.76, 0, 0)], r, green, 32, 12, True, 0.21),
        L.tube("Run", [(-0.44, 0, 0), (0.275, 0, 0)], r, green, 32, 1),
        flow_arrow("Flow1", (-1.3, 0, 0), "right"),
        flow_arrow("Flow2", (-2.2, 0, 1.45), "up"),
    ]
    parts[-1].rotation_euler = (0, math.pi, 0)
    parts += pipe_flange("FA", (-0.75, 0, 0), 1, "X") + pipe_flange("FB", (-0.45, 0, 0), -1, "X") + pipe_flange("FC", (0.2825, 0, 0), 1, "X")
    # Cordones de soldadura del codo.
    parts += [L.torus("WeldA", 0.0705, 0.0035, (-1.985, 0, 0), green, rot=(0, 90, 0), major_seg=32, minor_seg=6),
              L.torus("WeldB", 0.0705, 0.0035, (-2.2, 0, 0.215), green, major_seg=32, minor_seg=6)]
    # Soporte regulable al piso.
    x = -1.45
    parts += [
        L.prism("SupportBase", L.rounded(0.2, 0.2, 0.015, 3), 0.012, (x, 0, -0.594), "Graphite", "Z", 0.002),
        L.lathe("SupportPost", [(0.03, -0.59), (0.03, -0.22), (0.017, -0.219), (0.017, -0.1)], (x, 0, 0), "Graphite", "Z", 20),
        L.lathe("SupportNut", [(0.03, -0.215), (0.03, -0.195)], (x, 0, 0), "Steel", "Z", 6, 0.0015),
    ]
    saddle = [(math.cos(a) * 0.0715, math.sin(a) * 0.0715) for a in [math.pi + math.pi * k / 16 for k in range(17)]]
    saddle += [(math.cos(a) * 0.0785, math.sin(a) * 0.0785) for a in [TAU - math.pi * k / 16 for k in range(17)]]
    parts.append(L.prism("Saddle", saddle, 0.09, (x, 0, 0), "Graphite", "X", 0.001))
    for sx in (-1, 1):
        for sy in (-1, 1):
            parts += L.bolt(f"SupportBolt{sx}{sy}", 0.018, (x + sx * 0.075, sy * 0.075, -0.588))
    parts += clamp("Clamp", 2.5, -2.2)
    L.join("Pipe", parts, root)


@asset
def DischargeLine():
    """Impulsión: sube de la bomba al techo. Deja el hueco de la válvula V-102. Origen en el eje, sobre la carcasa."""
    root = L.empty("DischargeLine")
    parts = [
        L.tube("Low", [(0, 0, 0.47), (0, 0, 0.74)], 0.07, "PipeGreen", 32, 1),
        L.tube("High", [(0, 0, 1.06), (0, 0, 3.42)], 0.07, "PipeGreen", 32, 1),
        flow_arrow("Flow", (0, 0, 1.45), "up"),
        # Toma soldada del manómetro.
        L.lathe("Thredolet", [(0.026, 0.045), (0.022, 0.08), (0.019, 0.084)], (0, 0, 0.55), "PipeGreen", "-Y", 20),
    ]
    parts += pipe_flange("FA", (0, 0, 0.4625), -1, "Z") + pipe_flange("FB", (0, 0, 0.75), 1, "Z") + pipe_flange("FC", (0, 0, 1.05), -1, "Z")
    parts += clamp("Clamp", 2.6, 0)
    L.join("Pipe", parts, root)


# ------------------------------------------------------------------ Zona de trabajo

@asset
def BarrierPost():
    """Poste de delimitación: base de goma, caño y cabezal con ganchos. Origen en el piso, 0.96 m."""
    root = L.empty("BarrierPost")
    parts = [
        L.lathe("Base", [(0.13, 0.0), (0.132, 0.006), (0.13, 0.022), (0.105, 0.034), (0.05, 0.044), (0.034, 0.06), (0.03, 0.075), (0.0, 0.076)], (0, 0, 0), "Dark", "Z", 40),
        L.lathe("Tube", [(0.022, 0.07), (0.022, 0.93)], (0, 0, 0), "Yellow", "Z", 24),
        L.lathe("Head", [(0.024, 0.85), (0.028, 0.854), (0.028, 0.925), (0.024, 0.945), (0.012, 0.955), (0.0, 0.957)], (0, 0, 0), "Dark", "Z", 24),
    ]
    for z in (0.3, 0.6):
        parts.append(L.lathe(f"Band{z}", [(0.0224, z), (0.0228, z + 0.001), (0.0228, z + 0.099), (0.0224, z + 0.1)], (0, 0, 0), "Dark", "Z", 24))
    for side in (-1, 1):
        parts.append(L.torus(f"Hook{side}", 0.013, 0.0035, (side * 0.036, 0, 0.88), "Dark", rot=(90, 0, 0), major_seg=16, minor_seg=6))
    L.join("Post", parts, root)


def links(count, place):
    """Eslabones ovalados de cadena plástica, alternando rojo y blanco."""
    parts = []
    for k in range(count):
        (x, y, z), pitch = place(k)
        link = L.torus(f"Link{k}", 0.0165, 0.0034, (0, 0, 0), "Red" if (k // 4) % 2 == 0 else "White", major_seg=12, minor_seg=5)
        link.scale = (1.55, 0.92, 1)
        link.rotation_euler = (math.radians(90 if k % 2 else 0), pitch, 0)
        link.location = (x, y, z)
        parts.append(link)
    return parts


@asset
def ChainSpan():
    """Tramo de cadena de 1.8 m entre dos postes, con su comba. Origen en el centro, a la altura de los ganchos."""
    root = L.empty("ChainSpan")
    count, half, sag = 42, 0.875, 0.13

    def place(k):
        x = -half + 2 * half * k / (count - 1)
        slope = 2 * sag * x / (half * half)
        return (x, 0, sag * (x / half) ** 2 - sag), -math.atan(slope)
    L.join("Chain", links(count, place), root)


@asset
def ChainCoil():
    """Cadena recogida, colgada del poste. Origen en el gancho."""
    root = L.empty("ChainCoil")
    parts = []
    for loop, (drop, dy) in enumerate(((0.24, -0.012), (0.3, 0.0), (0.27, 0.014))):
        n = 26

        def place(k, drop=drop, dy=dy, n=n):
            a = TAU * k / n
            x, z = math.sin(a) * 0.045, -drop / 2 + math.cos(a) * drop / 2
            tangent = math.atan2(math.sin(a) * drop / 2, math.cos(a) * 0.045)
            return (x, dy, z), tangent
        for link in links(n, place):
            link.name = f"L{loop}{link.name}"
            parts.append(link)
    L.join("Chain", parts, root)


@asset
def PartsBox():
    """Caja plástica de repuestos, 0.6 x 0.32 x 0.4. Los sellos se apoyan en la tapa (z=0.4)."""
    root = L.empty("PartsBox")
    g = "Graphite"
    parts = [
        L.box("Body", (0.55, 0.275, 0.34), (0, 0, 0.18), g, 0.012),
        L.prism("Rim", L.rounded(0.6, 0.32, 0.03, 5), 0.03, (0, 0, 0.352), g, "Z", 0.004),
        L.prism("Lid", L.rounded(0.584, 0.304, 0.026, 5), 0.024, (0, 0, 0.386), g, "Z", 0.006, 3),
        L.prism("Foam", L.rounded(0.52, 0.24, 0.02, 4), 0.006, (0, 0, 0.3985), "Dark", "Z", 0.001),
        L.box("Label", (0.2, 0.003, 0.09), (0, -0.1385, 0.2), "White", 0.001),
        L.text("LabelText", "REPUESTOS P-101", 0.017, (0, -0.1408, 0.218), "Dark"),
        L.text("LabelText2", "Sellos mecánicos", 0.014, (0, -0.1408, 0.188), "Dark"),
    ]
    for x in (-0.24, -0.16, 0.16, 0.24):
        for side in (-1, 1):
            parts.append(L.box(f"Rib{x}{side}", (0.012, 0.016, 0.3), (x, side * 0.143, 0.185), g, 0.003))
    for side in (-1, 1):
        for y in (-0.08, 0.0, 0.08):
            parts.append(L.box(f"SideRib{side}{y}", (0.016, 0.012, 0.3), (side * 0.281, y, 0.185), g, 0.003))
        parts.append(L.box(f"Latch{side}", (0.05, 0.014, 0.07), (side * 0.258, -0.163, 0.365), "Yellow", 0.004))
        parts.append(L.box(f"Foot{side}", (0.05, 0.27, 0.02), (side * 0.23, 0, 0.01), "Dark", 0.004))
    L.join("Box", parts, root)


@asset
def MechanicalSeal():
    """Sello mecánico de cartucho, apoyado (eje Z), 0.13 m de diámetro. Origen en el centro."""
    root = L.empty("MechanicalSeal")
    parts = [
        L.lathe("Seat", [(0.036, -0.03), (0.062, -0.03), (0.065, -0.027), (0.065, -0.017), (0.054, -0.015), (0.054, -0.011), (0.036, -0.011)], (0, 0, 0), "Steel", "Z", 48, ring=True),
        L.lathe("Carbon", [(0.035, -0.011), (0.049, -0.011), (0.049, -0.004), (0.045, -0.002), (0.035, -0.002)], (0, 0, 0), "Dark", "Z", 40, ring=True),
        L.lathe("Holder", [(0.036, -0.002), (0.055, -0.002), (0.057, 0.0), (0.057, 0.007), (0.036, 0.007)], (0, 0, 0), "Steel", "Z", 48, ring=True),
        L.lathe("Collar", [(0.034, 0.02), (0.052, 0.02), (0.054, 0.022), (0.054, 0.033), (0.052, 0.035), (0.034, 0.035)], (0, 0, 0), "Steel", "Z", 48, ring=True),
        L.lathe("Sleeve", [(0.031, -0.032), (0.037, -0.032), (0.037, 0.038), (0.031, 0.038)], (0, 0, 0), "Steel", "Z", 40, ring=True),
        L.torus("ORing", 0.0635, 0.0028, (0, 0, -0.022), "Dark", major_seg=40, minor_seg=6),
    ]
    # Resorte entre el portacara y el collar.
    coil = [(math.cos(TAU * t / 20) * 0.047, math.sin(TAU * t / 20) * 0.047, 0.008 + 0.011 * t / 60) for t in range(61)]
    parts.append(L.tube("Spring", coil, 0.0019, "Steel", 6, 1))
    for k in range(3):
        a = TAU * k / 3
        parts.append(L.lathe(f"Set{k}", [(0.0035, 0.0), (0.0035, 0.0008)], (math.cos(a) * 0.0535, math.sin(a) * 0.0535, 0.0275), "Dark", "Z", 10))
    L.join("Seal", parts, root)


@asset
def InsulatingMat():
    """Alfombra dieléctrica estriada, 1.5 x 0.8. Origen en el piso."""
    root = L.empty("InsulatingMat")
    parts = [L.prism("Mat", L.rounded(1.5, 0.8, 0.02, 3), 0.008, (0, 0, 0.004), "Dark", "Z", 0.002)]
    for k in range(24):
        parts.append(L.box(f"Rib{k}", (1.4, 0.012, 0.003), (0, -0.345 + k * 0.03, 0.0092), "Dark", 0))
    for side in (-1, 1):
        parts.append(L.box(f"Edge{side}", (1.44, 0.014, 0.0012), (0, side * 0.38, 0.0084), "Yellow", 0))
        parts.append(L.box(f"EdgeS{side}", (0.014, 0.774, 0.0012), (side * 0.727, 0, 0.0084), "Yellow", 0))
    L.join("Mat", parts, root)


@asset
def NamePlate():
    """Chapa de identificación atornillada, 0.42 x 0.14. El texto lo pone Unity. Origen en el centro."""
    root = L.empty("NamePlate")
    parts = [L.prism("Sheet", L.rounded(0.42, 0.14, 0.012, 4), 0.006, (0, 0, 0), "Plate", "Y", 0.0015)]
    for sx in (-1, 1):
        for sz in (-1, 1):
            parts.append(L.lathe(f"Rivet{sx}{sz}", [(0.0055, 0.002), (0.0055, 0.004), (0.003, 0.0058), (0.0, 0.006)], (sx * 0.196, 0, sz * 0.056), "Steel", "-Y", 12))
    L.join("PlateMesh", parts, root)


def plate_stand(name, height):
    """Pie para una chapa de identificación. Origen en el centro de la chapa; height = altura sobre el piso."""
    root = L.empty(name)
    parts = [
        L.prism("Base", L.rounded(0.16, 0.12, 0.012, 3), 0.008, (0, 0.03, 0.004 - height), "Graphite", "Z", 0.002),
        L.lathe("Post", [(0.0125, 0.006 - height), (0.0125, 0.045), (0.0, 0.047)], (0, 0.0165, 0), "Graphite", "Z", 16),
        L.box("Back", (0.3, 0.004, 0.05), (0, 0.005, 0), "Graphite", 0.001),
    ]
    for sx in (-1, 1):
        parts += L.bolt(f"Bolt{sx}", 0.012, (sx * 0.06, 0.03, 0.008 - height))
    L.join("Stand", parts, root)


@asset
def PlateStandLow():
    plate_stand("PlateStandLow", 0.25)


@asset
def PlateStandHigh():
    plate_stand("PlateStandHigh", 0.6)


@asset
def PlateArm():
    """Brazo que cuelga la chapa de V-102 de una abrazadera en la cañería de descarga. Origen en el centro de la chapa."""
    root = L.empty("PlateArm")
    x, y, z = -0.55, 0.15, 0.33
    parts = [
        L.lathe("Clamp", [(0.071, z - 0.02), (0.078, z - 0.02), (0.078, z + 0.02), (0.071, z + 0.02)], (x, y, 0), "Steel", "Z", 40, 0.001),
        L.box("Tab", (0.05, 0.014, 0.04), (x + 0.098, y, z), "Steel", 0.002),
        L.tube("Arm", [(x + 0.1, y, z), (0, y, z), (0, 0.0165, z), (0, 0.0165, -0.045)], 0.009, "Graphite", 12, 6, True, 0.05),
        L.box("Back", (0.3, 0.004, 0.05), (0, 0.005, 0), "Graphite", 0.001),
    ]
    L.join("Arm", parts, root)


# ------------------------------------------------------------------ Muebles

@asset
def Locker():
    """Locker doble; origen en el piso, frente -Y."""
    root = L.empty("Locker")
    c = "Locker"
    parts = [
        L.box("Carcass", (0.7, 0.53, 1.82), (0, 0.01, 0.99), c, 0.006),
        L.box("Gap", (0.68, 0.004, 1.79), (0, -0.2565, 0.985), "Dark", 0),
        L.prism("Cap", [(-0.28, 1.895), (0.28, 1.935), (0.28, 1.9), (-0.28, 1.88)], 0.71, (0, 0, 0), c, "X", 0.002),
    ]
    for sx in (-1, 1):
        for sy in (-1, 1):
            parts.append(L.box(f"Leg{sx}{sy}", (0.035, 0.035, 0.09), (sx * 0.32, sy * 0.23, 0.045), "Dark", 0.003))
        x = sx * 0.1745
        parts.append(L.prism(f"Door{sx}", L.rounded(0.338, 1.778, 0.006, 2), 0.02, (x, -0.268, 0.985), c, "Y", 0.004, 3))
        # Panel embutido, ranuras de ventilación, manija y tarjetero.
        parts.append(L.prism(f"Panel{sx}", L.rounded(0.27, 1.2, 0.012, 3), 0.004, (x, -0.279, 0.86), c, "Y", 0.0024))
        for k in range(6):
            for zb in (1.7, 0.2):
                z = zb - k * 0.022
                parts.append(L.prism(f"Vent{sx}{k}{zb}", [(-0.277, z - 0.005), (-0.286, z - 0.005), (-0.286, z - 0.003), (-0.277, z + 0.006)], 0.17, (x, 0, 0), c, "X", 0.0006))
                parts.append(L.box(f"VentGap{sx}{k}{zb}", (0.16, 0.001, 0.004), (x, -0.2783, z - 0.0068), "Dark", 0))
        hx = x - sx * 0.125
        parts += [
            L.prism(f"HandlePlate{sx}", L.rounded(0.034, 0.13, 0.008, 3), 0.004, (hx, -0.28, 1.05), "Steel", "Y", 0.001),
            L.tube(f"Handle{sx}", [(hx, -0.28, 1.09), (hx, -0.31, 1.085), (hx, -0.31, 1.015), (hx, -0.28, 1.01)], 0.0052, "Steel", 10, 5, True, 0.012),
            L.prism(f"Card{sx}", L.rounded(0.08, 0.036, 0.003, 2), 0.004, (x, -0.28, 1.53), "Steel", "Y", 0.0008),
            L.box(f"CardIn{sx}", (0.068, 0.001, 0.024), (x, -0.2825, 1.53), "White", 0),
        ]
        for z in (0.3, 1.0, 1.65):
            parts.append(L.lathe(f"Hinge{sx}{z}", [(0.006, z - 0.035), (0.006, z + 0.035)], (sx * 0.346, -0.273, 0), "Steel", "Z", 12))
    L.join("LockerMesh", parts, root)


@asset
def Workbench():
    """Mesa de trabajo 0.75 x 1.7, altura 0.9; origen en el piso."""
    root = L.empty("Workbench")
    parts = [
        L.box("Top", (0.75, 1.7, 0.042), (0, 0, 0.879), "Wood", 0.005),
        L.box("Shelf", (0.62, 1.52, 0.02), (0, 0, 0.215), "Wood", 0.003),
        L.box("Apron1", (0.03, 1.56, 0.07), (-0.325, 0, 0.822), "Graphite", 0.003),
        L.box("Apron2", (0.03, 1.56, 0.07), (0.325, 0, 0.822), "Graphite", 0.003),
        L.box("Apron3", (0.62, 0.03, 0.07), (0, -0.785, 0.822), "Graphite", 0.003),
        L.box("Apron4", (0.62, 0.03, 0.07), (0, 0.785, 0.822), "Graphite", 0.003),
        L.box("Rail1", (0.03, 1.52, 0.04), (-0.325, 0, 0.19), "Graphite", 0.003),
        L.box("Rail2", (0.03, 1.52, 0.04), (0.325, 0, 0.19), "Graphite", 0.003),
    ]
    for sx in (-1, 1):
        for sy in (-1, 1):
            x, y = sx * 0.325, sy * 0.785
            parts.append(L.box(f"Leg{sx}{sy}", (0.05, 0.05, 0.835), (x, y, 0.4425), "Graphite", 0.005))
            parts.append(L.lathe(f"Foot{sx}{sy}", [(0.03, 0.0), (0.03, 0.01), (0.012, 0.014), (0.012, 0.03)], (x, y, 0), "Dark", "Z", 16))
            parts += L.bolt(f"LegBolt{sx}{sy}", 0.014, (x + sx * 0.025, y, 0.822), "X" if sx > 0 else "-X")
    L.join("BenchMesh", parts, root)


@asset
def Shelf():
    """Estante de pared 0.24 x 1.3 con ménsulas. Origen en el centro de la tabla; la pared queda en -X."""
    root = L.empty("Shelf")
    parts = [L.box("Board", (0.24, 1.3, 0.02), (0, 0, 0), "Wood", 0.003)]
    for y in (-0.48, 0.48):
        parts.append(L.box(f"Plate{y}", (0.005, 0.035, 0.18), (-0.1175, y, -0.1), "Graphite", 0.001))
        parts.append(L.box(f"Arm{y}", (0.21, 0.03, 0.005), (-0.012, y, -0.0125), "Graphite", 0.001))
        parts.append(L.prism(f"Web{y}", [(-0.115, -0.015), (0.08, -0.015), (0.08, -0.022), (-0.1, -0.17), (-0.115, -0.17)], 0.005, (0, y, 0), "Graphite", "Y", 0.001))
        for z in (-0.06, -0.16):
            parts += L.bolt(f"Screw{y}{z}", 0.01, (-0.115, y + 0.011, z), "X", "Steel", False)
    L.join("ShelfMesh", parts, root)


@asset
def Desk():
    root = L.empty("Desk")
    parts = [
        L.box("Top", (0.7, 1.4, 0.034), (0, 0, 0.763), "Wood", 0.004),
        L.box("Drawers", (0.58, 0.42, 0.66), (0.01, 0.44, 0.405), "GreyPaint", 0.005),
        L.box("DrawersBase", (0.52, 0.38, 0.07), (0.01, 0.44, 0.04), "Dark", 0.003),
        L.box("Modesty", (0.012, 0.86, 0.34), (-0.24, -0.2, 0.56), "GreyPaint", 0.002),
        L.lathe("Grommet", [(0.032, 0.0), (0.032, 0.003), (0.026, 0.004)], (-0.24, 0.1, 0.78), "Dark", "Z", 24),
    ]
    for sx in (-1, 1):
        parts.append(L.box(f"Leg{sx}", (0.045, 0.045, 0.72), (sx * 0.29, -0.65, 0.38), "Graphite", 0.004))
        parts.append(L.lathe(f"Foot{sx}", [(0.026, 0.0), (0.026, 0.012), (0.012, 0.02)], (sx * 0.29, -0.65, 0), "Dark", "Z", 14))
    parts.append(L.box("LegBar", (0.56, 0.03, 0.045), (0, -0.65, 0.71), "Graphite", 0.003))
    for side, x in (("A", 0.302), ("B", -0.282)):
        ax = 1 if side == "A" else -1
        for k, (z, h) in enumerate(((0.62, 0.17), (0.435, 0.17), (0.205, 0.26))):
            parts.append(L.prism(f"Front{side}{k}", L.rounded(0.4, h, 0.006, 2, 0.44, 0), 0.014, (x + ax * 0.004, 0, z), "GreyPaint", "X", 0.003))
            parts.append(L.box(f"Pull{side}{k}", (0.014, 0.13, 0.012), (x + ax * 0.016, 0.44, z + h / 2 - 0.04), "Steel", 0.003))
    L.join("DeskMesh", parts, root)


@asset
def Monitor():
    """Monitor con la pantalla del sistema de supervisión, mirando a -Y."""
    root = L.empty("Monitor")
    parts = [
        L.prism("Screen", L.rounded(0.56, 0.345, 0.008, 3), 0.018, (0, 0, 0.32), "Dark", "Y", 0.003),
        L.box("Hump", (0.3, 0.03, 0.2), (0, 0.02, 0.31), "Dark", 0.01),
        L.box("Display", (0.536, 0.002, 0.304), (0, -0.0095, 0.328), "Graphite", 0),
        L.prism("Neck", [(0.02, 0.012), (0.045, 0.012), (0.04, 0.3), (0.028, 0.3)], 0.06, (0, 0, 0), "Dark", "X", 0.003),
        L.prism("Foot", L.rounded(0.23, 0.17, 0.02, 4), 0.01, (0, 0.03, 0.005), "Dark", "Z", 0.003),
        # Esquema de la bomba: cañería, bomba, estado y tendencia.
        L.box("Bar", (0.536, 0.0006, 0.026), (0, -0.0108, 0.467), "Blue", 0),
        L.text("Title", "SALA DE BOMBAS", 0.013, (-0.255, -0.0114, 0.467), "White", align="LEFT", depth=0.0001),
        L.box("LineIn", (0.16, 0.0006, 0.007), (-0.15, -0.0108, 0.365), "PipeGreen", 0),
        L.box("LineUp", (0.007, 0.0006, 0.07), (-0.05, -0.0108, 0.408), "PipeGreen", 0),
        L.lathe("Pump", [(0.024, 0.0), (0.024, 0.0008)], (-0.05, -0.0105, 0.365), "PumpBlue", "-Y", 28),
        L.text("PumpText", "P-101", 0.012, (-0.05, -0.0116, 0.327), "White", depth=0.0001),
        L.box("Card", (0.19, 0.0006, 0.1), (0.155, -0.0108, 0.39), "Dark", 0),
        L.text("CardText", "PI-101   bar", 0.0115, (0.155, -0.0114, 0.422), "White", depth=0.0001),
        L.lathe("Lamp", [(0.007, 0.0), (0.007, 0.0008)], (0.08, -0.0108, 0.385), "Green", "-Y", 16),
        L.text("CardText2", "EN SERVICIO", 0.0115, (0.163, -0.0114, 0.385), "Green", depth=0.0001),
        L.box("Trend", (0.49, 0.0006, 0.085), (0, -0.0108, 0.235), "Dark", 0),
    ]
    points = [(-0.235 + 0.47 * k / 40, -0.0114, 0.235 + 0.02 * math.sin(k * 0.55) + 0.009 * math.sin(k * 1.7)) for k in range(41)]
    parts.append(L.tube("Curve", points, 0.0011, "Yellow", 4, 1))
    parts += [
        # Teclado y mouse.
        L.prism("Keyboard", L.rounded(0.4, 0.13, 0.01, 3), 0.014, (0, -0.2, 0.008), "Dark", "Z", 0.003),
        L.capsule("Mouse", [(0.27, -0.165, 0.012, 0.027, 0.011), (0.27, -0.21, 0.014, 0.03, 0.013), (0.27, -0.235, 0.011, 0.026, 0.009)], "Dark", 16),
    ]
    for row in range(5):
        for col in range(14):
            if row == 4 and 3 < col < 9:
                continue
            parts.append(L.box(f"Key{row}{col}", (0.0215, 0.0185, 0.004), (-0.178 + col * 0.0274, -0.155 - row * 0.0225, 0.0165), "Graphite", 0))
    parts.append(L.box("Space", (0.13, 0.0185, 0.004), (-0.014, -0.245, 0.0165), "Graphite", 0))
    L.join("MonitorMesh", parts, root)


@asset
def Radio():
    """Handy de planta sobre su cargador."""
    root = L.empty("Radio")
    parts = [
        L.box("Cradle", (0.085, 0.08, 0.035), (0, 0, 0.0175), "Dark", 0.008),
        L.prism("Body", L.rounded(0.056, 0.118, 0.009, 4, 0, 0.078), 0.032, (0, 0, 0), "Graphite", "Y", 0.005, 3),
        L.lathe("Antenna", [(0.0075, 0.134), (0.0075, 0.146), (0.0055, 0.15), (0.0045, 0.225), (0.003, 0.229), (0.0, 0.23)], (0.017, 0, 0), "Dark", "Z", 14),
        L.lathe("Knob", [(0.008, 0.134), (0.0085, 0.136), (0.0085, 0.148), (0.007, 0.15)], (-0.013, 0, 0), "Dark", "Z", 14),
        L.prism("Screen", L.rounded(0.036, 0.022, 0.002, 2), 0.0012, (0, -0.0163, 0.114), "Green", "Y"),
        L.box("Ptt", (0.004, 0.014, 0.036), (-0.029, 0, 0.095), "Orange", 0.0015),
    ]
    for k in range(5):
        parts.append(L.box(f"Grille{k}", (0.034, 0.0012, 0.0022), (0, -0.0163, 0.052 + k * 0.0055), "Dark", 0))
    for k in range(3):
        parts.append(L.box(f"Key{k}", (0.0095, 0.0016, 0.006), (-0.0125 + k * 0.0125, -0.0166, 0.09), "Dark", 0.0004))
    L.join("RadioMesh", parts, root)


@asset
def Phone():
    """Celular con auriculares: distractor del EPP. Apoyado, origen en la base."""
    root = L.empty("Phone")
    parts = [
        L.prism("Case", L.rounded(0.075, 0.15, 0.011, 5), 0.0085, (0, 0, 0.0045), "Dark", "Z", 0.002),
        L.prism("Glass", L.rounded(0.069, 0.144, 0.009, 5), 0.0006, (0, 0, 0.009), "Graphite", "Z"),
        L.tube("Cord", [(0, 0.075, 0.004), (0, 0.1, 0.003), (0.05, 0.12, 0.003), (0.075, 0.06, 0.003), (0.06, 0.0, 0.003), (0.085, -0.04, 0.003)], 0.0015, "White", 6, 6),
        L.tube("Cord2", [(0.06, 0.02, 0.003), (0.1, 0.02, 0.003), (0.105, -0.015, 0.003)], 0.0013, "White", 6, 6),
        L.lathe("Plug", [(0.0035, -0.012), (0.0035, 0.01)], (0, 0.082, 0.005), "White", "Y", 10),
    ]
    for x, y in ((0.085, -0.045), (0.105, -0.02)):
        parts.append(L.capsule(f"Bud{x}", [(x, y, 0.007, 0.0065, 0.0065), (x + 0.004, y - 0.008, 0.007, 0.0065, 0.0065)], "White", 12))
    L.join("PhoneMesh", parts, root)


@asset
def Clipboard():
    """Tablilla con la orden de trabajo, colgada: mira a -Y. 0.25 x 0.34, origen en el centro."""
    root = L.empty("Clipboard")
    parts = [
        L.prism("Board", L.rounded(0.25, 0.34, 0.012, 4), 0.006, (0, 0, 0), "Wood", "Y", 0.0012),
        L.prism("Sheet", L.rounded(0.22, 0.3, 0.001, 1), 0.0012, (0, -0.0037, -0.01), "White", "Y"),
        L.prism("Clip", L.rounded(0.1, 0.03, 0.005, 3), 0.012, (0, -0.007, 0.15), "Steel", "Y", 0.002),
        L.lathe("ClipRoll", [(0.007, -0.042), (0.007, 0.042)], (0, -0.0125, 0.163), "Steel", "X", 14),
        L.lathe("Hook", [(0.004, 0.0), (0.004, 0.02)], (0, 0.012, 0.18), "Steel", "-Y", 10),
    ]
    for k in range(9):
        parts.append(L.box(f"Line{k}", (0.18 if k % 3 else 0.12, 0.0004, 0.0012), (0 if k % 3 else -0.03, -0.0045, 0.03 - k * 0.017), "Dark", 0))
    L.join("ClipboardMesh", parts, root)


# ------------------------------------------------------------------ Sala

@asset
def Door():
    """Portón de dos hojas de chapa con barral antipánico y mirillas, 2.0 x 2.5. Mira a -Y, origen en el piso."""
    root = L.empty("Door")
    d = "Door"
    parts = [
        L.box("JambL", (0.07, 0.16, 2.5), (-0.965, 0, 1.25), "Graphite", 0.004),
        L.box("JambR", (0.07, 0.16, 2.5), (0.965, 0, 1.25), "Graphite", 0.004),
        L.box("Head", (2.0, 0.16, 0.07), (0, 0, 2.465), "Graphite", 0.004),
        L.box("Threshold", (1.86, 0.14, 0.012), (0, 0, 0.006), "Steel", 0.003),
        L.box("Back", (1.86, 0.02, 2.42), (0, 0.03, 1.21), "Dark", 0),
    ]
    for s in (-1, 1):
        x = s * 0.4635
        parts += [
            L.prism(f"Leaf{s}", L.rounded(0.921, 2.4, 0.004, 1, 0, 1.213), 0.045, (x, 0, 0), d, "Y", 0.004),
            L.prism(f"Kick{s}", L.rounded(0.86, 0.26, 0.004, 1), 0.003, (x, -0.0235, 0.17), "Steel", "Y", 0.0008),
            L.prism(f"WindowFrame{s}", L.rounded(0.28, 0.62, 0.02, 3), 0.014, (x, -0.0235, 1.72), "Graphite", "Y", 0.003),
            L.prism(f"Window{s}", L.rounded(0.22, 0.56, 0.01, 3), 0.004, (x, -0.0305, 1.72), "Glass", "Y"),
            L.lathe(f"Push{s}", [(0.016, -0.34), (0.016, 0.34)], (x, -0.085, 1.02), "Red", "X", 18),
            L.box(f"PushEndA{s}", (0.05, 0.075, 0.07), (x - 0.36, -0.058, 1.02), "Graphite", 0.008),
            L.box(f"PushEndB{s}", (0.05, 0.075, 0.07), (x + 0.36, -0.058, 1.02), "Graphite", 0.008),
            L.box(f"Closer{s}", (0.26, 0.05, 0.06), (x + s * 0.2, -0.045, 2.33), "Graphite", 0.006),
        ]
        for z in (0.25, 1.2, 2.15):
            parts.append(L.lathe(f"Hinge{s}{z}", [(0.011, z - 0.06), (0.011, z + 0.06)], (s * 0.927, -0.03, 0), "Steel", "Z", 14))
    L.join("DoorMesh", parts, root)


@asset
def CeilingLight():
    """Luminaria estanca con dos tubos LED, colgada con cable. Origen en el centro."""
    root = L.empty("CeilingLight")
    parts = [
        L.prism("Housing", [(-0.09, -0.02), (-0.078, 0.032), (0.078, 0.032), (0.09, -0.02)], 1.27, (0, 0, 0), "GreyPaint", "X", 0.004),
        L.prism("Diffuser", [(-0.082, -0.021), (-0.07, -0.046), (0.07, -0.046), (0.082, -0.021)], 1.22, (0, 0, 0), "Light", "X", 0.004),
        L.box("EndA", (0.02, 0.182, 0.062), (-0.64, 0, -0.008), "Graphite", 0.004),
        L.box("EndB", (0.02, 0.182, 0.062), (0.64, 0, -0.008), "Graphite", 0.004),
    ]
    for x in (-0.45, 0.45):
        parts.append(L.lathe(f"Hanger{x}", [(0.003, 0.03), (0.003, 0.09)], (x, 0, 0), "Steel", "Z", 6))
    for x in (-0.4, 0.0, 0.4):
        for s in (-1, 1):
            parts.append(L.box(f"Clip{x}{s}", (0.03, 0.006, 0.026), (x, s * 0.09, -0.018), "Steel", 0.001))
    L.join("LightMesh", parts, root)


@asset
def CableTray():
    """Bandeja portacables tipo escalera de 3 m a lo largo de X, con los cables a la vista."""
    root = L.empty("CableTray")
    parts = []
    for s in (-1, 1):
        rail = [(s * 0.15, -0.04), (s * 0.135, -0.04), (s * 0.135, -0.037), (s * 0.147, -0.037), (s * 0.147, 0.037), (s * 0.135, 0.037), (s * 0.135, 0.04), (s * 0.15, 0.04)]
        parts.append(L.prism(f"Rail{s}", rail, 3.0, (0, 0, 0), "Steel", "X"))
    for k in range(10):
        parts.append(L.box(f"Rung{k}", (0.035, 0.29, 0.012), (-1.35 + k * 0.3, 0, -0.03), "Steel", 0.0015))
    for k, (y, r, wave) in enumerate(((-0.1, 0.014, 0.004), (-0.068, 0.012, 0.006), (-0.036, 0.016, 0.003), (0.004, 0.012, 0.007), (0.034, 0.012, 0.005), (0.07, 0.017, 0.003), (0.108, 0.011, 0.006))):
        path = [(-1.5 + 0.25 * i, y + wave * math.sin(i * 1.7 + k), -0.024 + r) for i in range(13)]
        parts.append(L.tube(f"Cable{k}", path, r, "Orange" if k == 3 else "Dark", 8, 1))
    for x in (-1.0, 1.0):
        for s in (-1, 1):
            parts.append(L.lathe(f"Rod{x}{s}", [(0.005, -0.05), (0.005, 0.56)], (x, s * 0.165, 0), "Steel", "Z", 8))
        parts.append(L.box(f"Hanger{x}", (0.04, 0.37, 0.02), (x, 0, -0.05), "Steel", 0.002))
    L.join("TrayMesh", parts, root)


@asset
def Extinguisher():
    """Matafuego ABC de 10 kg con manguera, manómetro y etiqueta."""
    root = L.empty("Extinguisher")
    parts = [
        L.lathe("Body", [(0.07, 0.03), (0.082, 0.034), (0.085, 0.05), (0.085, 0.45), (0.08, 0.485), (0.062, 0.515), (0.036, 0.532), (0.026, 0.538), (0.026, 0.552)], (0, 0, 0), "Red", "Z", 40),
        L.lathe("Skirt", [(0.08, 0.0), (0.084, 0.003), (0.084, 0.032), (0.07, 0.036)], (0, 0, 0), "Dark", "Z", 36),
        L.lathe("Neck", [(0.03, 0.552), (0.03, 0.572), (0.022, 0.576), (0.022, 0.61), (0.016, 0.616)], (0, 0, 0), "Steel", "Z", 24),
        L.prism("GripLow", [(-0.022, 0.598), (0.105, 0.606), (0.118, 0.6), (0.112, 0.592), (-0.022, 0.584)], 0.02, (0, 0, 0), "Steel", "Y", 0.002),
        L.prism("GripTop", [(-0.024, 0.618), (0.03, 0.632), (0.118, 0.654), (0.124, 0.648), (0.034, 0.62), (-0.024, 0.608)], 0.022, (0, 0, 0), "Red", "Y", 0.002),
        L.lathe("Gauge", [(0.017, 0.02), (0.019, 0.022), (0.019, 0.032), (0.016, 0.034)], (0, 0, 0.592), "Steel", "-Y", 24),
        L.lathe("GaugeFace", [(0.0155, 0.0332), (0.0155, 0.0345)], (0, 0, 0.592), "White", "-Y", 24),
        L.box("GaugeGreen", (0.012, 0.0006, 0.005), (0, -0.0348, 0.6), "Green", 0),
        L.torus("Pin", 0.012, 0.0018, (0.0, -0.025, 0.63), "Steel", rot=(90, 0, 0), major_seg=16, minor_seg=6),
        L.tube("Hose", [(-0.02, 0, 0.592), (-0.075, 0, 0.6), (-0.112, -0.01, 0.5), (-0.105, -0.012, 0.2)], 0.0105, "Dark", 12, 8),
        L.lathe("Nozzle", [(0.012, 0.21), (0.016, 0.2), (0.021, 0.09), (0.018, 0.088)], (-0.105, -0.012, 0), "Dark", "Z", 20),
        L.lathe("Strap", [(0.0862, 0.27), (0.0862, 0.29)], (0, 0, 0), "Dark", "Z", 36),
    ]
    arc = 14
    verts, faces = [], []
    for k in range(arc + 1):
        a = math.radians(-90 - 48 + 96 * k / arc)
        for z in (0.15, 0.4):
            verts.append((math.cos(a) * 0.0856, math.sin(a) * 0.0856, z))
    faces = [[2 * k, 2 * k + 2, 2 * k + 3, 2 * k + 1] for k in range(arc)]
    label = L.mesh("Label", verts, faces, "White")
    L.solidify(label, 0.0006)
    parts += [label, L.text("LabelText", "ABC", 0.045, (0, -0.0868, 0.355), "Red"), L.text("LabelText2", "10 kg", 0.022, (0, -0.0868, 0.315), "Dark")]
    for k in range(4):
        parts.append(L.box(f"Line{k}", (0.07, 0.0006, 0.002), (0, -0.0866, 0.245 - k * 0.02), "Dark", 0))
    L.join("ExtinguisherMesh", parts, root)


# ------------------------------------------------------------------ Herramientas

@asset
def Bucket():
    root = L.empty("Bucket")
    profile = [(0.0, 0.004), (0.098, 0.004), (0.1, 0.0), (0.106, 0.0), (0.108, 0.008), (0.118, 0.13), (0.1195, 0.133), (0.1195, 0.14), (0.1185, 0.143),
               (0.129, 0.25), (0.133, 0.253), (0.134, 0.258), (0.132, 0.262), (0.127, 0.262), (0.1245, 0.256), (0.104, 0.012), (0.0, 0.01)]
    parts = [L.lathe("Pail", profile, (0, 0, 0), "Steel", "Z", 40)]
    # Asa caída hacia un costado, con su manguito.
    arc = [(math.cos(math.pi * k / 16) * 0.137, -math.sin(math.pi * k / 16) * 0.118, 0.235 + math.sin(math.pi * k / 16) * 0.045) for k in range(17)]
    parts.append(L.tube("Handle", arc, 0.0032, "Steel", 8, 1))
    parts.append(L.tube("Grip", arc[6:11], 0.0085, "Dark", 12, 1))
    for s, ax in ((-1, "-X"), (1, "X")):
        parts.append(L.lathe(f"Ear{s}", [(0.016, 0.122), (0.016, 0.134), (0.01, 0.138)], (0, 0, 0.235), "Steel", ax, 16))
    L.join("BucketMesh", parts, root)


@asset
def Wrench():
    """Llave combinada apoyada; boca abierta hacia +X."""
    root = L.empty("Wrench")
    jaw = [(0.095, -0.011), (0.112, -0.024), (0.134, -0.029), (0.158, -0.024), (0.163, -0.014), (0.141, -0.012), (0.133, 0.0), (0.141, 0.012), (0.163, 0.014), (0.158, 0.024), (0.134, 0.029), (0.112, 0.024), (0.095, 0.011)]
    parts = [
        L.prism("Jaw", jaw, 0.011, (0, 0, 0.0065), "Steel", "Z", 0.002),
        L.prism("Shaft", [(-0.12, -0.0085), (0.1, -0.0105), (0.1, 0.0105), (-0.12, 0.0085)], 0.0075, (0, 0, 0.0065), "Steel", "Z", 0.0024),
        L.lathe("Ring", [(0.0145, -0.0065), (0.0235, -0.0065), (0.0255, -0.004), (0.0255, 0.004), (0.0235, 0.0065), (0.0145, 0.0065)], (-0.138, 0, 0.0065), "Steel", "Z", 28),
        L.lathe("Bore", [(0.0142, 0.0052), (0.0142, 0.0067)], (-0.138, 0, 0.0065), "Dark", "Z", 12),
        L.text("Size", "24", 0.0095, (-0.01, 0, 0.0104), "Dark", rot=(0, 0, 0), depth=0.0001),
    ]
    L.join("WrenchMesh", parts, root)


@asset
def Screwdriver():
    """Destornillador apoyado; punta hacia +X."""
    root = L.empty("Screwdriver")
    grip = [(0.0, -0.105), (0.01, -0.104), (0.0155, -0.096), (0.0165, -0.075), (0.0145, -0.045), (0.0125, -0.022), (0.0135, -0.01), (0.011, 0.0), (0.0, 0.0)]
    parts = [
        L.lathe("Grip", grip, (0, 0, 0.0165), "Red", "X", 24),
        L.lathe("Shaft", [(0.0038, 0.0), (0.0038, 0.11)], (0, 0, 0.0165), "Steel", "X", 12),
        L.prism("Tip", [(0.108, -0.0038), (0.124, -0.0048), (0.128, -0.0042), (0.128, 0.0042), (0.124, 0.0048), (0.108, 0.0038)], 0.002, (0, 0, 0.0165), "Steel", "Z"),
    ]
    for k in range(6):
        a = TAU * k / 6
        parts.append(L.box(f"Flute{k}", (0.04, 0.0022, 0.0045), (-0.072, math.cos(a) * 0.0142, 0.0165 + math.sin(a) * 0.0142), "Dark", 0.0006, rot=(math.degrees(a) - 90, 0, 0)))
    L.join("ScrewdriverMesh", parts, root)
