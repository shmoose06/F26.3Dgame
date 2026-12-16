"""Builds the Croak blockout (frog puppet with red scarf) in Blender.

Run inside Blender: Scripting tab -> Open this file -> Run Script.
Or headless: blender --background --python build_croak.py
Units are meters. Croak is ~2 m tall, faces -Y (Blender's front view), feet at Z=0.
"""
import math
import bpy

# ---------- helpers ----------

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
    mat.diffuse_color = (*rgb, 1.0)  # color shown in Solid view
    return mat


def finish(obj, name, mat, parent, smooth=True):
    obj.name = name
    obj.data.name = name
    obj.data.materials.append(mat)
    if smooth:
        for poly in obj.data.polygons:
            poly.use_smooth = True
    obj.parent = parent
    return obj


def sphere(name, dims, loc, mat, parent, segments=16, rings=8):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, radius=0.5, location=loc)
    obj = bpy.context.active_object
    obj.scale = dims  # radius 0.5 -> scale equals final dimensions
    return finish(obj, name, mat, parent)


def cylinder(name, dims, loc, mat, parent, rot=(0, 0, 0), verts=12):
    bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=0.5, depth=1.0, location=loc, rotation=rot)
    obj = bpy.context.active_object
    obj.scale = dims
    return finish(obj, name, mat, parent)


def mirrored(fn, name, dims, loc, mat, parent, **kw):
    x, y, z = loc
    fn(name + "_L", dims, (x, y, z), mat, parent, **kw)
    fn(name + "_R", dims, (-x, y, z), mat, parent, **kw)


# ---------- build ----------

clear_scene()

GREEN = material("Croak_Green", (0.20, 0.50, 0.10))
BELLY = material("Croak_Belly", (0.62, 0.78, 0.36))
RED = material("Croak_Scarf", (0.62, 0.05, 0.04), roughness=0.9)
WHITE = material("Croak_EyeWhite", (0.90, 0.90, 0.88), roughness=0.4)
BLACK = material("Croak_Pupil", (0.02, 0.02, 0.02), roughness=0.3)
MOUTH = material("Croak_Mouth", (0.05, 0.12, 0.03))

root = bpy.data.objects.new("Croak", None)  # empty at the feet that holds every part
bpy.context.scene.collection.objects.link(root)

# Body and belly
sphere("Body", (0.9, 0.8, 0.8), (0, 0, 0.75), GREEN, root)
sphere("Belly", (0.55, 0.25, 0.55), (0, -0.30, 0.70), BELLY, root)

# Head, eye bumps, eye whites, pupils
head = sphere("Head", (1.0, 0.85, 0.62), (0, 0, 1.42), GREEN, root)
mirrored(sphere, "EyeBump", (0.28, 0.28, 0.28), (0.22, 0, 1.79), GREEN, root)
mirrored(sphere, "EyeWhite", (0.18, 0.18, 0.18), (0.22, -0.09, 1.80), WHITE, root)
mirrored(sphere, "Pupil", (0.08, 0.08, 0.08), (0.22, -0.165, 1.80), BLACK, root, segments=12, rings=6)

# Mouth: lower half of a thin torus, wrapped onto the face
bpy.ops.mesh.primitive_torus_add(major_radius=0.26, minor_radius=0.018, major_segments=32, minor_segments=6,
                                 location=(0, -0.40, 1.44), rotation=(math.radians(90), 0, 0))
mouth = bpy.context.active_object
mesh = mouth.data
import bmesh
bm = bmesh.new()
bm.from_mesh(mesh)
# torus lies in its local XY plane; after the 90 degree X rotation local +Y points up, so drop the top half
bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.y > -0.10], context="VERTS")
bm.to_mesh(mesh)
bm.free()
shrink = mouth.modifiers.new("WrapToFace", "SHRINKWRAP")
shrink.target = head
shrink.offset = 0.012
bpy.context.view_layer.objects.active = mouth
bpy.ops.object.modifier_apply(modifier=shrink.name)
finish(mouth, "Mouth", MOUTH, root)

# Arms straight out (T-pose, for Mixamo), hands, legs, feet
mirrored(cylinder, "Arm", (0.12, 0.12, 0.65), (0.655, 0, 0.95), GREEN, root, rot=(0, math.radians(90), 0))
mirrored(sphere, "Hand", (0.17, 0.15, 0.15), (1.0, 0, 0.95), GREEN, root)
mirrored(cylinder, "Leg", (0.15, 0.15, 0.45), (0.17, 0, 0.225), GREEN, root)
mirrored(sphere, "Foot", (0.30, 0.35, 0.10), (0.17, -0.05, 0.05), GREEN, root)

# Scarf: ring that fills the neck gap between body and head, plus a hanging tail
bpy.ops.mesh.primitive_torus_add(major_radius=0.38, minor_radius=0.08, major_segments=24, minor_segments=8,
                                 location=(0, 0, 1.12))
scarf = bpy.context.active_object
scarf.scale = (1.0, 0.9, 1.0)
finish(scarf, "Scarf", RED, root)
bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.2, -0.37, 0.95), rotation=(0, math.radians(15), 0))
tail = bpy.context.active_object
tail.scale = (0.12, 0.04, 0.30)
finish(tail, "ScarfTail", RED, root, smooth=False)
bev = tail.modifiers.new("SoftEdges", "BEVEL")
bev.width = 0.015
bev.segments = 2

bpy.ops.object.select_all(action="DESELECT")
