"""EPP y operador. Lo que se apoya en la mesa tiene el origen en su base; el frente mira a -Y."""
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


@asset
def Operator():
    """Operador de sala con casco, anteojos y chaleco reflectivo; origen en el piso, mira a -Y."""
    root = L.empty("Operator")
    parts = []
    for s in (-1, 1):
        x = s * 0.09
        parts += [
            # Pantalón con caída sobre el botín.
            L.loft(f"Leg{s}", [(x * 0.92, 0.0, 0.93, 0.092, 0.105), (x, 0.0, 0.8, 0.088, 0.098), (x * 1.04, -0.005, 0.62, 0.075, 0.084), (x * 1.06, -0.008, 0.5, 0.066, 0.072), (x * 1.08, 0.004, 0.36, 0.064, 0.072), (x * 1.1, 0.012, 0.2, 0.06, 0.066), (x * 1.1, 0.01, 0.11, 0.066, 0.076), (x * 1.1, 0.008, 0.085, 0.064, 0.074)], "Dark", 20, 0.9),
            L.capsule(f"Boot{s}", [(x * 1.1, 0.045, 0.052, 0.043, 0.034), (x * 1.12, 0.0, 0.056, 0.044, 0.038), (x * 1.18, -0.07, 0.047, 0.047, 0.031), (x * 1.24, -0.125, 0.041, 0.044, 0.025)], "Graphite", 18, 0.8),
            L.prism(f"Sole{s}", [(x * 1.1 - 0.044, 0.085), (x * 1.1 + 0.044, 0.085), (x * 1.16 + 0.05, -0.07), (x * 1.24 + 0.036, -0.145), (x * 1.24 - 0.036, -0.145), (x * 1.16 - 0.05, -0.07)], 0.022, (0, 0, 0.011), "Dark", "Z", 0.005),
            # Brazo flexionado, puño de la camisa y mano.
            L.capsule(f"Arm{s}", L.refine([(s * 0.158, 0.005, 1.398, 0.05, 0.06), (s * 0.2, 0.006, 1.362, 0.057, 0.064), (s * 0.234, 0.008, 1.28, 0.054, 0.06), (s * 0.254, 0.012, 1.15, 0.05, 0.053), (s * 0.258, -0.005, 1.06, 0.047, 0.05), (s * 0.248, -0.055, 0.945, 0.041, 0.043), (s * 0.24, -0.085, 0.87, 0.036, 0.037)], 3), "Worker", 16, 1.0, True, False),
            L.capsule(f"Cuff{s}", [(s * 0.2415, -0.08, 0.885, 0.0395, 0.0405), (s * 0.239, -0.089, 0.862, 0.0395, 0.0405)], "Worker", 18, 1.0, False, False),
            L.capsule(f"Hand{s}", [(s * 0.238, -0.09, 0.865, 0.025, 0.028), (s * 0.236, -0.102, 0.825, 0.022, 0.04), (s * 0.233, -0.11, 0.785, 0.02, 0.041)], "Skin", 14, 0.85),
        ]
        for f in range(4):
            dy = -0.142 + f * 0.021
            parts.append(L.capsule(f"Finger{s}{f}", [(s * 0.233, dy, 0.782, 0.0095, 0.0098), (s * 0.228, dy + 0.002, 0.752, 0.0092, 0.0094), (s * 0.217, dy + 0.004, 0.727, 0.0085, 0.0086)], "Skin", 8))
        parts.append(L.capsule(f"Thumb{s}", [(s * 0.226, -0.125, 0.835, 0.0115, 0.0115), (s * 0.216, -0.148, 0.805, 0.0105, 0.0105), (s * 0.212, -0.155, 0.782, 0.009, 0.009)], "Skin", 8))
    torso = [(0, 0, 0.9, 0.152, 0.108), (0, 0, 0.98, 0.156, 0.11), (0, 0.0, 1.06, 0.15, 0.108), (0, -0.002, 1.2, 0.17, 0.12), (0, 0, 1.32, 0.186, 0.12), (0, 0.004, 1.4, 0.176, 0.105), (0, 0.008, 1.45, 0.12, 0.082), (0, 0.008, 1.48, 0.07, 0.066)]
    parts.append(L.loft("Torso", L.refine(torso), "Worker", 28, 0.85))
    parts.append(L.loft("Hips", [(0, 0, 0.87, 0.15, 0.106), (0, 0, 0.92, 0.158, 0.1135), (0, 0, 0.965, 0.158, 0.1125)], "Dark", 28, 0.85))
    parts.append(L.loft("Belt", [(0, 0, 0.955, 0.1605, 0.1145), (0, 0, 0.995, 0.1605, 0.1145)], "Dark", 28, 0.85))
    parts.append(L.box("Buckle", (0.04, 0.008, 0.032), (0, -0.117, 0.975), "Steel", 0.003))
    # Chaleco abierto adelante, algo más grande que el torso, con bandas reflectivas.
    vest = [(0, 0, 1.0, 0.166, 0.12), (0, 0, 1.08, 0.163, 0.12), (0, -0.002, 1.2, 0.18, 0.13), (0, 0, 1.32, 0.195, 0.129), (0, 0.004, 1.395, 0.18, 0.113), (0, 0.008, 1.445, 0.125, 0.09)]
    parts.append(L.loft("Vest", L.refine(vest), "Orange", 32, 0.85))

    def band(name, z, h):
        def at(level):
            for a, b in zip(vest, vest[1:]):
                if a[2] <= level <= b[2]:
                    t = (level - a[2]) / (b[2] - a[2])
                    return [a[i] + (b[i] - a[i]) * t for i in range(5)]
            return list(vest[-1])
        rows = [at(z - h / 2), at(z), at(z + h / 2)]
        return L.loft(name, [(r[0], r[1], r[2], r[3] + 0.0025, r[4] + 0.0025) for r in rows], "White", 32, 0.85)
    parts += [band("StripeA", 1.07, 0.045), band("StripeB", 1.17, 0.045)]
    for s in (-1, 1):
        parts.append(L.tube(f"Brace{s}", [(s * 0.1, -0.1305, 1.19), (s * 0.103, -0.133, 1.28), (s * 0.1, -0.121, 1.365), (s * 0.095, -0.07, 1.44)], 0.012, "White", 8, 4))
    parts += [
        L.box("Zip", (0.01, 0.008, 0.36), (0, -0.1325, 1.2), "Dark", 0.002),
        L.box("Badge", (0.055, 0.005, 0.075), (0.052, -0.139, 1.255), "White", 0.002),
        L.box("BadgePhoto", (0.024, 0.002, 0.03), (0.052, -0.142, 1.265), "Worker", 0),
        # Cuello de la camisa.
        L.lathe("Collar", [(0.074, 1.45), (0.07, 1.485), (0.062, 1.5), (0.058, 1.498)], (0, 0.004, 0), "Worker", "Z", 24),
        L.loft("Neck", [(0, 0.008, 1.45, 0.054, 0.056), (0, 0.006, 1.52, 0.05, 0.054), (0, 0.0, 1.56, 0.052, 0.06)], "Skin", 18),
        # Cabeza con mandíbula, mejillas y nuca.
        L.capsule("Head", [(0, -0.026, 1.523, 0.034, 0.036), (0, -0.018, 1.545, 0.054, 0.064), (0, -0.008, 1.58, 0.066, 0.083), (0, 0.0, 1.625, 0.071, 0.093), (0, 0.002, 1.67, 0.071, 0.094)], "Skin", 28, 0.95),
        L.capsule("Nose", [(0, -0.09, 1.632, 0.0075, 0.006), (0, -0.1, 1.61, 0.0095, 0.009), (0, -0.103, 1.592, 0.0125, 0.0095)], "Skin", 12),
        L.capsule("Mouth", [(-0.021, -0.0795, 1.5605, 0.003, 0.0026), (-0.011, -0.0855, 1.5595, 0.003, 0.0032), (0.0, -0.0875, 1.559, 0.003, 0.0034), (0.011, -0.0855, 1.5595, 0.003, 0.0032), (0.021, -0.0795, 1.5605, 0.003, 0.0026)], "Wood", 8),
    ]
    for s in (-1, 1):
        ear = L.capsule(f"Ear{s}", [(s * 0.071, 0.004, 1.592, 0.006, 0.011), (s * 0.0745, 0.007, 1.615, 0.0065, 0.0165), (s * 0.0745, 0.009, 1.635, 0.006, 0.0145)], "Skin", 10)
        parts.append(ear)
        parts.append(L.capsule(f"Temple{s}", [(s * 0.073, -0.06, 1.64, 0.0022, 0.004), (s * 0.0775, 0.01, 1.642, 0.0022, 0.004)], "Dark", 8))
        parts.append(L.capsule(f"Brow{s}", [(s * 0.014, -0.0905, 1.6605, 0.004, 0.0035), (s * 0.046, -0.079, 1.6625, 0.004, 0.0035)], "Dark", 8))
    lens = []
    for r in range(5):
        for k in range(17):
            u = k / 16 * 2 - 1
            nose = 0.013 * math.exp(-(u / 0.15) ** 2)
            low, high = 1.617 + nose, 1.655
            lens.append((math.sin(u * 1.0) * 0.086, -math.cos(u * 1.0) * 0.105 + 0.003, low + (high - low) * r / 4))
    sheet = L.mesh("Lens", lens, [[r * 17 + k, r * 17 + k + 1, (r + 1) * 17 + k + 1, (r + 1) * 17 + k] for r in range(4) for k in range(16)], "Glass", smooth_angle=60)
    L.solidify(sheet, 0.002)
    parts.append(sheet)
    parts += helmet_shell("Hat", 1.668, 0.97)
    L.join("OperatorMesh", parts, root)
