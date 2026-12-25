"""Bomba P-101: base, motor, carcasa, acople, protector, válvulas, bridas y manómetro.

El eje de la bomba va en X, a 0.6 m del piso. Los orígenes y los nombres de las piezas son los que usan los prefabs.
"""
import math

import loto_lib as L
from loto_lib import asset

TAU = 2 * math.pi


def flange(name, r_pipe, r_out, x, side, material, thickness=0.028, bolts=8, neck=0.05, axis="X"):
    """Brida con cuello soldado y resalte. side = hacia dónde mira la cara (+1 o -1) sobre el eje."""
    ax = axis if side > 0 else {"X": "-X"}.get(axis, axis)
    loc = {"X": (x, 0, 0), "Z": (0, 0, x)}[axis]
    profile = [(r_pipe, -thickness - neck), (r_pipe * 1.06, -thickness - neck * 0.6), (r_pipe * 1.22, -thickness - 0.006),
               (r_pipe * 1.3, -thickness), (r_out, -thickness), (r_out, -0.003), (r_out * 0.74, -0.003), (r_out * 0.74, 0)]
    if axis == "Z" and side < 0:
        profile = [(r, -h) for r, h in profile]
    return L.lathe(name, profile, loc, material, ax, seg=48, bevel=0.0022)


# ------------------------------------------------------------------ Base y motor

def _skid():
    parts = [L.box("Deck", (2.5, 0.78, 0.012), (0, 0, 0.132), "Graphite", 0.003)]
    channel = [(-0.03, -0.07), (0.03, -0.07), (0.03, -0.058), (-0.018, -0.052), (-0.018, 0.052), (0.03, 0.058), (0.03, 0.07), (-0.03, 0.07)]
    for side in (-1, 1):
        web = [(u * side, v) for u, v in channel]
        parts.append(L.prism(f"Beam{side}", web, 2.6, (0, side * 0.42, 0.07), "Graphite", "X", 0.002))
        parts.append(L.box(f"Lip{side}", (2.5, 0.008, 0.05), (0, side * 0.394, 0.162), "Graphite", 0.002))
        parts.append(L.prism(f"End{side}", [(u * side, v) for u, v in [(-y, z) for y, z in channel]], 0.78, (side * 1.27, 0, 0.07), "Graphite", "Y", 0.002))
        parts.append(L.box(f"EndLip{side}", (0.008, 0.79, 0.05), (side * 1.246, 0, 0.162), "Graphite", 0.002))
        for x in (-1.12, 0.0, 1.12):
            # Oreja de anclaje al piso con su refuerzo.
            parts.append(L.prism(f"Lug{side}{x}", L.rounded(0.12, 0.09, 0.02, 3), 0.014, (x, side * 0.485, 0.007), "Graphite", "Z", 0.002))
            for dx in (-0.045, 0.045):
                parts.append(L.prism(f"Gusset{side}{x}{dx}", [(0, 0), (side * 0.055, 0), (side * 0.055, 0.012), (0, 0.075)], 0.007,
                                     (x + dx, side * 0.44, 0.012), "Graphite", "X", 0.001))
            parts += L.bolt(f"Anchor{side}{x}", 0.026, (x, side * 0.495, 0.0145), "Z", "Steel", True, 0.014)
        for x in (-0.75, 0.75):
            parts.append(L.lathe(f"Lift{side}{x}", [(0.022, 0), (0.022, 0.0012)], (x, side * 0.4385, 0.07), "Dark", "Y" if side > 0 else "-Y", 20))
    # Apoyos maquinados del motor y la canilla de drenaje de la bandeja.
    for side in (-1, 1):
        parts.append(L.box(f"Pad{side}", (0.72, 0.13, 0.036), (0.8, side * 0.17, 0.156), "Graphite", 0.004))
    parts.append(L.tube("Drain", [(1.0, -0.4, 0.1), (1.0, -0.47, 0.1), (1.0, -0.47, 0.045)], 0.011, "Steel", 10))
    return parts


def _motor():
    z, blue = 0.6, "PumpBlue"
    parts = [
        L.lathe("Frame", [(0.198, 0.4), (0.198, 1.2)], (0, 0, z), blue, "X", 48),
        # Escudo delantero con alojamiento del rodamiento.
        L.lathe("EndBell", [(0.06, 0.275), (0.085, 0.28), (0.09, 0.3), (0.12, 0.325), (0.2, 0.352), (0.232, 0.365), (0.24, 0.378), (0.24, 0.412), (0.2, 0.42)],
                (0, 0, z), blue, "X", 56, 0.003),
        L.lathe("BearingCap", [(0.036, 0.262), (0.056, 0.264), (0.058, 0.28)], (0, 0, z), blue, "X", 32, 0.002),
        L.lathe("RearBell", [(0.2, 1.175), (0.236, 1.18), (0.24, 1.188), (0.24, 1.208), (0.23, 1.214)], (0, 0, z), blue, "X", 56, 0.002),
        L.lathe("Shaft", [(0.026, 0.15), (0.028, 0.153), (0.028, 0.28)], (0, 0, z), "Steel", "X", 24),
        # Tapa del ventilador, de chapa, con la reja atrás.
        L.lathe("FanCover", [(0.232, 1.19), (0.241, 1.192), (0.241, 1.35), (0.234, 1.372), (0.214, 1.386), (0.19, 1.39), (0.188, 1.384), (0.045, 1.384), (0.043, 1.391), (0, 1.391)],
                (0, 0, z), "Graphite", "X", 56),
        L.lathe("FanDark", [(0.186, 1.3845), (0.186, 1.3852), (0.047, 1.3852)], (0, 0, z), "Dark", "X", 48),
    ]
    for k in range(4):
        parts.append(L.torus(f"Grille{k}", 0.072 + k * 0.032, 0.0036, (1.387, 0, z), "Graphite", rot=(0, 90, 0), major_seg=40, minor_seg=6))
    for k in range(6):
        a = TAU * k / 6
        parts.append(L.box(f"Spoke{k}", (0.005, 0.148, 0.009), (1.387, math.cos(a) * 0.115, z + math.sin(a) * 0.115), "Graphite", 0, rot=(math.degrees(a), 0, 0)))
    # Aletas a lo largo, como en un motor cerrado con ventilación externa.
    count = 40
    for k in range(count):
        a = TAU * (k + 0.5) / count
        deg = math.degrees(a)
        if abs(deg - 90) < 26 or abs(deg - 180) < 13:
            continue
        r = 0.214
        parts.append(L.box(f"Fin{k}", (0.752, 0.04, 0.0075), (0.795, math.cos(a) * r, z + math.sin(a) * r), blue, 0.0018, rot=(deg, 0, 0)))
    for bell, x in (("F", 0.395), ("R", 1.198)):
        for k in range(4):
            a = TAU * k / 4 + math.pi / 4
            y, h = math.cos(a) * 0.238, z + math.sin(a) * 0.238
            parts.append(L.lathe(f"Lug{bell}{k}", [(0.02, -0.018), (0.02, 0.018)], (x, y, h), blue, "X", 16, 0.002))
            parts += L.bolt(f"LugBolt{bell}{k}", 0.017, (x + (-0.018 if bell == "F" else 0.018), y, h), "-X" if bell == "F" else "X")
    # Patas de fundición con nervios.
    for side in (-1, 1):
        leg = [(side * 0.1, 0.43), (side * 0.155, 0.45), (side * 0.2, 0.3), (side * 0.235, 0.2), (side * 0.235, 0.175), (side * 0.11, 0.175), (side * 0.11, 0.2), (side * 0.135, 0.3)]
        for x in (0.52, 1.08):
            parts.append(L.prism(f"Leg{side}{x}", leg, 0.15, (x, 0, 0), blue, "X", 0.005))
            parts += L.bolt(f"FootBolt{side}{x}", 0.024, (x, side * 0.215, 0.2), "Z", "Steel", True, 0.01)
        parts.append(L.box(f"Rail{side}", (0.7, 0.05, 0.03), (0.8, side * 0.135, 0.19), blue, 0.004))
    # Caja de bornes con prensacable y caño flexible hasta la base.
    parts += [
        L.box("BoxNeck", (0.17, 0.15, 0.07), (0.72, 0, z + 0.215), blue, 0.006),
        L.box("TerminalBox", (0.23, 0.2, 0.085), (0.72, 0, z + 0.285), blue, 0.012),
        L.box("TerminalLid", (0.242, 0.212, 0.018), (0.72, 0, z + 0.335), blue, 0.006),
        L.lathe("Gland", [(0.03, 0), (0.03, 0.014), (0.022, 0.016), (0.022, 0.03), (0.027, 0.032), (0.027, 0.046), (0.019, 0.054)], (0.72, 0.098, z + 0.285), "Steel", "Y", 6),
        L.tube("Conduit", [(0.72, 0.14, z + 0.285), (0.72, 0.31, z + 0.285), (0.72, 0.31, 0.3), (0.72, 0.31, 0.14)], 0.016, "Dark", 12, 8),
        L.lathe("Eyebolt", [(0.018, 0), (0.018, 0.012), (0.01, 0.016), (0.01, 0.03)], (0.98, 0, z + 0.2), "Steel", "Z", 16),
        L.torus("Eye", 0.024, 0.0075, (0.98, 0, z + 0.252), "Steel", rot=(90, 0, 0), major_seg=24, minor_seg=10),
        L.lathe("EyeBoss", [(0.03, -0.02), (0.026, 0.004)], (0.98, 0, z + 0.2), blue, "Z", 20, 0.002),
    ]
    for sx in (-1, 1):
        for sy in (-1, 1):
            parts += L.bolt(f"LidBolt{sx}{sy}", 0.011, (0.72 + sx * 0.104, sy * 0.09, z + 0.344), "Z", "Steel", False)
    # Chapa de características, sobre un respaldo liso del lado del pasillo.
    parts += [
        L.box("PlateBack", (0.2, 0.05, 0.1), (0.8, -0.205, z), blue, 0.004),
        L.box("NamePlate", (0.17, 0.0025, 0.082), (0.8, -0.2312, z), "White", 0.0006),
        L.text("Plate1", "MOTOR TRIFÁSICO", 0.0145, (0.8, -0.2327, z + 0.027), "Dark"),
        L.text("Plate2", "15 kW   20 HP   1470 rpm", 0.0098, (0.8, -0.2327, z + 0.008), "Dark"),
        L.text("Plate3", "380 V   29 A   50 Hz   cos φ 0,86", 0.0082, (0.8, -0.2327, z - 0.009), "Dark"),
        L.text("Plate4", "IP 55   Aisl. F   132 kg", 0.0082, (0.8, -0.2327, z - 0.025), "Dark"),
    ]
    # Flecha de sentido de giro.
    arrow = [(-0.05, 0.007), (0.018, 0.007), (0.018, 0.02), (0.05, 0), (0.018, -0.02), (0.018, -0.007), (-0.05, -0.007)]
    parts.append(L.prism("Turn", arrow, 0.0025, (1.28, -0.2415, z), "Yellow", "Y"))
    return parts


def _bracket():
    z, blue = 0.6, "PumpBlue"
    parts = [
        # Soporte de rodamientos entre la bomba y el acople.
        L.lathe("BearingHousing", [(0.075, -0.13), (0.11, -0.128), (0.115, -0.118), (0.115, -0.1), (0.088, -0.092), (0.084, 0.03), (0.098, 0.036), (0.102, 0.045), (0.102, 0.068), (0.07, 0.078), (0.045, 0.08)],
                (0, 0, z), blue, "X", 40, 0.002),
        L.lathe("PumpShaft", [(0.028, -0.16), (0.028, 0.16)], (0, 0, z), "Steel", "X", 24),
        L.prism("BracketLeg", [(-0.05, 0.16), (0.05, 0.16), (0.03, 0.3), (0.028, 0.53), (-0.028, 0.53), (-0.03, 0.3)], 0.09, (-0.02, 0, 0), blue, "X", 0.004),
        L.box("BracketFoot", (0.13, 0.24, 0.022), (-0.02, 0, 0.149), blue, 0.004),
        L.lathe("OilCap", [(0.013, 0), (0.013, 0.02), (0.018, 0.022), (0.018, 0.036), (0.012, 0.042)], (-0.04, 0, z + 0.083), "Steel", "Z", 12),
        # Pie de la carcasa: dos patas y placa.
        L.box("CasingFoot", (0.36, 0.5, 0.028), (-0.4, 0, 0.152), blue, 0.005),
    ]
    for side in (-1, 1):
        parts += L.bolt(f"BracketBolt{side}", 0.018, (-0.02, side * 0.095, 0.16))
        leg = [(side * 0.09, 0.16), (side * 0.215, 0.16), (side * 0.205, 0.26), (side * 0.2, 0.42), (side * 0.12, 0.42), (side * 0.1, 0.3)]
        parts.append(L.prism(f"CasingLeg{side}", leg, 0.17, (-0.4, 0, 0), blue, "X", 0.006))
        parts.append(L.prism(f"CasingRib{side}", [(-0.15, 0.16), (0.15, 0.16), (0.09, 0.36), (-0.09, 0.36)], 0.02, (-0.4, side * 0.165, 0), blue, "Y", 0.003))
        for dx in (-0.14, 0.14):
            parts += L.bolt(f"CasingBolt{side}{dx}", 0.022, (-0.4 + dx, side * 0.22, 0.166), "Z", "Steel", True, 0.008)
    return parts


@asset
def PumpSkid():
    root = L.empty("PumpSkid")
    L.join("Skid", _skid(), root)
    L.join("Motor", _motor(), root)
    L.join("Bracket", _bracket(), root)


# ------------------------------------------------------------------ Carcasa y acople

def _volute(material):
    """Voluta en espiral: la sección crece en el sentido de giro hasta la descarga."""
    steps, around = 56, 18
    verts, faces = [], []
    for i in range(steps + 1):
        t = i / steps
        a = math.pi / 2 + t * TAU
        radial, half = 0.05 + 0.034 * t, 0.082 + 0.03 * t
        center = 0.155 + radial
        for k in range(around):
            b = TAU * k / around
            cb, sb = math.cos(b), math.sin(b)
            # Superelipse: panza redonda con flancos algo planos, como una fundición.
            u = math.copysign(abs(cb) ** 0.8, cb) * radial
            w = math.copysign(abs(sb) ** 0.8, sb) * half
            r = center + u
            verts.append((w, math.cos(a) * r, math.sin(a) * r))
    for i in range(steps):
        for k in range(around):
            j = (k + 1) % around
            faces.append([i * around + k, i * around + j, (i + 1) * around + j, (i + 1) * around + k])
    faces += [list(range(around)), list(range(steps * around, (steps + 1) * around))]
    return L.mesh("Volute", verts, faces, material, smooth_angle=60)


@asset
def PumpCasing():
    root = L.empty("PumpCasing")
    blue = "PumpBlue"
    parts = [
        _volute(blue),
        L.lathe("Core", [(0.1, -0.12), (0.135, -0.112), (0.17, -0.085), (0.2, -0.075), (0.2, 0.09), (0.262, 0.095), (0.268, 0.102), (0.268, 0.14), (0.24, 0.142)],
                (0, 0, 0), blue, "X", 64, 0.003),
        # Tapa trasera con cuello hacia la caja del sello.
        L.lathe("BackCover", [(0.262, 0.146), (0.268, 0.152), (0.268, 0.178), (0.2, 0.186), (0.15, 0.2), (0.125, 0.225), (0.118, 0.25), (0.112, 0.252)],
                (0, 0, 0), blue, "X", 64, 0.003),
        L.lathe("Gasket", [(0.258, 0.138), (0.264, 0.14), (0.264, 0.147), (0.25, 0.15)], (0, 0, 0), "Dark", "X", 48),
        L.lathe("SealHousing", [(0.095, 0.24), (0.095, 0.268), (0.074, 0.27), (0.07, 0.29), (0.05, 0.296), (0.032, 0.298)], (0, 0, 0), "Graphite", "X", 40, 0.002),
        L.lathe("SuctionNozzle", [(0.115, -0.09), (0.102, -0.13), (0.096, -0.18), (0.096, -0.24)], (0, 0, 0), blue, "X", 40),
        flange("SuctionFlange", 0.096, 0.15, -0.3175, -1, blue),
        # Cuello de cisne de la descarga, centrado.
        L.lathe("DischargeNozzle", [(0.142, 0.15), (0.134, 0.21), (0.118, 0.265), (0.1, 0.315), (0.086, 0.36), (0.085, 0.4)], (0, 0, 0), blue, "Z", 40),
        flange("DischargeFlange", 0.085, 0.14, 0.4625, 1, blue, axis="Z"),
        # Tapón de drenaje donde se conecta la purga.
        L.lathe("DrainBoss", [(0.045, 0.06), (0.036, 0.14), (0.034, 0.17), (0.03, 0.175)], (0, 0, -0.27), blue, "-Y", 20, 0.002),
        L.lathe("VentBoss", [(0.022, 0.15), (0.018, 0.2)], (0.0, 0, 0), blue, "-Y", 16),
        L.box("PlateP", (0.1, 0.003, 0.045), (0.0, -0.302, 0.045), "Steel", 0.0008),
    ]
    parts += L.bolt_circle("BoltS", 8, 0.124, (-0.2895, 0, 0), 0.019, "X", offset=TAU / 16)
    parts += L.bolt_circle("BoltD", 8, 0.115, (0, 0, 0.4625), 0.018, "Z", offset=TAU / 16)
    parts += L.bolt_circle("BoltC", 12, 0.234, (0.183, 0, 0), 0.021, "X", offset=TAU / 24, stud=0.008)
    parts += L.bolt_circle("BoltG", 4, 0.084, (0.268, 0, 0), 0.013, "X", offset=TAU / 8, stud=0.012)
    # Nervios de la tapa y flecha de giro fundida.
    for k in range(6):
        a = TAU * k / 6
        parts.append(L.box(f"Rib{k}", (0.03, 0.095, 0.012), (0.196, math.cos(a) * 0.165, math.sin(a) * 0.165), blue, 0.003, rot=(math.degrees(a), 0, 0)))
    # Sin número de equipo: el mismo modelo se usa para la bomba de reserva P-102.
    parts.append(L.text("Tag", "BOMBA CENTRÍFUGA", 0.0088, (0.0, -0.3038, 0.053), "Dark"))
    parts.append(L.text("Tag2", "90 m³/h   40 m", 0.0088, (0.0, -0.3038, 0.037), "Dark"))
    L.join("Casing", parts, root)


@asset
def Coupling():
    root = L.empty("Coupling")
    parts = [L.lathe("Spider", [(0.076, -0.009), (0.076, 0.009)], (0, 0, 0), "Dark", "X", 40)]
    for side, ax in ((-1, "-X"), (1, "X")):
        parts.append(L.lathe(f"Hub{ax}", [(0.082, 0.009), (0.085, 0.012), (0.085, 0.045), (0.08, 0.05), (0.056, 0.053), (0.052, 0.056), (0.052, 0.092), (0.047, 0.096), (0.028, 0.096)],
                             (0, 0, 0), "Steel", ax, 40, 0.0015))
        parts += L.bolt(f"Set{ax}", 0.012, (side * 0.074, 0, 0.0515), "Z", "Dark", False)
        for k in range(3):
            # Garras que entran en el elemento elástico.
            a = TAU * k / 3 + (math.pi / 3 if side > 0 else 0)
            parts.append(L.box(f"Jaw{ax}{k}", (0.02, 0.026, 0.05), (0, math.cos(a) * 0.063, math.sin(a) * 0.063), "Steel", 0.003, rot=(math.degrees(a), 0, 0)))
    # Marca pintada: deja ver si el eje gira.
    parts.append(L.box("Marker", (0.032, 0.022, 0.003), (-0.028, 0, 0.0852), "Yellow", 0.001))
    parts.append(L.box("Marker2", (0.032, 0.022, 0.003), (0.028, 0, 0.0852), "Yellow", 0.001))
    L.join("CouplingMesh", parts, root)


@asset
def CouplingGuard():
    """Protector del acople: chapa perforada en U invertida. Origen en el eje de la bomba."""
    root = L.empty("CouplingGuard")
    radius, foot, half = 0.15, -0.435, 0.165
    path = [(-radius, foot + i * (-foot) / 14) for i in range(14)]
    path += [(-math.cos(math.pi * i / 20) * radius, math.sin(math.pi * i / 20) * radius) for i in range(21)]
    path += [(radius, -(i + 1) * (-foot) / 14) for i in range(14)]
    cols = [-half, -0.125, -0.02, 0.02, 0.125, half]
    verts = [(x, y, z) for y, z in path for x in cols]
    width, faces = len(cols), []
    for i in range(len(path) - 1):
        for c in range(width - 1):
            slot = c in (1, 3) and i % 2 == 1 and 2 <= i <= len(path) - 4
            if not slot:
                faces.append([i * width + c, i * width + c + 1, (i + 1) * width + c + 1, (i + 1) * width + c])
    sheet = L.mesh("Sheet", verts, faces, "Yellow", smooth_angle=40)
    L.solidify(sheet, 0.005)
    parts = [sheet]
    for side in (-1, 1):
        parts.append(L.box(f"Foot{side}", (half * 2, 0.05, 0.006), (0, side * (radius + 0.022), foot + 0.003), "Yellow", 0.0015))
        for x in (-0.11, 0.11):
            parts += L.bolt(f"Bolt{side}{x}", 0.017, (x, side * (radius + 0.028), foot + 0.006))
        hoop = [(side * half, y * 1.0, z) for y, z in path[::2] + [path[-1]]]
        parts.append(L.tube(f"Hem{side}", hoop, 0.0055, "Yellow", 8, 1))
    # Aviso en el lateral que mira al pasillo.
    parts.append(L.box("Sign", (0.2, 0.002, 0.06), (0, -radius - 0.0062, -0.3), "Dark", 0.0005))
    parts.append(L.text("SignText", "NO RETIRAR\nEN MARCHA", 0.022, (0, -radius - 0.0076, -0.3), "Yellow"))
    L.join("Guard", parts, root)


# ------------------------------------------------------------------ Cañerías, válvulas y manómetro

@asset
def Flange():
    """Par de bridas soldadas a la cañería (eje Z), con junta y espárragos."""
    root = L.empty("Flange")
    parts = [L.lathe("Gasket", [(0.092, -0.004), (0.092, 0.004)], (0, 0, 0), "Dark", "Z", 40)]
    for side in (-1, 1):
        parts.append(flange(f"Half{side}", 0.071, 0.13, -side * 0.0025, side, "PipeGreen", 0.024, axis="Z"))
    for k in range(8):
        a = TAU * (k + 0.5) / 8
        x, y = math.cos(a) * 0.106, math.sin(a) * 0.106
        parts.append(L.lathe(f"Stud{k}", [(0.0075, -0.05), (0.0075, 0.05)], (x, y, 0), "Steel", "Z", 8))
        parts.append(L.lathe(f"NutT{k}", [(0.0135, 0.0265), (0.0135, 0.0395)], (x, y, 0), "Steel", "Z", 6, 0.0012, 1))
        parts.append(L.lathe(f"NutB{k}", [(0.0135, -0.0395), (0.0135, -0.0265)], (x, y, 0), "Steel", "Z", 6, 0.0012, 1))
    L.join("FlangeMesh", parts, root)


@asset
def BallValve():
    """Válvula esférica bridada. Eje de cañería en X; vástago hacia +Z (pivot de la palanca en z=0.16)."""
    root = L.empty("BallValve")
    parts = [
        L.lathe("Body", [(0.07, -0.135), (0.072, -0.1), (0.08, -0.082), (0.098, -0.055), (0.104, -0.025), (0.104, 0.012), (0.112, 0.016), (0.112, 0.034), (0.1, 0.038), (0.088, 0.06), (0.074, 0.085), (0.07, 0.1), (0.07, 0.135)],
                (0, 0, 0), "Steel", "X", 48),
        flange("FlangeA", 0.07, 0.13, -0.15, -1, "Steel", 0.022, neck=0.02),
        flange("FlangeB", 0.07, 0.13, 0.15, 1, "Steel", 0.022, neck=0.02),
        L.lathe("Neck", [(0.046, 0.08), (0.04, 0.1), (0.04, 0.118), (0.05, 0.12), (0.05, 0.13), (0.03, 0.132), (0.022, 0.142), (0.013, 0.143), (0.013, 0.158)], (0, 0, 0), "Steel", "Z", 28, 0.0012),
        L.prism("StopPlate", [(-0.035, -0.032), (0.035, -0.032), (0.035, 0.012), (0.012, 0.044), (-0.035, 0.044)], 0.006, (0, 0, 0.136), "Steel", "Z", 0.001),
        L.box("Tag", (0.075, 0.002, 0.032), (-0.028, -0.1045, 0), "White", 0.0005),
        L.text("TagText", "DN 100  PN 16", 0.0095, (-0.028, -0.1059, 0.004), "Dark"),
    ]
    # Junta partida del cuerpo y bridas a la cañería.
    parts += L.bolt_circle("BodyBolt", 6, 0.1, (0.034, 0, 0), 0.0135, "X", "Graphite", washer=False, stud=0.004)
    parts += L.bolt_circle("BoltA", 8, 0.106, (-0.128, 0, 0), 0.016, "X", "Graphite", TAU / 16)
    parts += L.bolt_circle("BoltB", 8, 0.106, (0.128, 0, 0), 0.016, "-X", "Graphite", TAU / 16)
    L.join("ValveBody", parts, root)


@asset
def ValveHandle():
    """Palanca de válvula; pivot en el origen, la palanca se extiende hacia +X (abierta = paralela a la cañería)."""
    root = L.empty("ValveHandle")
    outline = [(math.cos(a) * 0.028, math.sin(a) * 0.028) for a in [math.radians(50 + 260 * i / 14) for i in range(15)]]
    outline += [(0.05, -0.015), (0.075, -0.015), (0.075, 0.015), (0.05, 0.015)]
    side = [(0.06, 0.013), (0.1, 0.018), (0.125, 0.032), (0.285, 0.032), (0.285, 0.026), (0.128, 0.026), (0.104, 0.012), (0.06, 0.007)]
    grip = [(0.0, 0.0), (0.012, 0.0008), (0.0155, 0.006), (0.0155, 0.128), (0.017, 0.132), (0.017, 0.14), (0.012, 0.142)]
    sleeve = L.lathe("Grip", grip, (0, 0, 0), "Dark", "-X", 20)
    sleeve.scale = (1, 1.15, 0.62)
    sleeve.location = (0.302, 0, 0.029)
    parts = [
        L.prism("Hub", outline, 0.008, (0, 0, 0.01), "Steel", "Z", 0.0012),
        L.prism("Lever", side, 0.03, (0, 0, 0), "Red", "Y", 0.0012),
        sleeve,
        L.lathe("Stem", [(0.0105, -0.004), (0.0105, 0.03)], (0, 0, 0), "Steel", "Z", 16),
    ]
    parts += L.bolt("Nut", 0.024, (0, 0, 0.0145))
    L.join("Handle", parts, root)


@asset
def BleedValve():
    """Válvula chica de purga: entra por +Y, descarga por un caño que llega al centro del balde (0, -0.19, -0.071) y la palanca va adelante (y=-0.04)."""
    root = L.empty("BleedValve")
    parts = [
        L.lathe("Body", [(0.022, -0.036), (0.027, -0.032), (0.034, -0.016), (0.034, 0.016), (0.027, 0.032), (0.022, 0.036)], (0, 0, 0), "Steel", "Z", 28),
        L.lathe("HexIn", [(0.024, 0.026), (0.026, 0.028), (0.026, 0.046), (0.024, 0.048)], (0, 0, 0), "Steel", "Y", 6, 0.0012, 1),
        L.lathe("Nipple", [(0.015, 0.02), (0.015, 0.1)], (0, 0, 0), "Steel", "Y", 20),
        L.lathe("HexOutlet", [(0.022, -0.046), (0.0245, -0.044), (0.0245, -0.034), (0.022, -0.032)], (0, 0, 0), "Steel", "Z", 6),
        L.tube("Spout", [(0, 0, -0.03), (0, 0, -0.054), (0, -0.19, -0.054), (0, -0.19, -0.071)], 0.0095, "Steel", 16, 8),
        L.lathe("SpoutRing", [(0.0095, -0.0715), (0.0118, -0.0705), (0.0118, -0.0655), (0.0095, -0.0645)], (0, -0.19, 0), "Steel", "Z", 20),
        L.lathe("Bonnet", [(0.02, 0.02), (0.018, 0.034), (0.011, 0.036), (0.011, 0.046)], (0, 0, 0), "Steel", "-Y", 20),
    ]
    L.join("BleedBody", parts, root)


@asset
def Gauge():
    """Manómetro con el dial mirando a -Y. El pivot de la aguja va en (0, -0.021, 0); 0 a 10 bar en 270 grados."""
    root = L.empty("Gauge")
    parts = [
        L.lathe("Case", [(0.03, -0.024), (0.076, -0.022), (0.084, -0.016), (0.086, -0.008), (0.086, 0.01), (0.093, 0.011), (0.095, 0.016), (0.095, 0.024), (0.091, 0.029), (0.084, 0.03), (0.081, 0.019), (0.081, 0.016)],
                (0, 0, 0), "Steel", "-Y", 64),
        L.lathe("Dial", [(0.0815, 0.012), (0.0815, 0.0175)], (0, 0, 0), "White", "-Y", 64),
        # Conexión trasera con tuerca y sifón hasta la cañería.
        L.lathe("Hex", [(0.02, 0.022), (0.02, 0.04)], (0, 0, 0), "Steel", "Y", 6, 0.0015, 1),
        L.lathe("Socket", [(0.0115, 0.02), (0.0115, 0.09)], (0, 0, 0), "Steel", "Y", 16),
    ]
    for i in range(51):
        bar = i / 5
        a = math.radians(-135 + 270 * i / 50)
        major = i % 5 == 0
        length = 0.0115 if major else 0.0065
        r = 0.0745 - length / 2
        parts.append(L.box(f"Tick{i}", (0.0019 if major else 0.0010, 0.0008, length), (math.sin(a) * r, -0.0178, math.cos(a) * r), "Dark", 0, rot=(0, math.degrees(a), 0)))
        if major and int(bar) % 2 == 0:
            parts.append(L.text(f"N{i}", str(int(bar)), 0.0155, (math.sin(a) * 0.053, -0.0178, math.cos(a) * 0.053), "Dark"))
    # Zona roja desde 8 bar.
    band, inner, outer = [], 0.0755, 0.0792
    angles = [math.radians(81 + 54 * i / 14) for i in range(15)]
    band += [(math.sin(a) * outer, math.cos(a) * outer) for a in angles] + [(math.sin(a) * inner, math.cos(a) * inner) for a in reversed(angles)]
    parts.append(L.prism("RedZone", band, 0.0008, (0, -0.0178, 0), "Red", "Y"))
    parts.append(L.text("Unit", "bar", 0.013, (0, -0.0178, -0.03), "Dark"))
    L.join("GaugeBody", parts, root)


@asset
def GaugeNeedle():
    root = L.empty("GaugeNeedle")
    shape = [(-0.0032, -0.02), (0.0032, -0.02), (0.0022, 0.0), (0.0007, 0.066), (-0.0007, 0.066), (-0.0022, 0.0)]
    parts = [
        L.prism("Needle", shape, 0.0012, (0, 0, 0), "Red", "Y"),
        L.lathe("Cap", [(0.0075, -0.001), (0.0075, 0.003), (0.0055, 0.0045)], (0, 0, 0), "Dark", "-Y", 20),
    ]
    L.join("Needle", parts, root)
