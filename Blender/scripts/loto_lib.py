"""Helpers para generar modelos low/mid-poly del Simulador LOTO por script (Blender 5.x).

Convenciones (ver .agents/ASSETS.md):
- 1 unidad = 1 metro, Z arriba en Blender. El "frente" del objeto mira a -Y.
- Los materiales se llaman exactamente como los de Unity (M_GB_<Nombre>) para que
  el importador los remapee por nombre a los assets existentes.
- El color de vértice "Wear" marca los cantos (0 = canto, 1 = cara): el shader los muestra gastados.
- El origen de cada asset es su punto lógico (pivot de palanca, centro de válvula, piso…).
"""
import math
import os

import bmesh
import bpy
from mathutils import Matrix, Vector

COLORS = {
    "Floor": "#B8BDC4", "Wall": "#D9DCE0", "Graphite": "#2E3238", "PumpBlue": "#2F5D8C",
    "PipeGreen": "#3E8E5A", "Orange": "#F28C1B", "Red": "#D3272E", "Yellow": "#FFC629",
    "Green": "#3BB273", "White": "#F2F2F2", "Steel": "#8A9099", "Dark": "#1C1F24",
    "Blue": "#2D7FF9", "Worker": "#4A6B8A", "Pilot": "#3BB273", "Skin": "#C9A27E",
    "Glass": "#9FC3D9", "Light": "#FFF6E0", "Panel": "#DAD8CF", "GreyPaint": "#98A1A5",
    "Plate": "#BFC6C9", "Locker": "#53718C", "Wood": "#A88A68", "Door": "#45627D",
    "Worn": "#6B5A4A",
}


BUILDERS = {}


def asset(fn):
    """Registra un modelo: el nombre de la función es el del FBX (SM_<nombre>)."""
    BUILDERS[fn.__name__] = fn
    return fn


def _hex(h):
    h = h.lstrip("#")
    return tuple(int(h[i:i + 2], 16) / 255.0 for i in (0, 2, 4))


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def mat(name):
    full = f"M_GB_{name}"
    m = bpy.data.materials.get(full)
    if m is None:
        m = bpy.data.materials.new(full)
        r, g, b = _hex(COLORS[name])
        m.diffuse_color = (r, g, b, 1.0)
    return m


def _finish(obj, name, material, parent, bevel, segments=2, smooth_angle=35.0):
    obj.name = name
    obj.data.name = name
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.clear()
    obj.data.materials.append(mat(material))
    if bevel > 0:
        # El bisel usa un segundo material sólo para reconocer sus caras y marcarlas como canto.
        obj.data.materials.append(mat("Dark" if material != "Dark" else "Steel"))
        mod = obj.modifiers.new("Bevel", "BEVEL")
        mod.material = 1
        mod.width = bevel
        # Con normales pesadas, en un bisel de 2 mm un solo segmento se ve igual y cuesta la mitad.
        mod.segments = 1 if bevel <= 0.0025 else segments
        mod.limit_method = "ANGLE"
        bpy.ops.object.modifier_apply(modifier=mod.name)
    mark_wear(obj.data)
    bpy.ops.object.shade_smooth_by_angle(angle=math.radians(smooth_angle))
    if parent is not None:
        set_parent(obj, parent)
    return obj


def mark_wear(mesh):
    """Cantos biselados en negro y el resto en blanco; deja un solo material."""
    wear = mesh.color_attributes.get("Wear") or mesh.color_attributes.new("Wear", "BYTE_COLOR", "CORNER")
    for poly in mesh.polygons:
        value = 0.0 if poly.material_index == 1 else 1.0
        for i in poly.loop_indices:
            wear.data[i].color = (value, value, value, 1.0)
        poly.material_index = 0
    mesh.color_attributes.active_color = wear
    while len(mesh.materials) > 1:
        mesh.materials.pop()


def _active():
    return bpy.context.view_layer.objects.active


def box(name, size, loc, material, bevel=0.004, parent=None, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=[math.radians(a) for a in rot])
    obj = _active()
    obj.scale = size
    return _finish(obj, name, material, parent, bevel)


def cyl(name, radius, depth, loc, material, rot=(0, 0, 0), verts=24, bevel=0.003, parent=None):
    bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=radius, depth=depth, location=loc,
                                        rotation=[math.radians(a) for a in rot])
    return _finish(_active(), name, material, parent, bevel)


def cone(name, r1, r2, depth, loc, material, rot=(0, 0, 0), verts=24, parent=None):
    bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=r1, radius2=r2, depth=depth, location=loc,
                                    rotation=[math.radians(a) for a in rot])
    return _finish(_active(), name, material, parent, 0)


def sphere(name, radius, loc, material, scale=(1, 1, 1), segments=24, rings=12, parent=None):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, radius=radius, location=loc)
    obj = _active()
    obj.scale = scale
    return _finish(obj, name, material, parent, 0, smooth_angle=80)


def torus(name, major, minor, loc, material, rot=(0, 0, 0), major_seg=32, minor_seg=12, parent=None):
    bpy.ops.mesh.primitive_torus_add(major_radius=major, minor_radius=minor, major_segments=major_seg,
                                     minor_segments=minor_seg, location=loc,
                                     rotation=[math.radians(a) for a in rot])
    return _finish(_active(), name, material, parent, 0, smooth_angle=80)


def half_sphere(name, radius, loc, material, scale=(1, 1, 1), parent=None):
    """Media esfera (cúpula) con la base en z=loc.z."""
    obj = sphere(name, radius, loc, material, scale=(1, 1, 1))
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="DESELECT")
    bpy.ops.object.mode_set(mode="OBJECT")
    for v in obj.data.vertices:
        v.select = v.co.z < -1e-4
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.delete(type="VERT")
    bpy.ops.object.mode_set(mode="OBJECT")
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if parent is not None:
        set_parent(obj, parent)
    return obj


def empty(name, loc=(0, 0, 0), parent=None, rot=(0, 0, 0)):
    obj = bpy.data.objects.new(name, None)
    obj.empty_display_size = 0.05
    obj.location = loc
    obj.rotation_euler = [math.radians(a) for a in rot]
    bpy.context.scene.collection.objects.link(obj)
    if parent is not None:
        set_parent(obj, parent)
    return obj


def set_parent(child, parent):
    bpy.context.view_layer.update()
    world = child.matrix_world.copy()
    child.parent = parent
    child.matrix_world = world


def join(name, objects, parent=None):
    """Une mallas en una sola (menos draw calls). Conserva los materiales de cada parte."""
    bpy.ops.object.select_all(action="DESELECT")
    for o in objects:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]
    bpy.ops.object.join()
    obj = _active()
    obj.name = name
    obj.data.name = name
    # Normales pesadas por área: las caras planas quedan planas y el brillo se concentra en el bisel.
    mod = obj.modifiers.new("Normals", "WEIGHTED_NORMAL")
    mod.keep_sharp = True
    bpy.ops.object.modifier_apply(modifier=mod.name)
    if parent is not None:
        set_parent(obj, parent)
    return obj


AXES = {
    "Z": Matrix.Identity(4),
    "X": Matrix.Rotation(math.radians(90), 4, "Y"),
    "-X": Matrix.Rotation(math.radians(-90), 4, "Y"),
    "Y": Matrix.Rotation(math.radians(-90), 4, "X"),
    "-Y": Matrix.Rotation(math.radians(90), 4, "X"),
}


def mesh(name, verts, faces, material, loc=(0, 0, 0), matrix=None, bevel=0.0, segments=2, smooth_angle=35.0):
    """Malla a partir de vértices y caras, con el mismo acabado que el resto."""
    data = bpy.data.meshes.new(name)
    data.from_pydata([tuple(v) for v in verts], [], faces)
    if matrix is not None:
        data.transform(matrix)
    bm = bmesh.new()
    bm.from_mesh(data)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(data)
    bm.free()
    obj = bpy.data.objects.new(name, data)
    obj.location = loc
    bpy.context.scene.collection.objects.link(obj)
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    return _finish(obj, name, material, None, bevel, segments, smooth_angle)


def lathe(name, profile, loc, material, axis="Z", seg=48, bevel=0.0, segments=2, ring=False):
    """Pieza torneada: gira el perfil [(radio, altura), ...] alrededor del eje. Radio 0 cierra la punta.
    ring=True une el final con el principio y deja el agujero del medio a la vista."""
    verts, faces, rings = [], [], []
    for radius, h in profile:
        if radius <= 1e-6:
            verts.append((0, 0, h))
            rings.append([len(verts) - 1])
        else:
            start = len(verts)
            verts += [(math.cos(2 * math.pi * i / seg) * radius, math.sin(2 * math.pi * i / seg) * radius, h) for i in range(seg)]
            rings.append(list(range(start, start + seg)))
    for a, b in zip(rings, rings[1:] + rings[:1] if ring else rings[1:]):
        for i in range(seg):
            j = (i + 1) % seg
            quad = [a[i % len(a)], a[j % len(a)], b[j % len(b)], b[i % len(b)]]
            quad = list(dict.fromkeys(quad))
            if len(quad) >= 3:
                faces.append(quad)
    for end in () if ring else (rings[0], rings[-1]):
        if len(end) > 1:
            faces.append(end)
    return mesh(name, verts, faces, material, loc, AXES[axis], bevel, segments)


def prism(name, outline, depth, loc, material, axis="Y", bevel=0.0, segments=2):
    """Contorno 2D [(x, y), ...] con espesor, centrado sobre el eje.
    Eje Y: el contorno se ve de frente (x, z). Eje X: (y, z). Eje Z: (x, y)."""
    place = {"Y": lambda u, v, d: (u, d, v), "X": lambda u, v, d: (d, u, v), "Z": lambda u, v, d: (u, v, d)}[axis]
    n = len(outline)
    verts = [place(u, v, -depth / 2) for u, v in outline] + [place(u, v, depth / 2) for u, v in outline]
    faces = [list(range(n)), list(range(n, 2 * n))] + [[i, (i + 1) % n, n + (i + 1) % n, n + i] for i in range(n)]
    return mesh(name, verts, faces, material, loc, None, bevel, segments)


def solidify(obj, thickness):
    """Da espesor a una chapa."""
    bpy.context.view_layer.objects.active = obj
    mod = obj.modifiers.new("Sheet", "SOLIDIFY")
    mod.thickness = thickness
    bpy.ops.object.modifier_apply(modifier=mod.name)
    return obj


def rounded(w, h, r, steps=4, cx=0.0, cy=0.0):
    """Contorno de rectángulo con esquinas redondeadas."""
    points = []
    for k, (sx, sy) in enumerate(((1, 1), (-1, 1), (-1, -1), (1, -1))):
        for i in range(steps + 1):
            a = math.radians(90 * k + 90 * i / steps)
            points.append((cx + sx * (w / 2 - r) + math.cos(a) * r, cy + sy * (h / 2 - r) + math.sin(a) * r))
    return points


def tube(name, points, radius, material, seg=12, smooth=6, closed_ends=True, bend=9.0):
    """Caño o cable que pasa por los puntos, con las esquinas suavizadas (bend = cuánto antes empieza la curva)."""
    p = [Vector(v) for v in points]
    if smooth > 1 and len(p) > 2:
        path = [p[0]]
        for a, b, c in zip(p, p[1:], p[2:]):
            cut = min((b - a).length * 0.45, (c - b).length * 0.45, bend)
            start, end = b + (a - b).normalized() * cut, b + (c - b).normalized() * cut
            path += [start.lerp(b, t / smooth).lerp(b.lerp(end, t / smooth), t / smooth) for t in range(smooth + 1)]
        path.append(p[-1])
    else:
        path = p
    verts, faces = [], []
    normal = None
    for i, point in enumerate(path):
        tangent = (path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized()
        if normal is None:
            normal = tangent.orthogonal().normalized()
        normal = (normal - tangent * normal.dot(tangent)).normalized()
        side = tangent.cross(normal)
        verts += [point + (normal * math.cos(2 * math.pi * k / seg) + side * math.sin(2 * math.pi * k / seg)) * radius for k in range(seg)]
    for i in range(len(path) - 1):
        for k in range(seg):
            j = (k + 1) % seg
            faces.append([i * seg + k, i * seg + j, (i + 1) * seg + j, (i + 1) * seg + k])
    if closed_ends:
        faces += [list(range(seg)), list(range((len(path) - 1) * seg, len(path) * seg))]
    return mesh(name, verts, faces, material, smooth_angle=50)


def loft(name, sections, material, seg=20, power=1.0, smooth_angle=70):
    """Volumen orgánico: une elipses [(x, y, z, radio_x, radio_y), ...] perpendiculares al recorrido.
    power < 1 vuelve la sección más cuadrada (0.6 = caja muy redondeada)."""
    centers = [Vector(s[:3]) for s in sections]
    verts, faces = [], []
    for i, (center, sec) in enumerate(zip(centers, sections)):
        tangent = (centers[min(i + 1, len(centers) - 1)] - centers[max(i - 1, 0)]).normalized()
        side = Vector((1, 0, 0)) - tangent * tangent.x
        side = side.normalized() if side.length > 0.2 else Vector((0, 1, 0))
        front = tangent.cross(side).normalized()
        for k in range(seg):
            a = 2 * math.pi * k / seg
            c, n = math.cos(a), math.sin(a)
            verts.append(center + side * (math.copysign(abs(c) ** power, c) * sec[3]) + front * (math.copysign(abs(n) ** power, n) * sec[4]))
    for i in range(len(sections) - 1):
        for k in range(seg):
            j = (k + 1) % seg
            faces.append([i * seg + k, i * seg + j, (i + 1) * seg + j, (i + 1) * seg + k])
    faces += [list(range(seg)), list(range((len(sections) - 1) * seg, len(sections) * seg))]
    return mesh(name, verts, faces, material, smooth_angle=smooth_angle)


def refine(sections, steps=2):
    """Agrega secciones intermedias con curva suave (Catmull-Rom), para que un loft no se vea quebrado."""
    pts, out = list(sections), []
    for i in range(len(pts) - 1):
        p0, p1, p2, p3 = pts[max(i - 1, 0)], pts[i], pts[i + 1], pts[min(i + 2, len(pts) - 1)]
        for k in range(steps):
            t = k / steps
            out.append(tuple(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3)
                             for a, b, c, d in zip(p0, p1, p2, p3)))
    return out + [pts[-1]]


def capsule(name, sections, material, seg=20, power=1.0, round_start=True, round_end=True):
    """Loft con las puntas redondeadas."""
    out = list(sections)

    def cap(end, inner):
        e, d = Vector(end[:3]), (Vector(end[:3]) - Vector(inner[:3])).normalized()
        r = min(end[3], end[4])
        return [(*(e + d * r * math.sin(t)), end[3] * math.cos(t), end[4] * math.cos(t)) for t in (0.45, 0.9, 1.25, 1.5)]
    if round_end:
        out = out + cap(out[-1], out[-2])
    if round_start:
        out = list(reversed(cap(sections[0], sections[1]))) + out
    return loft(name, out, material, seg, power)


def text(name, body, size, loc, material, rot=(90, 0, 0), depth=0.0004, align="CENTER"):
    """Texto en relieve mínimo. Con rot (90, 0, 0) se lee mirando hacia +Y (frente -Y)."""
    curve = bpy.data.curves.new(name, "FONT")
    curve.body = body
    curve.size = size
    curve.align_x = align
    curve.align_y = "CENTER"
    curve.resolution_u = 2
    curve.extrude = depth
    obj = bpy.data.objects.new(name, curve)
    obj.location = loc
    obj.rotation_euler = [math.radians(a) for a in rot]
    bpy.context.scene.collection.objects.link(obj)
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.convert(target="MESH")
    return _finish(_active(), name, material, None, 0)


def bolt(name, size, loc, axis="Z", material="Steel", washer=True, stud=0.0):
    """Perno hexagonal con arandela; loc es el plano de apoyo y el eje apunta hacia afuera. size = entre caras."""
    r = size / math.sqrt(3)
    parts = [lathe(name, [(r * 0.8, 0), (r, size * 0.1), (r, size * 0.55), (r * 0.8, size * 0.66)], loc, material, axis, seg=6)]
    if washer:
        parts.append(lathe(name + "W", [(r * 1.25, -0.0005), (r * 1.25, size * 0.12)], loc, material, axis, seg=10))
    if stud > 0:
        parts.append(lathe(name + "S", [(size * 0.3, 0), (size * 0.3, size * 0.66 + stud)], loc, material, axis, seg=8))
    return parts


def bolt_circle(name, count, radius, loc, size, axis="Z", material="Steel", offset=0.0, washer=True, stud=0.0):
    parts = []
    for i in range(count):
        a = 2 * math.pi * i / count + offset
        local = AXES[axis] @ Vector((math.cos(a) * radius, math.sin(a) * radius, 0))
        parts += bolt(f"{name}{i}", size, Vector(loc) + local, axis, material, washer, stud)
    return parts


def ring_of(name_prefix, count, radius, z, size, material, center=(0, 0), axis="Z", parent=None, offset=0.0):
    """Pernos u otros elementos repetidos en círculo. Devuelve la lista de objetos."""
    parts = []
    for i in range(count):
        a = 2 * math.pi * i / count + offset
        if axis == "Z":
            loc = (center[0] + math.cos(a) * radius, center[1] + math.sin(a) * radius, z)
        elif axis == "X":
            loc = (z, center[0] + math.cos(a) * radius, center[1] + math.sin(a) * radius)
        else:  # Y
            loc = (center[0] + math.cos(a) * radius, z, center[1] + math.sin(a) * radius)
        parts.append(box(f"{name_prefix}{i}", size, loc, material, bevel=0.001))
    return parts


def export(out_dir, asset_name):
    path = os.path.join(out_dir, f"SM_{asset_name}.fbx")
    bpy.ops.export_scene.fbx(
        filepath=path,
        use_selection=False,
        object_types={"EMPTY", "MESH"},
        apply_unit_scale=True,
        apply_scale_options="FBX_SCALE_ALL",
        axis_forward="-Z",
        axis_up="Y",
        bake_space_transform=True,
        mesh_smooth_type="OFF",
        use_mesh_modifiers=True,
        add_leaf_bones=False,
        bake_anim=False,
        colors_type="LINEAR",
    )
    tris = sum(len(p.vertices) - 2 for o in bpy.data.objects if o.type == "MESH" for p in o.data.polygons)
    print(f"[export] {os.path.basename(path)}  tris={tris}")
    return path
