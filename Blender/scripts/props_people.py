"""EPP. Lo que se apoya en la mesa tiene el origen en su base; el frente mira a -Y."""
import math

import loto_lib as L
from loto_lib import asset

TAU = 2 * math.pi


def helmet_shell(name, z, scale=1.0, material="Yellow"):
    """Casco de obra: cáscara con nervio central, ala corta y visera."""
    parts, seg = [], 40
    # Cúpula redonda y llena, sin punta.
    rings = [(f, 0.128 * (1 - f ** 2.5) ** (1 / 2.1)) for f in (1.0, 0.992, 0.97, 0.93, 0.87, 0.78, 0.66, 0.51, 0.34, 0.16, 0.04)]
    verts, faces = [], []
    for f, h in rings:
        for k in range(seg):
            a = TAU * k / seg
            x, y = math.cos(a) * 0.108 * f, math.sin(a) * 0.13 * f
            # Nervio ancho de adelante hacia atrás.
            t = min(1.0, max(0.0, (0.026 - abs(x)) / 0.012))
            ridge = 0.0055 * t * t * (3 - 2 * t) * min(1.0, h / 0.07)
            verts.append((x * scale, y * scale, z + (h + ridge) * scale))
    for i in range(len(rings) - 1):
        for k in range(seg):
            j = (k + 1) % seg
            faces.append([i * seg + k, i * seg + j, (i + 1) * seg + j, (i + 1) * seg + k])
    faces.append(list(range((len(rings) - 1) * seg, len(rings) * seg)))
    parts.append(L.mesh(name, verts, faces, material, smooth_angle=70))
    outline = []
    for k in range(48):
        a = TAU * k / 48
        visor = max(0.0, -math.sin(a)) ** 3 * 0.036
        outline.append((math.cos(a) * 0.118 * scale, (math.sin(a) * 0.14 - visor) * scale))
    parts.append(L.prism(name + "Brim", outline, 0.006 * scale, (0, 0, z + 0.001), material, "Z", 0.002))
    for x in (-0.05, 0.05):
        parts.append(L.box(f"{name}Slot{x}", (0.022 * scale, 0.004, 0.006), (x * scale, -0.119 * scale, z + 0.03 * scale), "Dark", 0.001))
    return parts


@asset
def Helmet():
    root = L.empty("Helmet")
    parts = helmet_shell("Shell", 0.006)
    # Badana y logo al frente.
    parts.append(L.lathe("Band", [(0.094, 0.0), (0.097, 0.002), (0.097, 0.02)], (0, 0, 0.0), "Dark", "Z", 32))
    parts.append(L.prism("Badge", L.rounded(0.042, 0.022, 0.004, 3), 0.004, (0, -0.1275, 0.047), "White", "Y", 0.0008))
    L.join("HelmetMesh", parts, root)


@asset
def SafetyGlasses():
    root = L.empty("SafetyGlasses")
    lens, n, h = [], 24, 9
    faces = []
    for r in range(h):
        v = r / (h - 1)
        for k in range(n + 1):
            u = k / n * 2 - 1
            # Lente envolvente con escotadura para la nariz.
            nose = 0.02 * math.exp(-(u / 0.16) ** 2)
            low, high = -0.02 + nose + 0.012 * abs(u) ** 3, 0.021 - 0.004 * u * u
            a = u * 1.12
            lens.append((math.sin(a) * 0.0745, 0.045 - math.cos(a) * 0.058, low + (high - low) * v))
    for r in range(h - 1):
        for k in range(n):
            i = r * (n + 1) + k
            faces.append([i, i + 1, i + n + 2, i + n + 1])
    sheet = L.mesh("Lens", lens, faces, "Glass", smooth_angle=60)
    L.solidify(sheet, 0.0022)
    parts = [sheet]
    top = [(math.sin(u * 1.14) * 0.0752, 0.045 - math.cos(u * 1.14) * 0.0588, 0.0215 - 0.004 * u * u) for u in [k / 14 * 2 - 1 for k in range(15)]]
    parts.append(L.tube("Brow", top, 0.0028, "Dark", 8, 1))
    for side in (-1, 1):
        parts.append(L.capsule(f"Temple{side}", [(side * 0.069, 0.022, 0.012, 0.0022, 0.007), (side * 0.0705, 0.06, 0.011, 0.002, 0.005), (side * 0.069, 0.105, 0.007, 0.002, 0.0045), (side * 0.064, 0.14, -0.014, 0.002, 0.005)], "Dark", 10))
    parts.append(L.capsule("NoseL", [(-0.0075, -0.0055, 0.0, 0.0022, 0.004), (-0.011, -0.002, -0.012, 0.0022, 0.004)], "Dark", 8))
    parts.append(L.capsule("NoseR", [(0.0075, -0.0055, 0.0, 0.0022, 0.004), (0.011, -0.002, -0.012, 0.0022, 0.004)], "Dark", 8))
    L.join("GlassesMesh", parts, root)


@asset
def Gloves():
    """Par de guantes apoyados (material por defecto Orange: dieléctricos). Un solo material: el prefab cambia el color."""
    root = L.empty("Gloves")
    parts = []
    for side in (-1, 1):
        x = side * 0.058
        # Puño acampanado, muñeca y palma.
        parts.append(L.capsule(f"Hand{side}", [(x, 0.142, 0.02, 0.05, 0.019), (x, 0.1, 0.019, 0.045, 0.018), (x, 0.055, 0.018, 0.036, 0.0165), (x, 0.02, 0.018, 0.04, 0.0175), (x, -0.02, 0.018, 0.045, 0.0175), (x, -0.045, 0.016, 0.043, 0.0145)], "Orange", 22, 0.8, round_start=False))
        ring = [(x + math.cos(TAU * k / 20) * 0.051, 0.142, 0.02 + math.sin(TAU * k / 20) * 0.0195) for k in range(21)]
        parts.append(L.tube(f"Bead{side}", ring, 0.0032, "Orange", 6, 1))
        for f, (dx, length) in enumerate(((-0.031, 0.05), (-0.0105, 0.064), (0.0105, 0.06), (0.031, 0.044))):
            fx = x + dx
            parts.append(L.capsule(f"Finger{side}{f}", [(fx, -0.04, 0.0165, 0.0108, 0.0125), (fx + dx * 0.06, -0.045 - length * 0.5, 0.0185, 0.0104, 0.0115), (fx + dx * 0.1, -0.045 - length, 0.0125, 0.0088, 0.0095)], "Orange", 12))
        thumb = -side
        parts.append(L.capsule(f"Thumb{side}", [(x + thumb * 0.028, 0.022, 0.017, 0.013, 0.013), (x + thumb * 0.047, -0.004, 0.0175, 0.0115, 0.0115), (x + thumb * 0.054, -0.032, 0.0135, 0.0095, 0.0095)], "Orange", 12))
    L.join("GlovesMesh", parts, root)


@asset
def Cap():
    root = L.empty("Cap")
    seg = 36
    rings = [(1.0, 0.0), (1.0, 0.03), (0.95, 0.055), (0.82, 0.077), (0.6, 0.092), (0.3, 0.1), (0.05, 0.102)]
    verts = [(math.cos(TAU * k / seg) * 0.086 * f * (1 - 0.012 * (k % 6 == 0)), math.sin(TAU * k / seg) * 0.1 * f * (1 - 0.012 * (k % 6 == 0)), h) for f, h in rings for k in range(seg)]
    faces = [[i * seg + k, i * seg + (k + 1) % seg, (i + 1) * seg + (k + 1) % seg, (i + 1) * seg + k] for i in range(len(rings) - 1) for k in range(seg)]
    faces.append(list(range((len(rings) - 1) * seg, len(rings) * seg)))
    parts = [L.mesh("Crown", verts, faces, "Blue", smooth_angle=60), L.lathe("Button", [(0.008, 0.1), (0.007, 0.105), (0.0, 0.107)], (0, 0, 0), "Blue", "Z", 14)]
    grid, rows, cols = [], 7, 16
    for r in range(rows):
        for k in range(cols + 1):
            u = k / cols * 2 - 1
            reach = 0.07 * math.sqrt(max(0.0, 1 - (u * 0.93) ** 2)) * r / (rows - 1)
            a = u * 1.05
            grid.append((math.sin(a) * 0.087, -math.cos(a) * 0.1 - reach, 0.008 - 0.014 * u * u - 0.05 * reach))
    fs = [[r * (cols + 1) + k, r * (cols + 1) + k + 1, (r + 1) * (cols + 1) + k + 1, (r + 1) * (cols + 1) + k] for r in range(rows - 1) for k in range(cols)]
    visor = L.mesh("Visor", grid, fs, "Blue", smooth_angle=60)
    L.solidify(visor, 0.0035)
    L.join("CapMesh", parts + [visor], root)


@asset
def Headphones():
    """Protector auditivo de copa: arco acolchado, horquillas y copas con almohadilla."""
    root = L.empty("Headphones")
    arc = [(-math.cos(math.pi * k / 24) * 0.08, 0, 0.062 + math.sin(math.pi * k / 24) * 0.09) for k in range(25)]
    parts = [
        L.tube("Band", [(-0.082, 0, 0.02)] + arc + [(0.082, 0, 0.02)], 0.0045, "Dark", 10, 1),
        L.tube("Pad", [(x * 0.985, y, z * 1.0 - 0.001) for x, y, z in arc[6:19]], 0.0105, "Dark", 12, 1),
    ]
    for side, ax in ((-1, "-X"), (1, "X")):
        cup = L.lathe(f"Cup{ax}", [(0.03, 0.062), (0.0365, 0.064), (0.038, 0.07), (0.0375, 0.084), (0.034, 0.093), (0.026, 0.099), (0.012, 0.102), (0.0, 0.1025)], (0, 0, 0), "Yellow", ax, 32)
        cushion = L.lathe(f"Cushion{ax}", [(0.022, 0.046), (0.032, 0.045), (0.0365, 0.05), (0.0365, 0.058), (0.033, 0.063), (0.022, 0.063)], (0, 0, 0), "Dark", ax, 32)
        for o in (cup, cushion):
            o.scale = (1, 1, 1.22)
            o.location = (0, 0, 0.005)
            parts.append(o)
        parts.append(L.box(f"Yoke{ax}", (0.006, 0.016, 0.05), (side * 0.087, 0, 0.035), "Dark", 0.002))
    L.join("HeadphonesMesh", parts, root)
