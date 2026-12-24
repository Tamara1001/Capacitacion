"""Dispositivos de bloqueo y etiquetado, y la estación donde se guardan."""
import loto_lib as L
from loto_lib import asset


@asset
def Padlock():
    """Candado LOTO; origen en el centro del cuerpo."""
    root = L.empty("Padlock")
    parts = [
        # Cuerpo de nylon con el centro rebajado para la etiqueta.
        L.prism("Body", L.rounded(0.044, 0.05, 0.006, 4), 0.022, (0, 0, 0), "Red", "Y", 0.0028, 3),
        L.tube("Shackle", [(-0.0135, 0, 0.02), (-0.0135, 0, 0.062), (0.0135, 0, 0.062), (0.0135, 0, 0.02)], 0.0033, "Steel", 12, 8),
        L.prism("Label", L.rounded(0.034, 0.02, 0.002, 3), 0.0006, (0, -0.0113, 0.008), "White", "Y"),
        L.text("LabelText", "NO ABRIR", 0.0062, (0, -0.0118, 0.0112), "Red", depth=0.0001),
        L.text("LabelText2", "N.º 101", 0.0052, (0, -0.0118, 0.0042), "Dark", depth=0.0001),
        L.lathe("Cylinder", [(0.0075, -0.026), (0.0075, -0.0245)], (0, 0, 0), "Steel", "Z", 20),
        L.box("Keyhole", (0.0016, 0.007, 0.0006), (0, 0, -0.0262), "Dark", 0),
    ]
    for x in (-0.0135, 0.0135):
        parts.append(L.lathe(f"Collar{x}", [(0.0055, 0.024), (0.0055, 0.0262), (0.0042, 0.0272)], (x, 0, 0), "Dark", "Z", 14))
    for k in range(3):
        parts.append(L.box(f"Groove{k}", (0.03, 0.0006, 0.0012), (0, -0.0112, -0.0085 - k * 0.0045), "Dark", 0))
    L.join("PadlockMesh", parts, root)


@asset
def LotoTag():
    """Etiqueta de peligro; origen en el ojal (arriba). Los textos los pone el prefab."""
    root = L.empty("LotoTag")
    card = [(-0.035, -0.13), (0.035, -0.13), (0.035, -0.02), (0.025, -0.01), (-0.025, -0.01), (-0.035, -0.02)]
    header = [(-0.0335, -0.04), (0.0335, -0.04), (0.0335, -0.0205), (0.0245, -0.0115), (-0.0245, -0.0115), (-0.0335, -0.0205)]
    parts = [
        L.prism("Card", card, 0.0016, (0, 0, 0), "White", "Y", 0.0004, 1),
        L.prism("Header", header, 0.0026, (0, 0, 0), "Red", "Y"),
        L.torus("Grommet", 0.0052, 0.0016, (0, 0, -0.018), "Steel", rot=(90, 0, 0), major_seg=18, minor_seg=8),
        L.tube("Tie", [(0, -0.003, -0.018), (0, -0.004, 0.004), (0, 0.003, 0.008), (0, 0.003, -0.018)], 0.0012, "Dark", 6, 4),
    ]
    for z in (-0.095, -0.107, -0.119):
        parts.append(L.box(f"Line{z}", (0.056, 0.0004, 0.0007), (0, -0.001, z), "Dark", 0))
    L.join("TagMesh", parts, root)


@asset
def ValveLockout():
    """Bloqueo de válvula tipo cuna que envuelve la palanca; origen en el centro."""
    root = L.empty("ValveLockout")
    parts = [
        L.lathe("Hinge", [(0.0075, -0.074), (0.0075, 0.074)], (0, 0, 0.05), "Dark", "X", 16),
        L.box("Warning", (0.075, 0.0016, 0.036), (-0.012, -0.0656, 0.006), "Yellow", 0.0004),
        L.text("WarningText", "BLOQUEADO", 0.0098, (-0.012, -0.0668, 0.0125), "Dark", depth=0.0002),
        L.text("WarningText2", "NO OPERAR", 0.0098, (-0.012, -0.0668, -0.0015), "Dark", depth=0.0002),
    ]
    for side in (-1, 1):
        # Media cáscara con hombros redondeados, nervios y oreja para el candado.
        shell = [(side * 0.0015, -0.05), (side * 0.052, -0.05), (side * 0.064, -0.038), (side * 0.064, 0.024), (side * 0.048, 0.044), (side * 0.0015, 0.05)]
        parts.append(L.prism(f"Shell{side}", shell, 0.132, (0, 0, 0), "Red", "X", 0.006, 3))
        parts.append(L.prism(f"Ear{side}", [(0.05, -0.044), (0.092, -0.044), (0.1, -0.034), (0.1, -0.016), (0.092, -0.008), (0.05, -0.004)], 0.006, (0, side * 0.0055, 0), "Red", "Y", 0.0012))
        parts.append(L.lathe(f"EarHole{side}", [(0.006, 0.0086), (0.006, 0.009)], (0.086, 0, -0.026), "Dark", "Y" if side > 0 else "-Y", 16))
        for x in (-0.058, 0.042, 0.054):
            parts.append(L.box(f"Rib{side}{x}", (0.005, 0.004, 0.056), (x, side * 0.065, -0.007), "Red", 0.0014))
    for x in (-0.05, 0.0, 0.05):
        parts.append(L.lathe(f"Knuckle{x}", [(0.0115, -0.013), (0.0115, 0.013)], (x, 0, 0.05), "Red", "X", 18, 0.0012))
    L.join("LockoutMesh", parts, root)


@asset
def LotoStationBoard():
    """Tablero de la estación de bloqueo; mira a -Y, origen en el centro. Los textos los pone el prefab."""
    root = L.empty("LotoStationBoard")
    parts = [
        L.prism("Board", L.rounded(1.3, 1.1, 0.03, 5), 0.024, (0, 0, 0), "Orange", "Y", 0.004, 3),
        L.prism("Header", L.rounded(1.2, 0.16, 0.012, 4), 0.005, (0, -0.0135, 0.44), "White", "Y", 0.001),
        L.box("HeaderBand", (1.2, 0.006, 0.022), (0, -0.0135, 0.342), "Red", 0.001),
        # Estante de chapa plegada con frente y laterales.
        L.box("Shelf", (1.2, 0.14, 0.004), (0, -0.08, -0.43), "Graphite", 0.001),
        L.box("ShelfLip", (1.2, 0.004, 0.035), (0, -0.149, -0.415), "Graphite", 0.001),
    ]
    for sx in (-1, 1):
        parts.append(L.prism(f"ShelfSide{sx}", [(-0.012, -0.432), (-0.151, -0.432), (-0.151, -0.398), (-0.012, -0.36)], 0.004, (sx * 0.6, 0, 0), "Graphite", "X", 0.001))
        for sz in (-1, 1):
            parts.append(L.lathe(f"Stud{sx}{sz}", [(0.014, 0.0), (0.014, 0.003), (0.01, 0.007), (0.0, 0.008)], (sx * 0.622, -0.012, sz * 0.522), "Steel", "-Y", 20))
    for row, z in enumerate((0.2, -0.05)):
        # Silueta de cada lugar: se nota qué falta.
        for i in range(5):
            x = -0.48 + i * 0.24
            size = (0.075, 0.1) if row == 0 else (0.09, 0.15)
            parts.append(L.prism(f"Shadow{row}{i}", L.rounded(size[0], size[1], 0.01, 3), 0.001, (x, -0.0122, z - (0.045 if row == 0 else 0.07)), "White", "Y"))
            parts.append(L.tube(f"Hook{row}{i}", [(x, -0.01, z), (x, -0.055, z), (x, -0.062, z + 0.02)], 0.0032, "Steel", 10, 4))
            parts.append(L.lathe(f"HookBase{row}{i}", [(0.011, 0.0), (0.011, 0.003), (0.006, 0.005)], (x, -0.012, z), "Steel", "-Y", 16))
    L.join("BoardMesh", parts, root)
