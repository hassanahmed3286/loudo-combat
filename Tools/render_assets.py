"""Render a contact sheet of the actual original models for visual review."""
import bpy, os, math
from mathutils import Vector
root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
bpy.ops.wm.open_mainfile(filepath=os.path.join(root,'ArtSource','LudoCombat.blend'))
for obj in bpy.data.objects:
    if obj.parent is None:obj.location=(0,0,0)
knight=bpy.data.objects.get('Knight');knight.location=(-1.7,0,0)
bpy.data.objects['Sword'].location=(-.55,0,.12)
bpy.data.objects['Dagger'].location=(.18,0,.12)
bpy.data.objects['Hammer'].location=(1.1,0,.12)
bpy.data.objects['Blaster'].location=(2.05,0,.4)
bpy.data.objects['Blaster'].rotation_euler.z=-.3
bpy.data.objects['Tile'].location=(0,1,-.15)
bpy.data.objects['Tile'].hide_render=True
floor=bpy.data.materials.new('Studio floor');floor.diffuse_color=(.018,.028,.05,1)
bpy.ops.mesh.primitive_plane_add(size=200, location=(0,0,-.12));bpy.context.object.data.materials.append(floor)
def area(name,location,power,color,size):
    data=bpy.data.lights.new(name,'AREA');data.energy=power;data.color=color;data.shape='DISK';data.size=size
    obj=bpy.data.objects.new(name,data);bpy.context.collection.objects.link(obj);obj.location=location
    obj.rotation_euler=(Vector((0,0,.7))-obj.location).to_track_quat('-Z','Y').to_euler()
area('Warm key',(-3,-4,6),950,(1,.83,.64),5)
area('Blue edge',(2,2,4),1200,(.35,.67,1),4)
area('Fill',(4,-3,3),500,(.8,.9,1),4)
data=bpy.data.cameras.new('Preview');camera=bpy.data.objects.new('Preview',data);bpy.context.collection.objects.link(camera)
camera.location=(4,-9,5);target=Vector((.0,0,.72));camera.rotation_euler=(target-camera.location).to_track_quat('-Z','Y').to_euler()
data.type='ORTHO';data.ortho_scale=6.4
scene=bpy.context.scene;scene.camera=camera;scene.render.engine='CYCLES';scene.cycles.samples=32
scene.render.resolution_x=1200;scene.render.resolution_y=720;scene.render.resolution_percentage=100
scene.world.color=(.1,.1,.1)
out=os.path.join(root,'Documentation','Screenshots');os.makedirs(out,exist_ok=True)
scene.render.filepath=os.path.join(out,'assets.png')
bpy.ops.render.render(write_still=True)
