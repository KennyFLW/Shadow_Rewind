"""Chapter 1 — 'Cánh cổng băng giá': the snowmobile garage.

Run:  blender -b -P Blender/ch1_garage.py -- <out_dir>
Writes Ch1_Garage.fbx (+ .blend) to Assets/Models and a preview render to Docs/.
"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import fs_lib as L  # noqa: E402

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), ".."))
argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
PREVIEW = "--no-render" not in argv

L.reset_scene()
H = 3.0  # wall height

# ---------------- base & shell ----------------
L.box("Base_Snow", (7.2, 7.2, 0.7), (0, 0, -0.5), "snow", bevel=0.18)
L.box("Floor", (6.4, 6.4, 0.16), (0, 0, -0.08), "concrete", bevel=0.03)
for i, x in enumerate([-1.6, 0, 1.6]):
    L.box(f"Floor_Seam{i}", (0.03, 6.3, 0.01), (x, 0, 0.005), "concrete_dark", bevel=0)

# West wall (x = -3.2) and north wall (y = +3.2)
L.box("Wall_W", (0.25, 6.65, H), (-3.32, 0.12, H / 2), "wall", bevel=0.03)
L.box("Wall_N", (6.4, 0.25, H), (0.12, 3.32, H / 2), "wall", bevel=0.03)
L.box("Wall_W_Trim", (0.06, 6.4, 0.35), (-3.17, 0, 0.175), "wall_dark", bevel=0.01)
L.box("Wall_N_Trim", (6.4, 0.06, 0.35), (0, 3.17, 0.175), "wall_dark", bevel=0.01)
# corrugated ribs
for i in range(16):
    y = -2.9 + i * 0.4
    if -1.75 < y < 0.55:  # leave room for door + panel
        continue
    L.box(f"Rib_W{i}", (0.05, 0.08, H - 0.4), (-3.17, y, H / 2 + 0.15), "rib", bevel=0.01)
for i in range(16):
    x = -2.9 + i * 0.4
    if -0.1 < x < 2.6:  # roll door opening
        continue
    L.box(f"Rib_N{i}", (0.08, 0.05, H - 0.4), (x, 3.17, H / 2 + 0.15), "rib", bevel=0.01)
# roof beams sticking over the walls
for i, y in enumerate([-2.2, 0.0, 2.2]):
    L.box(f"Beam{i}", (0.22, 0.3, 0.22), (-3.1, y, H + 0.05), "steel_dark", bevel=0.02)
L.box("Beam_N", (6.6, 0.3, 0.22), (0.1, 3.2, H + 0.05), "steel_dark", bevel=0.02)

# ---------------- roll-up garage door (north wall), half open with snow blowing in ----------------
L.box("RollDoor_Frame_L", (0.18, 0.35, H), (-0.1, 3.2, H / 2), "hazard_yellow", bevel=0.02)
L.box("RollDoor_Frame_R", (0.18, 0.35, H), (2.65, 3.2, H / 2), "hazard_yellow", bevel=0.02)
for i in range(6):
    z = 0.95 + i * 0.34
    L.box(f"RollDoor_Slat{i}", (2.6, 0.12, 0.3), (1.28, 3.24, z + 0.15), "steel", bevel=0.02, )
L.box("RollDoor_Gap", (2.6, 0.05, 0.9), (1.28, 3.36, 0.45), mat_dark := L.mat("night", (0.05, 0.10, 0.2), emission=(0.25, 0.45, 0.9), strength=0.6), bevel=0)
L.blob("SnowDrift1", 0.9, (1.1, 2.55, 0.0), (1.4, 0.9, 0.28))
L.blob("SnowDrift2", 0.6, (2.0, 2.2, 0.0), (1.2, 1.0, 0.22))
L.blob("SnowDrift3", 0.4, (0.4, 2.0, 0.0), (1.0, 1.0, 0.2))

# ---------------- parking bays ----------------
for i, x in enumerate([-0.35, 1.25, 2.85]):
    L.box(f"Bay_Line{i}", (0.07, 2.4, 0.012), (x, 0.7, 0.006), "hazard_yellow", bevel=0)
# oil stain where the missing snowmobile stood
L.cyl("OilStain", 0.45, 0.005, (2.0, 0.9, 0.004), L.mat("stain", (0.12, 0.12, 0.13), rough=0.3), verts=16, bevel=0)

# ---------------- snowmobile (bay 1) ----------------
sx, sy = 0.45, 0.75
parts = [
    L.box("ski_l", (0.12, 1.9, 0.05), (sx - 0.32, sy + 0.25, 0.05), "steel_dark"),
    L.box("ski_r", (0.12, 1.9, 0.05), (sx + 0.32, sy + 0.25, 0.05), "steel_dark"),
    L.box("ski_tip_l", (0.12, 0.3, 0.05), (sx - 0.32, sy + 1.25, 0.14), "steel_dark", rot=(math.radians(35), 0, 0)),
    L.box("ski_tip_r", (0.12, 0.3, 0.05), (sx + 0.32, sy + 1.25, 0.14), "steel_dark", rot=(math.radians(35), 0, 0)),
    L.box("strut_l", (0.06, 0.06, 0.3), (sx - 0.32, sy + 0.6, 0.2), "steel"),
    L.box("strut_r", (0.06, 0.06, 0.3), (sx + 0.32, sy + 0.6, 0.2), "steel"),
    L.box("track", (0.55, 1.5, 0.28), (sx, sy - 0.25, 0.2), "rubber", bevel=0.06),
    L.box("body", (0.78, 1.3, 0.38), (sx, sy + 0.2, 0.48), "orange", bevel=0.08),
    L.box("hood", (0.7, 0.6, 0.3), (sx, sy + 0.8, 0.55), "orange", bevel=0.1, rot=(math.radians(-18), 0, 0)),
    L.box("stripe", (0.8, 1.0, 0.06), (sx, sy + 0.1, 0.36), "black", bevel=0.01),
    L.box("windshield", (0.62, 0.06, 0.32), (sx, sy + 0.55, 0.86), L.mat("glass", rough=0.05, alpha=0.55), bevel=0.02, rot=(math.radians(-25), 0, 0)),
    L.cyl("handlebar", 0.025, 0.8, (sx, sy + 0.38, 0.84), "steel_dark", rot=(0, math.radians(90), 0)),
    L.cyl("headlight", 0.08, 0.04, (sx, sy + 1.1, 0.6), L.mat("headlamp", (1, 0.95, 0.8), emission=(1, 0.95, 0.8), strength=2.0), rot=(math.radians(80), 0, 0)),
]
snow = L.join("INT_Snowmobile", parts)
seat = L.box("INT_SnowmobileSeat", (0.5, 0.9, 0.16), (sx, sy - 0.3, 0.75), L.mat("seat", (0.1, 0.1, 0.12), rough=0.5), bevel=0.06)
L.set_origin_bottom(seat)

# ---------------- workbench + toolbox (north wall, left) ----------------
bx, by = -2.0, 2.7
wb = [L.box("bench_top", (1.8, 0.7, 0.08), (bx, by, 0.9), "wood", bevel=0.02)]
for dx in (-0.8, 0.8):
    for dy in (-0.28, 0.28):
        wb.append(L.box("leg", (0.07, 0.07, 0.86), (bx + dx, by + dy, 0.43), "steel_dark"))
wb.append(L.box("shelf_low", (1.7, 0.6, 0.04), (bx, by, 0.25), "wood_dark"))
wb.append(L.box("vise", (0.18, 0.2, 0.16), (bx + 0.7, by - 0.25, 1.02), "blue"))
L.join("Workbench", wb)
pb = [L.box("pegboard", (1.7, 0.04, 0.9), (bx, 3.15, 1.65), "cork", bevel=0.01)]
for i, (dx, h) in enumerate([(-0.6, 0.35), (-0.3, 0.45), (0.0, 0.3), (0.35, 0.5), (0.6, 0.28)]):
    pb.append(L.box(f"tool{i}", (0.05, 0.04, h), (bx + dx, 3.1, 1.75 - h / 4), "steel" if i % 2 else "red", bevel=0.01))
L.join("Pegboard", pb)
# lower boxes under bench
L.box("Crate_Bench1", (0.5, 0.45, 0.35), (bx - 0.5, by, 0.45), "wood_dark", bevel=0.02)
tb = [
    L.box("tb_body", (0.62, 0.32, 0.26), (bx - 0.2, by - 0.05, 1.07), "red", bevel=0.03),
    L.box("tb_lid", (0.64, 0.34, 0.06), (bx - 0.2, by - 0.05, 1.22), "red", bevel=0.02),
    L.box("tb_handle", (0.3, 0.04, 0.05), (bx - 0.2, by - 0.05, 1.28), "black"),
    L.box("tb_latch", (0.08, 0.03, 0.08), (bx - 0.2, by - 0.22, 1.16), L.mat("rust", (0.45, 0.22, 0.1), rough=0.95)),
]
L.join("INT_Toolbox", tb)

# ---------------- bucket with frozen page ----------------
bk = [
    L.cyl("bucket", 0.22, 0.4, (-1.0, 1.8, 0.2), "steel", verts=14, bevel=0.01),
    L.cyl("bucket_ice", 0.2, 0.04, (-1.0, 1.8, 0.39), L.mat("ice", rough=0.1), verts=14, bevel=0),
    L.box("bucket_paper", (0.12, 0.16, 0.01), (-0.98, 1.8, 0.405), "paper", bevel=0, rot=(0, 0, 0.4)),
]
L.join("INT_Bucket", bk)

# ---------------- shelf on west wall with crates, fuel cans, oil can ----------------
shx, shy = -2.85, 2.1
sh = []
for dz in (0.05, 0.75, 1.45, 2.15):
    sh.append(L.box("shelf_board", (0.55, 1.5, 0.05), (shx, shy, dz + 0.02), "steel", bevel=0.01))
for dy in (-0.72, 0.72):
    for dx in (-0.25, 0.25):
        sh.append(L.box("shelf_post", (0.05, 0.05, 2.25), (shx + dx, shy + dy, 1.12), "steel_dark", bevel=0))
L.join("Shelf", sh)
L.box("Crate_S1", (0.45, 0.55, 0.4), (shx, shy - 0.4, 0.3), "wood", bevel=0.02)
L.box("Crate_S2", (0.45, 0.5, 0.35), (shx, shy + 0.35, 0.27), "wood_dark", bevel=0.02)
for i, dy in enumerate((-0.45, -0.05)):
    L.box(f"FuelCan{i}", (0.18, 0.32, 0.38), (shx, shy + dy, 0.99), "red", bevel=0.03)
L.box("Crate_S3", (0.45, 0.6, 0.3), (shx, shy + 0.4, 1.64), "wood", bevel=0.02)
L.box("Box_S4", (0.4, 0.4, 0.25), (shx, shy - 0.4, 2.31), L.mat("cardboard", (0.6, 0.45, 0.28)), bevel=0.02)
oil = [
    L.cyl("oil_body", 0.08, 0.22, (shx + 0.05, shy + 0.5, 0.88), "green", verts=12),
    L.cyl("oil_spout", 0.015, 0.16, (shx + 0.05, shy + 0.56, 1.03), "steel", verts=8, rot=(math.radians(-30), 0, 0)),
]
L.join("INT_OilCan", oil)

# ---------------- station door (west wall) + keypad covered by ice ----------------
dy = -1.05
L.box("Door_Frame", (0.12, 1.3, 2.35), (-3.16, dy, 1.17), "hazard_yellow", bevel=0.02)
for i in range(5):  # hazard stripes on frame
    L.box(f"Door_Stripe{i}", (0.13, 0.14, 0.1), (-3.16, dy - 0.58 + (i % 2) * 1.16, 0.3 + i * 0.45), "black", bevel=0, rot=(math.radians(45), 0, 0))
door = [
    L.box("door_leaf", (0.1, 1.05, 2.15), (-3.1, dy, 1.08), "steel", bevel=0.03),
    L.box("door_window", (0.11, 0.4, 0.3), (-3.1, dy, 1.6), L.mat("door_glass", (0.3, 0.45, 0.6), rough=0.1, emission=(0.2, 0.3, 0.45), strength=0.4)),
    L.box("door_handle", (0.06, 0.3, 0.05), (-3.03, dy + 0.35, 1.05), "steel_dark"),
    L.box("door_frost", (0.11, 1.05, 0.3), (-3.09, dy, 0.15), L.mat("ice", rough=0.1)),
]
L.join("INT_MainDoor", door)
panel = [
    L.box("panel_body", (0.08, 0.32, 0.45), (-3.13, 0.05, 1.35), "steel_dark", bevel=0.02),
    L.box("panel_screen", (0.09, 0.24, 0.1), (-3.1, 0.05, 1.5), L.mat("screen_red", rough=0.3, emission=(0.95, 0.15, 0.1), strength=1.5)),
]
for r in range(4):
    for c in range(3):
        panel.append(L.box("key", (0.09, 0.05, 0.05), (-3.1, -0.02 + c * 0.07, 1.36 - r * 0.07), "steel"))
L.join("INT_DoorPanel", panel)
ice = L.blob("INT_PanelIce", 0.32, (-3.05, 0.05, 1.35), (0.45, 0.75, 1.0), L.mat("ice_block", (0.6, 0.85, 1.0), rough=0.05, alpha=0.7), subdiv=1)

# ---------------- manifest clipboard & duty board on west wall ----------------
mf = [
    L.box("clip_board", (0.04, 0.38, 0.5), (-3.17, -2.3, 1.5), "wood", bevel=0.01),
    L.box("clip_paper", (0.045, 0.32, 0.42), (-3.16, -2.3, 1.48), "paper", bevel=0),
    L.box("clip", (0.05, 0.14, 0.05), (-3.15, -2.3, 1.73), "steel"),
]
for i in range(6):
    mf.append(L.box("line", (0.047, 0.24, 0.012), (-3.155, -2.3, 1.62 - i * 0.06), "black", bevel=0))
L.join("INT_Manifest", mf)
db = [L.box("duty_board", (0.04, 0.7, 0.5), (-3.17, 0.85, 1.6), "cork", bevel=0.01)]
for i in range(6):
    db.append(L.box("duty_note", (0.045, 0.16, 0.12), (-3.16, 0.6 + (i % 3) * 0.25, 1.7 - (i // 3) * 0.2), L.mat(f"note{i}", [(0.95, 0.9, 0.5), (0.7, 0.9, 1.0), (1.0, 0.7, 0.7)][i % 3]), bevel=0))
L.join("INT_DutyBoard", db)

# ---------------- props: barrels, heater pipe, lamps ----------------
for i, (x, y) in enumerate([(-2.6, -2.6), (-2.1, -2.7)]):
    L.cyl(f"Barrel{i}", 0.28, 0.85, (x, y, 0.43), "blue" if i == 0 else "red", verts=14, bevel=0.02)
    L.cyl(f"BarrelRing{i}", 0.29, 0.04, (x, y, 0.6), "steel_dark", verts=14, bevel=0)
L.cyl("HeaterPipe_W", 0.05, 6.2, (-3.12, 0, 0.5), "steel", verts=8, rot=(math.radians(90), 0, 0))
L.cyl("HeaterPipe_N", 0.05, 6.2, (0, 3.12, 0.5), "steel", verts=8, rot=(0, math.radians(90), 0))

lamp = [
    L.cyl("cable", 0.01, 0.9, (0.6, 0.6, 2.75), "black", verts=6, bevel=0),
    L.cone("shade", 0.35, 0.08, 0.25, (0.6, 0.6, 2.2), "steel_dark", verts=16),
]
L.join("Lamp_Ceiling", lamp)
L.blob("FX_Bulb_Ceiling", 0.08, (0.6, 0.6, 2.05), (1, 1, 1), L.mat("bulb", (1, 0.8, 0.5), emission=(1, 0.75, 0.4), strength=12), subdiv=1)
L.box("Lamp_Door", (0.15, 0.3, 0.12), (-3.12, dy, 2.5), "steel_dark", bevel=0.02)
L.blob("FX_Bulb_Door", 0.07, (-3.05, dy, 2.42), (1, 1.6, 0.8), L.mat("bulb"), subdiv=1)


# ---------------- extra props in the open floor ----------------
sl = [
    L.box("sled_bed", (0.9, 1.4, 0.08), (-1.2, -1.2, 0.18), "wood", bevel=0.02),
    L.box("sled_run_l", (0.06, 1.6, 0.06), (-1.6, -1.2, 0.05), "steel_dark"),
    L.box("sled_run_r", (0.06, 1.6, 0.06), (-0.8, -1.2, 0.05), "steel_dark"),
    L.box("sled_box", (0.6, 0.5, 0.35), (-1.2, -0.9, 0.4), "blue", bevel=0.03),
    L.box("sled_box2", (0.5, 0.4, 0.25), (-1.15, -1.55, 0.35), "wood_dark", bevel=0.02),
    L.cyl("sled_rope", 0.03, 0.95, (-1.2, -1.25, 0.6), "hazard_yellow", verts=6, rot=(0, math.radians(90), 0)),
]
L.join("CargoSled", sl)
for i, (x, y) in enumerate([(2.3, -2.4), (2.75, -2.1)]):
    L.cyl(f"Tire{i}", 0.3, 0.14, (x, y, 0.07 + i * 0.0), "rubber", verts=16, bevel=0.03)
L.cyl("Tire2", 0.3, 0.14, (2.5, -2.25, 0.21), "rubber", verts=16, bevel=0.03)
L.blob("SnowPrints", 0.12, (1.6, 1.6, 0.0), (1.0, 1.6, 0.1))
L.blob("SnowPrints2", 0.12, (1.9, 0.9, 0.0), (1.0, 1.6, 0.1))

# ---------------- lights for the preview render ----------------
L.point_light("L_Ceiling", (0.6, 0.6, 1.95), (1.0, 0.72, 0.42), 220, 0.15)
L.point_light("L_Door", (-2.85, dy, 2.3), (1.0, 0.7, 0.4), 60, 0.1)
L.point_light("L_Outside", (1.3, 3.9, 0.6), (0.4, 0.6, 1.0), 120, 0.4)

if PREVIEW:
    L.setup_render()
    L.render(os.path.join(ROOT, "Docs", "preview_ch1_garage.png"))
L.export(os.path.join(ROOT, "Assets", "Models", "Ch1_Garage.fbx"),
         os.path.join(ROOT, "Blender", "ch1_garage.blend"))
print("DONE ch1")
