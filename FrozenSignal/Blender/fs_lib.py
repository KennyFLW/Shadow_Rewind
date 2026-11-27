"""Shared helpers for building Frozen Signal dioramas in Blender (run headless with blender -b -P).

Style: small cut-away rooms on a snowy base, flat-shaded low-poly shapes with soft bevels,
cold blue exterior against warm interior lamps.

Naming convention read by Unity:
  INT_<Name>  interactable object (Unity adds a collider + behaviour by name)
  FX_<Name>   emissive / light-marker object (Unity adds a light)
  everything else is static decoration.
"""
import math
import os
import bpy
import bmesh
from mathutils import Vector

_MATS = {}

PALETTE = {
    "concrete": (0.36, 0.37, 0.39),
    "concrete_dark": (0.22, 0.23, 0.25),
    "wall": (0.30, 0.40, 0.43),
    "wall_dark": (0.17, 0.23, 0.26),
    "rib": (0.26, 0.34, 0.37),
    "snow": (0.86, 0.91, 0.96),
    "ice": (0.55, 0.80, 0.95),
    "steel": (0.48, 0.50, 0.53),
    "steel_dark": (0.16, 0.17, 0.19),
    "hazard_yellow": (0.95, 0.70, 0.08),
    "black": (0.04, 0.04, 0.05),
    "wood": (0.45, 0.28, 0.15),
    "wood_dark": (0.28, 0.17, 0.09),
    "red": (0.72, 0.12, 0.08),
    "orange": (0.92, 0.38, 0.06),
    "green": (0.15, 0.42, 0.20),
    "blue": (0.10, 0.25, 0.55),
    "paper": (0.92, 0.90, 0.82),
    "cork": (0.62, 0.45, 0.28),
    "rubber": (0.07, 0.07, 0.08),
    "glass": (0.55, 0.75, 0.90),
    "lamp_warm": (1.0, 0.72, 0.38),
    "screen_green": (0.20, 0.95, 0.45),
    "screen_red": (0.95, 0.15, 0.10),
}


def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    _MATS.clear()


def mat(name, color=None, rough=0.75, metal=0.0, emission=None, strength=4.0, alpha=1.0):
    key = name
    if key in _MATS:
        return _MATS[key]
    if color is None:
        color = PALETTE[name]
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Roughness"].default_value = rough
    bsdf.inputs["Metallic"].default_value = metal
    if emission is not None:
        bsdf.inputs["Emission Color"].default_value = (*emission, 1.0)
        bsdf.inputs["Emission Strength"].default_value = strength
    if alpha < 1.0:
        bsdf.inputs["Alpha"].default_value = alpha
        m.blend_method = "BLEND"
    m.diffuse_color = (*color, alpha)  # carried into FBX / viewport
    _MATS[key] = m
    return m


def _finish(obj, material, bevel):
    if material is not None:
        obj.data.materials.append(material if not isinstance(material, str) else mat(material))
    if bevel > 0:
        mod = obj.modifiers.new("bevel", "BEVEL")
        mod.width = bevel
        mod.segments = 2
        mod.limit_method = "ANGLE"
    for poly in obj.data.polygons:
        poly.use_smooth = False
    return obj


def box(name, size, loc, material=None, bevel=0.02, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot)
    o = bpy.context.active_object
    o.name = name
    o.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return _finish(o, material, bevel)


def cyl(name, radius, depth, loc, material=None, verts=12, bevel=0.01, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=radius, depth=depth, location=loc, rotation=rot)
    o = bpy.context.active_object
    o.name = name
    return _finish(o, material, bevel)


def cone(name, r1, r2, depth, loc, material=None, verts=12, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=r1, radius2=r2, depth=depth, location=loc, rotation=rot)
    o = bpy.context.active_object
    o.name = name
    return _finish(o, material, 0)


def blob(name, radius, loc, scale=(1, 1, 0.4), material="snow", subdiv=2):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=subdiv, radius=radius, location=loc)
    o = bpy.context.active_object
    o.name = name
    o.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return _finish(o, material, 0)


def join(name, objs):
    """Join several parts into one object (keeps every material). Returns the result."""
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    for o in objs:
        for m in o.modifiers:
            bpy.context.view_layer.objects.active = o
            bpy.ops.object.modifier_apply(modifier=m.name)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    o = bpy.context.active_object
    o.name = name
    return o


def set_origin_bottom(obj):
    """Put the pivot at the bottom-centre of the bounding box so Unity can lift/slide it simply."""
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    pts = [obj.matrix_world @ Vector(c) for c in obj.bound_box]
    cx = sum(p.x for p in pts) / 8
    cy = sum(p.y for p in pts) / 8
    z = min(p.z for p in pts)
    bpy.context.scene.cursor.location = (cx, cy, z)
    bpy.ops.object.origin_set(type="ORIGIN_CURSOR")


def point_light(name, loc, color, energy, radius=0.1):
    data = bpy.data.lights.new(name, "POINT")
    data.color = color
    data.energy = energy
    data.shadow_soft_size = radius
    o = bpy.data.objects.new(name, data)
    o.location = loc
    bpy.context.collection.objects.link(o)
    return o


def setup_render(world_color=(0.02, 0.035, 0.07), sun_color=(0.6, 0.75, 1.0), sun_energy=1.6,
                 cam_target=(0, 0, 0.9), ortho_scale=10.5, res=1080):
    scn = bpy.context.scene
    scn.render.engine = "CYCLES"
    scn.cycles.device = "CPU"
    scn.cycles.samples = 256
    scn.cycles.use_denoising = False  # the apt build of Blender has no OpenImageDenoise
    scn.render.resolution_x = res
    scn.render.resolution_y = res
    scn.view_settings.view_transform = "Filmic" if "Filmic" in [i.identifier for i in scn.view_settings.bl_rna.properties["view_transform"].enum_items] else "Standard"
    scn.view_settings.look = "None"

    world = bpy.data.worlds.new("World")
    scn.world = world
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs["Color"].default_value = (*world_color, 1)
    world.node_tree.nodes["Background"].inputs["Strength"].default_value = 1.0

    sun = bpy.data.lights.new("Sun", "SUN")
    sun.color = sun_color
    sun.energy = sun_energy
    sun.angle = math.radians(8)
    so = bpy.data.objects.new("Sun", sun)
    so.rotation_euler = (math.radians(50), math.radians(10), math.radians(-35))
    scn.collection.objects.link(so)

    cam = bpy.data.cameras.new("Cam")
    cam.type = "ORTHO"
    cam.ortho_scale = ortho_scale
    co = bpy.data.objects.new("Cam", cam)
    scn.collection.objects.link(co)
    d = Vector((1.0, -1.0, 0.95)).normalized() * 25
    target = Vector(cam_target)
    co.location = target + d
    co.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler()
    scn.camera = co


def render(path):
    bpy.context.scene.render.filepath = path
    bpy.ops.render.render(write_still=True)


def export(fbx_path, blend_path=None):
    bpy.ops.object.select_all(action="DESELECT")
    for o in bpy.context.scene.objects:
        if o.type == "MESH":
            o.select_set(True)
    os.makedirs(os.path.dirname(fbx_path), exist_ok=True)
    bpy.ops.export_scene.fbx(
        filepath=fbx_path,
        use_selection=True,
        object_types={"MESH"},
        apply_unit_scale=True,
        apply_scale_options="FBX_SCALE_UNITS",
        axis_forward="-Z",
        axis_up="Y",
        bake_space_transform=True,
        use_mesh_modifiers=True,
        mesh_smooth_type="FACE",
        path_mode="COPY",
    )
    if blend_path:
        bpy.ops.wm.save_as_mainfile(filepath=blend_path)
