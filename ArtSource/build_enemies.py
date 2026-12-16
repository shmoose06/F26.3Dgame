"""Builds MURP's two enemy models in Blender: the wooden toy Duck and the cloth Blob.

Run inside Blender (Scripting tab -> Open -> Run Script), or headless:
    blender --background --python build_enemies.py -- duck   (or: blob)
Units are meters, models face -Y (Blender's front view), feet/bottom at Z=0.
The duck's parts keep their own pivots at the joints (hips, neck, wings) so they can be
animated as rigid toy pieces in Unity.
"""
import math
import sys
import bmesh
import bpy
import mathutils
from mathutils import Vector


# ---------- shared helpers ----------

def clear_scene():
    for obj in list(bpy.data.objects):
        bpy.data.objects.remove(obj, do_unlink=True)
    for coll in (bpy.data.meshes, bpy.data.materials, bpy.data.cameras, bpy.data.lights):
        for block in list(coll):
            coll.remove(block)


def material(name, rgb, roughness=0.8):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*rgb, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    mat.diffuse_color = (*rgb, 1.0)
    return mat


def bake(obj, name, mat, smooth=True, pivot=None):
    """Name the object, apply its scale/rotation, give it a material, and set its pivot."""
    obj.name = name
    obj.data.name = name
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    for mod in list(obj.modifiers):
        bpy.ops.object.modifier_apply(modifier=mod.name)
    if pivot is not None:
        bpy.context.scene.cursor.location = pivot
        bpy.ops.object.origin_set(type="ORIGIN_CURSOR")
    obj.data.materials.append(mat)
    for poly in obj.data.polygons:
        poly.use_smooth = smooth
    return obj


def parent(child, par):
    world = child.matrix_world.copy()
    child.parent = par
    child.matrix_world = world


def box(name, dims, loc, mat, bevel=0.03, rot=(0, 0, 0), pivot=None):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=loc, rotation=rot)
    obj = bpy.context.active_object
    obj.scale = dims
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bevel:
        mod = obj.modifiers.new("Bevel", "BEVEL")
        mod.width = bevel
        mod.segments = 2
    return bake(obj, name, mat, smooth=False, pivot=pivot)


def cylinder(name, radius, depth, loc, mat, rot=(0, 0, 0), verts=12, pivot=None, r2=None):
    if r2 is None:
        bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=radius, depth=depth, location=loc, rotation=rot)
    else:
        bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=radius, radius2=r2, depth=depth, location=loc, rotation=rot)
    return bake(bpy.context.active_object, name, mat, pivot=pivot)


def sphere(name, dims, loc, mat, segments=16, rings=8, pivot=None):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, radius=0.5, location=loc)
    obj = bpy.context.active_object
    obj.scale = dims
    return bake(obj, name, mat, pivot=pivot)


def empty(name):
    obj = bpy.data.objects.new(name, None)
    bpy.context.scene.collection.objects.link(obj)
    return obj


# ---------- wooden toy duck ----------

def build_duck():
    wood = material("Duck_Wood", (0.50, 0.30, 0.13), roughness=0.7)
    wood_light = material("Duck_WoodLight", (0.66, 0.45, 0.22), roughness=0.7)
    beak_mat = material("Duck_Beak", (0.80, 0.25, 0.30), roughness=0.5)
    patch_mat = material("Duck_Patch", (0.85, 0.32, 0.06), roughness=1.0)
    stitch_mat = material("Duck_Stitch", (0.06, 0.05, 0.04), roughness=0.9)
    eye_white = material("Duck_EyeWhite", (0.90, 0.88, 0.82), roughness=0.4)
    eye_black = material("Duck_EyeBlack", (0.02, 0.02, 0.02), roughness=0.3)

    root = empty("Duck")

    body = box("Body", (0.50, 0.38, 0.70), (0, 0, 1.05), wood, bevel=0.05, pivot=(0, 0, 1.05))
    parent(body, root)

    # Cloth patch sewn onto the front, with stitches around its edge
    tilt = math.radians(8)
    patch = box("Patch", (0.28, 0.02, 0.26), (0.04, -0.195, 1.02), patch_mat, bevel=0.005, rot=(0, tilt, 0))
    parent(patch, body)
    for i in range(12):
        t = i / 12.0
        side, u = divmod(t * 4, 1)
        half_w, half_h = 0.14, 0.13
        if side == 0:
            local = (-half_w + u * 2 * half_w, half_h)
        elif side == 1:
            local = (half_w, half_h - u * 2 * half_h)
        elif side == 2:
            local = (half_w - u * 2 * half_w, -half_h)
        else:
            local = (-half_w, -half_h + u * 2 * half_h)
        lx, lz = local
        x = 0.04 + lx * math.cos(tilt) + lz * math.sin(tilt)
        z = 1.02 - lx * math.sin(tilt) + lz * math.cos(tilt)
        st = box(f"Stitch_{i:02d}", (0.012, 0.012, 0.05), (x, -0.208, z), stitch_mat, bevel=0,
                 rot=(0, tilt + (math.pi / 2 if side % 2 == 0 else 0), 0))
        parent(st, body)

    # Wings: flat wooden paddles pegged to the sides (pivot at the peg so they can flap)
    for side, sx in (("L", 1), ("R", -1)):
        wing = box(f"Wing_{side}", (0.04, 0.34, 0.36), (sx * 0.27, 0.03, 1.12), wood_light, bevel=0.015,
                   rot=(math.radians(-12), 0, 0), pivot=(sx * 0.27, -0.08, 1.26))
        parent(wing, body)
        peg = cylinder(f"WingPeg_{side}", 0.035, 0.06, (sx * 0.3, -0.08, 1.26), wood, rot=(0, math.radians(90), 0))
        parent(peg, wing)

    # Legs: dowels hanging from ball joints (pivot at the hip), round wooden feet
    for side, sx in (("L", 1), ("R", -1)):
        hip = (sx * 0.15, 0, 0.72)
        joint = sphere(f"Hip_{side}", (0.13, 0.13, 0.13), hip, wood_light)
        parent(joint, body)
        leg = cylinder(f"Leg_{side}", 0.045, 0.64, (sx * 0.15, 0, 0.40), wood_light, pivot=hip)
        parent(leg, body)
        foot = cylinder(f"Foot_{side}", 0.13, 0.07, (sx * 0.15, -0.05, 0.035), wood, verts=16)
        foot.scale = (1.0, 1.25, 1.0)
        bpy.ops.object.select_all(action="DESELECT")
        foot.select_set(True)
        bpy.context.view_layer.objects.active = foot
        bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
        parent(foot, leg)

    # Neck dowel (pivot at its base) and boxy head (pivot where it meets the neck)
    neck = cylinder("Neck", 0.05, 0.62, (0, 0, 1.69), wood_light, pivot=(0, 0, 1.40))
    parent(neck, body)
    head = box("Head", (0.32, 0.36, 0.32), (0, 0, 2.14), wood, bevel=0.04, pivot=(0, 0, 1.98))
    parent(head, neck)

    # Long pink beak pointing forward (-Y), slightly drooped
    beak = cylinder("Beak", 0.075, 0.46, (0, -0.40, 2.11), beak_mat, verts=8, r2=0.015,
                    rot=(math.radians(-86), 0, 0), pivot=(0, -0.18, 2.11))
    parent(beak, head)

    # Painted eyes on both sides of the head
    for side, sx in (("L", 1), ("R", -1)):
        ew = cylinder(f"EyeWhite_{side}", 0.065, 0.02, (sx * 0.161, -0.05, 2.20), eye_white, verts=16,
                      rot=(0, math.radians(90), 0))
        parent(ew, head)
        eb = cylinder(f"EyePupil_{side}", 0.032, 0.02, (sx * 0.172, -0.07, 2.19), eye_black, verts=12,
                      rot=(0, math.radians(90), 0))
        parent(eb, head)

    return root


# ---------- cloth blob ----------

def build_blob():
    felt = material("Blob_Felt", (0.80, 0.42, 0.14), roughness=1.0)
    stitch_mat = material("Blob_Stitch", (0.12, 0.06, 0.03), roughness=0.9)
    eye_white = material("Blob_EyeWhite", (0.92, 0.90, 0.85), roughness=0.4)
    eye_black = material("Blob_EyeBlack", (0.02, 0.02, 0.02), roughness=0.3)
    mouth_mat = material("Blob_Mouth", (0.82, 0.32, 0.38), roughness=0.8)
    mouth_dark = material("Blob_MouthInside", (0.25, 0.04, 0.06), roughness=0.9)

    root = empty("ClothBlob")

    # Lumpy stuffed body: an icosphere pushed in and out with smooth noise, flat on the bottom
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=4, radius=0.5, location=(0, 0, 0))
    body = bpy.context.active_object
    bm = bmesh.new()
    bm.from_mesh(body.data)
    seed = Vector((3.1, 7.7, 1.3))
    for v in bm.verts:
        d = v.co.normalized()
        lump = mathutils.noise.noise(d * 1.8 + seed) * 0.10 + mathutils.noise.noise(d * 4.0 + seed) * 0.025
        v.co = d * (0.5 + lump)
        v.co.x *= 0.92
        v.co.y *= 0.88
        v.co.z *= 0.86
        v.co.z += 0.42
        if v.co.z < 0.03:
            v.co.z = 0.03 + (v.co.z - 0.03) * 0.15  # squash the bottom so it sits on the floor
    bm.to_mesh(body.data)
    bm.free()
    bake(body, "Body", felt)
    parent(body, root)

    def surface(direction, origin_z):
        """Point on the body's surface hit by a ray fired inward from outside."""
        d = Vector(direction).normalized()
        start = Vector((0, 0, origin_z)) + d * 2.0
        hit, loc, normal, _ = body.ray_cast(start, -d)
        return (loc, normal) if hit else (Vector((0, 0, origin_z)) + d * 0.45, d)

    # Mismatched button eyes (one bigger, pupils looking different ways), slightly sunk in
    for side, sx, size, look in (("L", 1, 0.22, Vector((0.02, 0, 0.015))), ("R", -1, 0.16, Vector((-0.01, 0, -0.02)))):
        loc, n = surface((sx * 0.38, -1, 0.35), 0.42)
        ew = sphere(f"EyeWhite_{side}", (size, size * 0.45, size), loc + n * 0.02, eye_white, segments=20, rings=10)
        ew.rotation_euler = n.to_track_quat("-Y", "Z").to_euler()
        parent(ew, body)
        pupil = sphere(f"EyePupil_{side}", (size * 0.42, size * 0.25, size * 0.42),
                       loc + n * (0.02 + size * 0.2) + look, eye_black, segments=12, rings=6)
        pupil.rotation_euler = ew.rotation_euler
        parent(pupil, body)

    # Pink felt mouth with a dark opening
    loc, n = surface((0, -1, -0.12), 0.42)
    lips = sphere("Mouth", (0.24, 0.07, 0.13), loc + n * 0.015, mouth_mat, segments=20, rings=8)
    lips.rotation_euler = n.to_track_quat("-Y", "Z").to_euler()
    parent(lips, body)
    inside = sphere("MouthInside", (0.15, 0.06, 0.06), loc + n * 0.04, mouth_dark, segments=16, rings=6)
    inside.rotation_euler = lips.rotation_euler
    parent(inside, body)

    # A sewn seam running over the top of its head, front to back
    for i in range(9):
        a = math.radians(-15 + i * 15)
        loc, n = surface((0, math.sin(a), math.cos(a)), 0.42)  # +a runs from the forehead over the top to the back
        st = box(f"Stitch_{i:02d}", (0.08, 0.022, 0.022), loc - n * 0.002, stitch_mat, bevel=0)
        st.rotation_euler = n.to_track_quat("Z", "X").to_euler()
        parent(st, body)

    return root


# ---------- entry point ----------

if __name__ == "__main__":
    which = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "duck"
    clear_scene()
    build_duck() if which == "duck" else build_blob()
    bpy.context.scene.cursor.location = (0, 0, 0)
    bpy.ops.object.select_all(action="DESELECT")
