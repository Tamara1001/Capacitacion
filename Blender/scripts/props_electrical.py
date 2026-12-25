"""Tablero TG-1, seccionadores y botonera de campo. Todo mira a -Y."""
import math

import loto_lib as L
from loto_lib import asset

TAU = 2 * math.pi


def screw(name, r, loc, material="Steel"):
    """Tornillo de cabeza redonda con ranura, visto de frente."""
    x, y, z = loc
    return [
        L.lathe(name, [(r, -0.0005), (r, r * 0.25), (r * 0.7, r * 0.55), (0, r * 0.65)], loc, material, "-Y", 14),
        L.box(name + "S", (r * 1.3, 0.0006, r * 0.28), (x, y - r * 0.62, z), "Dark", 0, rot=(0, 35, 0)),
    ]


def hinge(name, loc, length=0.09, material="Steel"):
    x, y, z = loc
    parts = [L.lathe(name, [(0.006, -length / 2), (0.0075, -length / 2 + 0.002), (0.0075, length / 2 - 0.002), (0.006, length / 2)], loc, material, "Z", 14)]
    for k in (-1, 1):
        parts.append(L.lathe(f"{name}K{k}", [(0.0082, -0.001), (0.0082, 0.001)], (x, y, z + k * length / 6), "Dark", "Z", 14))
    return parts


@asset
def ElectricalCabinet():
    """Gabinete de dos puertas; origen en el centro. Los seccionadores van apoyados en la placa de montaje."""
    root = L.empty("ElectricalCabinet")
    paint = "Panel"
    parts = [
        L.box("Shell", (1.8, 0.195, 1.5), (0, 0.0125, 0), paint, 0.008),
        # Techo a dos caídas hacia adelante, con goterón.
        L.prism("Hood", [(0.13, 0.75), (-0.15, 0.75), (-0.15, 0.768), (0.13, 0.8)], 1.87, (0, 0, 0), paint, "X", 0.003),
        L.box("Plinth", (1.78, 0.18, 0.09), (0, 0.01, -0.795), "Graphite", 0.004),
        L.box("GasketL", (0.872, 0.004, 1.452), (-0.447, -0.087, 0), "Dark", 0),
        L.box("GasketR", (0.872, 0.004, 1.452), (0.447, -0.087, 0), "Dark", 0),
    ]
    for side in (-1, 1):
        parts.append(L.prism(f"Door{side}", L.rounded(0.884, 1.466, 0.008, 3), 0.02, (side * 0.4465, -0.099, 0), paint, "Y", 0.004, 3))
        for z in (-0.6, 0.6):
            parts += hinge(f"Hinge{side}{z}", (side * 0.8955, -0.104, z))
        # Ventilación: lamas estampadas de verdad, abajo de cada puerta.
        for k in range(7):
            z = -0.665 + k * 0.024
            parts.append(L.prism(f"Vent{side}{k}", [(-0.1085, z - 0.0085), (-0.1185, z - 0.0085), (-0.1185, z - 0.006), (-0.1085, z + 0.0085)], 0.2, (side * 0.68, 0, 0), paint, "X", 0.0008))
            parts.append(L.box(f"VentGap{side}{k}", (0.19, 0.001, 0.004), (side * 0.68, -0.1093, z - 0.0105), "Dark", 0))
    # Cierre: manija giratoria con cerradura y dos cierres de cuarto de vuelta.
    parts += [
        L.prism("HandlePlate", L.rounded(0.034, 0.15, 0.016, 5), 0.006, (0.05, -0.112, -0.52), "Dark", "Y", 0.001),
        L.prism("HandleGrip", L.rounded(0.02, 0.105, 0.009, 5), 0.014, (0.05, -0.124, -0.53), "Steel", "Y", 0.003),
        L.lathe("HandleHub", [(0.013, 0), (0.013, 0.018), (0.01, 0.021)], (0.05, -0.115, -0.478), "Steel", "-Y", 24),
    ]
    # Placa de montaje de los seccionadores, con marco y tornillos.
    parts.append(L.prism("Mounting", L.rounded(1.6, 0.7, 0.012, 3), 0.004, (0, -0.1105, 0.05), "Dark", "Y", 0.001))
    for sx in (-1, 1):
        for sz in (-1, 1):
            parts += screw(f"MountScrew{sx}{sz}", 0.008, (sx * 0.778, -0.1125, 0.05 + sz * 0.328))
    # Triángulo de riesgo eléctrico.
    def tri(r):
        return [(math.sin(TAU * k / 3) * r, math.cos(TAU * k / 3) * r) for k in range(3)]

    bolt = [(0.004, 0.026), (-0.012, -0.004), (-0.001, -0.002), (-0.005, -0.022), (0.012, 0.006), (0.002, 0.004), (0.009, 0.026)]
    parts += [
        L.prism("RiskEdge", tri(0.066), 0.0012, (-0.72, -0.1095, 0.565), "Dark", "Y"),
        L.prism("Risk", tri(0.055), 0.0012, (-0.72, -0.1102, 0.565), "Yellow", "Y"),
        L.prism("RiskBolt", bolt, 0.0012, (-0.72, -0.1109, 0.562), "Dark", "Y"),
    ]
    # Bandeja y caños que suben al techo.
    for k, x in enumerate((0.58, 0.68, 0.78)):
        parts += [
            L.lathe(f"Pipe{k}", [(0.021, 0.77), (0.021, 2.68)], (x, 0.03, 0), "Steel", "Z", 20),
            L.lathe(f"Coupler{k}", [(0.028, 0.772), (0.032, 0.776), (0.032, 0.8), (0.026, 0.804), (0.026, 0.835), (0.022, 0.838)], (x, 0.03, 0), "Steel", "Z", 20),
        ]
    for z in (1.35, 2.2):
        parts.append(L.box(f"Strap{z}", (0.32, 0.012, 0.03), (0.68, 0.006, z), "Steel", 0.002))
        parts.append(L.box(f"StrapBack{z}", (0.34, 0.03, 0.04), (0.68, 0.062, z), "Steel", 0.002))
    L.join("CabinetBody", parts, root)


@asset
def DisconnectSwitch():
    """Seccionador; el pivot de la palanca va en (0, -0.07, 0)."""
    root = L.empty("DisconnectSwitch")
    paint = "GreyPaint"
    parts = [
        L.box("Box", (0.292, 0.09, 0.412), (0, 0.015, 0), paint, 0.006),
        L.box("Seal", (0.28, 0.006, 0.4), (0, -0.031, 0), "Dark", 0),
        L.prism("Door", L.rounded(0.3, 0.42, 0.014, 4), 0.026, (0, -0.047, 0), paint, "Y", 0.005, 3),
    ]
    for z in (-0.14, 0.14):
        parts += hinge(f"Hinge{z}", (-0.151, -0.04, z), 0.06)
    for sx in (-1, 1):
        for sz in (-1, 1):
            parts += screw(f"Screw{sx}{sz}", 0.0065, (sx * 0.133, -0.06, sz * 0.193))
    # Mirilla con marco: deja ver las cuchillas.
    parts += [
        L.prism("WindowFrame", L.rounded(0.134, 0.074, 0.01, 4), 0.006, (0, -0.0615, 0.15), "Dark", "Y", 0.0015),
        L.prism("Window", L.rounded(0.112, 0.052, 0.005, 3), 0.002, (0, -0.0652, 0.15), "Graphite", "Y"),
    ]
    for k in range(3):
        parts.append(L.box(f"Blade{k}", (0.006, 0.001, 0.036), (-0.03 + k * 0.03, -0.0666, 0.15), "Steel", 0))
    # Placa del mando con las posiciones.
    ring = [(0.062, 0), (0.062, 0.003), (0.058, 0.0045), (0.04, 0.0045), (0.038, 0.009), (0.03, 0.01)]
    parts += [
        L.lathe("DialPlate", ring, (0, -0.06, 0), "Dark", "-Y", 48),
        L.text("On", "I  ON", 0.018, (0.079, -0.0604, 0.045), "Dark"),
        L.text("Off", "O  OFF", 0.018, (0.082, -0.0604, -0.047), "Dark"),
        L.text("Rating", "3 x 63 A   690 V", 0.0095, (-0.07, -0.0604, -0.178), "Dark"),
    ]
    # Oreja fija del candado: con la palanca en OFF, el ojo de la palanca queda al lado y el arco pasa por los dos.
    ear = [(-0.055, -0.1045), (-0.116, -0.1045), (-0.124, -0.098), (-0.124, -0.085), (-0.116, -0.0785), (-0.055, -0.0785)]
    parts.append(L.prism("Hasp", ear, 0.003, (0.028, 0, 0), "Steel", "X", 0.0008))
    for s, ax in ((-1, "-X"), (1, "X")):
        parts.append(L.lathe(f"HaspHole{s}", [(0.0055, 0.0015), (0.0055, 0.0018)], (0.028, -0.112, -0.0915), "Dark", ax, 14))
    # Prensacables de entrada y salida.
    for x in (-0.07, 0.07):
        parts.append(L.lathe(f"Gland{x}", [(0.02, 0.2), (0.02, 0.214), (0.0155, 0.216), (0.0155, 0.226), (0.0185, 0.228), (0.0185, 0.24), (0.012, 0.246)], (x, 0.012, 0), "Dark", "Z", 12))
        parts.append(L.lathe(f"GlandB{x}", [(0.02, -0.2), (0.02, -0.214), (0.0155, -0.216), (0.0155, -0.226), (0.0185, -0.228), (0.0185, -0.24), (0.012, -0.246)], (x, 0.012, 0), "Dark", "Z", 12))
    L.join("SwitchBody", parts, root)


@asset
def SwitchLever():
    """Palanca del seccionador: pivot en el origen, apunta a +Z (ON)."""
    root = L.empty("SwitchLever")
    arm = [(-0.024, 0.0), (-0.017, -0.017), (0.0, -0.024), (0.017, -0.017), (0.024, 0.0), (0.021, 0.03), (0.0135, 0.06), (0.0125, 0.125), (-0.0125, 0.125), (-0.0135, 0.06), (-0.021, 0.03)]
    grip = [(0.0, 0.0), (0.012, 0.0), (0.0165, 0.006), (0.0165, 0.012), (0.0145, 0.02), (0.0165, 0.04), (0.0165, 0.066), (0.0145, 0.084), (0.018, 0.094), (0.018, 0.1), (0.011, 0.108), (0.0, 0.11)]
    parts = [
        L.lathe("Hub", [(0.034, 0.0), (0.034, 0.012), (0.03, 0.016), (0.02, 0.017)], (0, 0.004, 0), "Dark", "-Y", 32, 0.001),
        L.prism("Arm", arm, 0.013, (0, -0.0195, 0), "Red", "Y", 0.0025, 3),
        L.lathe("Grip", grip, (0, -0.0195, 0.112), "Red", "Z", 24),
        # Ojo para el candado: queda vertical y mirando de costado cuando la palanca baja a OFF (150 grados).
        L.box("LockEye", (0.003, 0.036, 0.026), (0.0111, -0.036, 0.0992), "Steel", 0.0008, rot=(0, 30, 0)),
        L.lathe("HubCap", [(0.013, 0.026), (0.013, 0.031), (0.01, 0.033)], (0, 0, 0), "Steel", "-Y", 6),
    ]
    L.join("Lever", parts, root)


@asset
def ControlStation():
    """Botonera local sobre pedestal; origen en el piso. Botones en z=1.29, frente -Y."""
    root = L.empty("ControlStation")
    parts = [
        L.prism("BasePlate", L.rounded(0.3, 0.3, 0.025, 4), 0.012, (0, 0, 0.006), "Steel", "Z", 0.002),
        L.lathe("Post", [(0.036, 0.012), (0.036, 1.115)], (0, 0, 0), "Steel", "Z", 28),
        L.lathe("Weld", [(0.044, 0.012), (0.041, 0.017), (0.0362, 0.021)], (0, 0, 0), "Steel", "Z", 28),
        L.box("Box", (0.32, 0.12, 0.34), (0, 0.015, 1.3), "Yellow", 0.012),
        L.box("Seal", (0.31, 0.006, 0.33), (0, -0.046, 1.3), "Dark", 0),
        L.prism("Lid", L.rounded(0.34, 0.36, 0.022, 5), 0.03, (0, -0.0635, 1.3), "Yellow", "Y", 0.006, 3),
        L.prism("Roof", [(0.085, 1.505), (-0.12, 1.49), (-0.12, 1.484), (0.085, 1.498)], 0.37, (0, 0, 0), "Yellow", "X", 0.001),
        L.box("Bracket", (0.13, 0.05, 0.04), (0, 0.015, 1.118), "Steel", 0.004),
        L.text("Name", "BOMBA P-101", 0.02, (0, -0.0789, 1.165), "Dark"),
    ]
    for sx in (-1, 1):
        for sy in (-1, 1):
            parts += L.bolt(f"Anchor{sx}{sy}", 0.022, (sx * 0.115, sy * 0.115, 0.0125), "Z", "Steel", True, 0.012)
            parts += screw(f"LidScrew{sx}{sy}", 0.0065, (sx * 0.152, -0.0785, 1.3 + sy * 0.162))
        gusset = [(sx * 0.034, 0.012), (sx * 0.105, 0.012), (sx * 0.105, 0.02), (sx * 0.034, 0.1)]
        parts.append(L.prism(f"Gusset{sx}", gusset, 0.007, (0, 0, 0), "Steel", "Y", 0.001))
        # Aro metálico y placa negra detrás de cada pulsador.
        x = sx * 0.075
        parts.append(L.lathe(f"Guard{sx}", [(0.043, 0.0), (0.043, 0.012), (0.04, 0.0145), (0.0345, 0.0145), (0.034, 0.003)], (x, -0.078, 1.29), "Steel", "-Y", 40))
        parts.append(L.lathe(f"Back{sx}", [(0.05, -0.0005), (0.05, 0.0015)], (x, -0.078, 1.29), "Dark", "-Y", 40))
        parts.append(L.prism(f"Legend{sx}", L.rounded(0.086, 0.024, 0.004, 3), 0.002, (x, -0.0792, 1.222), "White", "Y"))
        parts.append(L.text(f"LegendText{sx}", "MARCHA" if sx < 0 else "PARADA", 0.0155, (x, -0.0806, 1.222), "Dark"))
    parts += [
        L.lathe("PilotRing", [(0.034, 0.0), (0.034, 0.006), (0.03, 0.009), (0.0255, 0.009), (0.025, 0.002)], (0, -0.078, 1.43), "Steel", "-Y", 32),
        L.tube("Cable", [(0.06, 0.03, 1.14), (0.06, 0.03, 1.06), (0.045, 0.012, 0.98), (0.045, 0.012, 0.03)], 0.009, "Dark", 10),
        L.lathe("Gland", [(0.017, 0), (0.017, -0.014), (0.012, -0.018)], (0.06, 0.03, 1.132), "Dark", "Z", 12),
    ]
    L.join("StationBody", parts, root)


@asset
def PushButton():
    root = L.empty("PushButton")
    cap = [(0.0, 0.031), (0.02, 0.0318), (0.027, 0.0345), (0.031, 0.0325), (0.0325, 0.028), (0.0325, 0.016)]
    parts = [
        L.lathe("Stem", [(0.024, 0.0), (0.024, 0.018)], (0, 0, 0), "Steel", "-Y", 24),
        L.lathe("Cap", list(reversed(cap)), (0, 0, 0), "Red", "-Y", 40),
    ]
    L.join("Button", parts, root)


@asset
def PilotLight():
    root = L.empty("PilotLight")
    dome = L.lathe("Dome", [(0.0245, 0.0), (0.0245, 0.006), (0.0225, 0.012), (0.016, 0.0175), (0.008, 0.02), (0.0, 0.0207)], (0, 0, 0), "Pilot", "-Y", 32)
    L.set_parent(dome, root)


@asset
def TestTerminals():
    """Caja de tres bornes para medir tensión, 0.24 x 0.12. Origen en el centro; bornes en x = -0.065, 0 y 0.065."""
    root = L.empty("TestTerminals")
    parts = [L.prism("Body", L.rounded(0.24, 0.12, 0.012, 4), 0.05, (0, 0, 0), "Orange", "Y", 0.004, 3)]
    for k, x in enumerate((-0.065, 0.0, 0.065)):
        parts += [
            L.lathe(f"Socket{k}", [(0.0155, 0.024), (0.0155, 0.029), (0.013, 0.0315), (0.007, 0.0315), (0.0065, 0.027)], (x, 0, -0.02), "Dark", "-Y", 24),
            L.lathe(f"Metal{k}", [(0.0062, 0.0262), (0.0062, 0.0285)], (x, 0, -0.02), "Steel", "-Y", 16),
        ]
    for sx in (-1, 1):
        for sz in (-1, 1):
            parts += screw(f"Screw{sx}{sz}", 0.0042, (sx * 0.108, -0.025, sz * 0.048))
    L.join("Terminals", parts, root)
