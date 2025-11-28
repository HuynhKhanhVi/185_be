import bpy
import sys
import math
from mathutils import Vector

# Nhận argument file glb và output
argv = sys.argv
glb_path = argv[-2]
output_path = argv[-1]

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=glb_path)

meshes = [obj for obj in bpy.context.scene.objects if obj.type == 'MESH']
if not meshes:
    print("Không tìm thấy mesh trong file GLB!")
    sys.exit(1)
model = meshes[0]

bpy.ops.object.select_all(action='DESELECT')
model.select_set(True)
bpy.context.view_layer.objects.active = model
bpy.ops.object.origin_set(type='ORIGIN_GEOMETRY', center='BOUNDS')
model.location = (0, 0, 0)

bbox = [model.matrix_world @ Vector(corner) for corner in model.bound_box]
x_coords = [v.x for v in bbox]
y_coords = [v.y for v in bbox]
z_coords = [v.z for v in bbox]
center = (
    sum(x_coords) / 8,
    sum(y_coords) / 8,
    sum(z_coords) / 8
)
size_x = max(x_coords) - min(x_coords)
size_y = max(y_coords) - min(y_coords)
size_z = max(z_coords) - min(z_coords)

scene = bpy.context.scene
scene.render.resolution_x = 1920
scene.render.resolution_y = 1080
aspect = scene.render.resolution_x / scene.render.resolution_y if scene.render.resolution_y > 0 else 1.0

# Fit cả chiều rộng và chiều cao, lấy khoảng cách xa hơn
fov_deg = 70
fov_y = math.radians(fov_deg)
fov_x = 2 * math.atan(math.tan(fov_y / 2) * aspect)

theta = math.radians(45)

# Fit width (X)
half_width = size_x / 2
distance_x = half_width / math.tan(fov_x / 2)
# Fit height (Z), chú ý góc nghiêng
half_height = (size_z / 2) / math.cos(theta)
distance_z = half_height / math.tan(fov_y / 2)

distance = max(distance_x, distance_z)
distance *= 1.04  # +4% margin, không bao giờ bị cắt mép!

cam_height = distance * math.sin(theta)
cam_forward = distance * math.cos(theta)

cam_data = bpy.data.cameras.new('Camera')
cam_data.angle = fov_y
cam_obj = bpy.data.objects.new('Camera', cam_data)
scene.collection.objects.link(cam_obj)
scene.camera = cam_obj

cam_obj.location = (
    center[0],
    center[1] - cam_forward * 4,
    center[2] + cam_height
)

look_at = Vector(center) - Vector(cam_obj.location)
cam_obj.rotation_mode = 'QUATERNION'
cam_obj.rotation_quaternion = Vector((0.0, 0.0, -1.0)).rotation_difference(look_at)

# Tạo ánh sáng cùng hướng camera, cao hơn model
light_data = bpy.data.lights.new(name="light", type='SUN')
light = bpy.data.objects.new(name="light", object_data=light_data)
scene.collection.objects.link(light)
light.location = (
    center[0],
    center[1] - cam_forward,
    center[2] + cam_height + max(size_x, size_z)/2  # cao hơn camera một chút
)
light.data.energy = 5

# Background trắng
if bpy.context.scene.world is None:
    bpy.context.scene.world = bpy.data.worlds.new("World")
bpy.context.scene.world.use_nodes = False
bpy.context.scene.world.color = (1, 1, 1)

scene.render.image_settings.file_format = 'JPEG'
scene.render.film_transparent = False  # Nền trắng

scene.render.filepath = output_path
bpy.ops.render.render(write_still=True)
print("Rendered thumbnail:", output_path)
