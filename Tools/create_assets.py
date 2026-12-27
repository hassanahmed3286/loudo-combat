"""Original Ludo Combat assets. Run with Blender --background --python Tools/create_assets.py."""
import bpy, math, os, random, wave, struct
from mathutils import Vector

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, 'Assets', 'Resources', 'Models')
os.makedirs(OUT, exist_ok=True)
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)

def material(name, color, metal=0, rough=.34):
    m = bpy.data.materials.new(name)
    m.diffuse_color = (*color, 1)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get('Principled BSDF')
    bsdf.inputs['Base Color'].default_value = (*color, 1)
    bsdf.inputs['Metallic'].default_value = metal
    bsdf.inputs['Roughness'].default_value = rough
    return m

team = material('Team', (.85, .12, .22), .25)
ink = material('Obsidian', (.025, .04, .075), .45)
ivory = material('Porcelain', (.87, .9, .85), .25)
gold = material('Brass', (.95, .61, .18), .65)
steel = material('Steel', (.48, .68, .78), .7)
glow = material('Energy', (.35, .95, 1), .25)
rubber = material('Rubber', (.035, .045, .06), 0, .7)

def empty(name, loc=(0,0,0), parent=None):
    o=bpy.data.objects.new(name,None)
    bpy.context.collection.objects.link(o)
    o.parent=parent
    o.location=loc
    return o

def finish(o, name, loc, scale, mat, parent=None, bevel=0):
    o.name=name
    o.location=loc
    o.scale=scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bevel:
        mod=o.modifiers.new('Crafted edges','BEVEL'); mod.width=bevel; mod.segments=3
        bpy.context.view_layer.objects.active=o
        bpy.ops.object.modifier_apply(modifier=mod.name)
        mod=o.modifiers.new('Weighted normals','WEIGHTED_NORMAL')
    o.data.materials.append(mat)
    o.parent=parent
    return o

def cube(name,loc,scale,mat,parent=None,bevel=.05):
    bpy.ops.mesh.primitive_cube_add(size=1)
    return finish(bpy.context.object,name,loc,scale,mat,parent,bevel)

def ball(name,loc,scale,mat,parent=None):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=20, ring_count=12, radius=1)
    o=finish(bpy.context.object,name,loc,scale,mat,parent)
    for p in o.data.polygons:p.use_smooth=True
    return o

def cylinder(name,loc,radius,depth,mat,parent=None):
    bpy.ops.mesh.primitive_cylinder_add(vertices=32,radius=radius,depth=depth)
    return finish(bpy.context.object,name,loc,(1,1,1),mat,parent,.025)

def export(root, filename):
    bpy.ops.object.select_all(action='DESELECT')
    root.select_set(True)
    for o in root.children_recursive:o.select_set(True)
    bpy.context.view_layer.objects.active=root
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT,filename+'.fbx'),use_selection=True,
        object_types={'EMPTY','MESH'},apply_unit_scale=True,axis_forward='-Z',axis_up='Y',
        bake_anim=False,add_leaf_bones=False,path_mode='AUTO')

pawn=empty('Knight')
cylinder('Base',(0,0,.075),.42,.15,ink,pawn)
cylinder('Base_Rim',(0,0,.16),.40,.07,gold,pawn)
cylinder('Base_Team',(0,0,.205),.35,.05,team,pawn)
for side,x in [('L',-.17),('R',.17)]:
    leg=empty('Leg'+side,(x,0,.55),pawn)
    cube('Boot'+side,(0,-.045,-.19),(.27,.36,.26),ink,leg)
    cube('Shin'+side,(0,0,-.02),(.22,.25,.3),ivory,leg)
body=empty('Body',(0,0,.89),pawn)
cube('Core',(0,0,0),(.62,.4,.62),ink,body,.12)
cube('Chest',(0,-.2,.04),(.56,.12,.44),team,body,.08)
cube('Badge',(0,-.27,.06),(.16,.035,.2),gold,body,.035)
cube('Belt',(0,-.01,-.24),(.63,.43,.09),gold,body,.025)
for side,x in [('L',-.42),('R',.42)]:
    arm=empty('Arm'+side,(x,0,1.08),pawn)
    ball('Shoulder'+side,(0,0,0),(.20,.22,.20),team,arm)
    cube('Forearm'+side,(0,-.015,-.23),(.23,.27,.34),ivory,arm,.07)
    ball('Hand'+side,(0,-.025,-.44),(.14,.14,.15),ink,arm)
head=empty('Head',(0,0,1.43),pawn)
ball('Helmet',(0,0,0),(.39,.34,.36),team,head)
cube('Visor',(0,-.292,-.02),(.59,.16,.23),ink,head,.08)
for x in [-.14,.14]:cube('Eye',(x,-.38,.005),(.13,.035,.065),glow,head,.016)
cube('Crest',(0,.04,.31),(.10,.36,.15),gold,head,.045)
ball('EarL',(-.37,0,0),(.06,.1,.11),gold,head)
ball('EarR',(.37,0,0),(.06,.1,.11),gold,head)
export(pawn,'Knight')

def sword(name,length,width):
    r=empty(name)
    cylinder('Grip',(0,0,.16),.065,.32,ink,r)
    ball('Pommel',(0,0,0),(.09,.09,.09),gold,r)
    cube('Guard',(0,0,.34),(.48,.15,.09),gold,r,.03)
    # Symmetric pointed bevelled blade.
    verts=[(-width/2,0,.39),(width/2,0,.39),(width/2,0,length-.18),(0,0,length),(-width/2,0,length-.18),
           (0,-.055,.42),(0,-.055,length-.22),(0,.055,.42),(0,.055,length-.22)]
    faces=[(0,1,5),(0,5,6,4),(1,2,6,5),(4,6,3),(2,3,6),(1,0,7),(0,4,8,7),(1,7,8,2),(4,3,8),(2,8,3)]
    mesh=bpy.data.meshes.new('Blade'); mesh.from_pydata(verts,[],faces); mesh.update()
    o=bpy.data.objects.new('Blade',mesh);bpy.context.collection.objects.link(o);o.parent=r;mesh.materials.append(steel)
    export(r,name)
    return r

sword('Sword',1.55,.23)
sword('Dagger',.95,.20)
hammer=empty('Hammer')
cylinder('Handle',(0,0,.5),.065,1.0,ink,hammer)
for z in [.12,.22,.32]:cylinder('GripRing',(0,0,z),.08,.035,gold,hammer)
cube('HammerHead',(0,0,1.03),(.79,.40,.44),steel,hammer,.085)
cube('HammerCore',(0,0,1.03),(.19,.43,.48),gold,hammer,.025)
for x in [-.4,.4]:cube('HammerCap',(x,0,1.03),(.09,.42,.46),team,hammer,.03)
export(hammer,'Hammer')
blaster=empty('Blaster')
cube('Handle',(0,.03,.15),(.15,.20,.34),ink,blaster,.035)
cube('Receiver',(0,-.04,.39),(.26,.55,.23),ivory,blaster,.05)
cube('EnergyCell',(0,.08,.52),(.18,.21,.07),glow,blaster,.018)
barrel=cylinder('Barrel',(0,-.39,.4),.105,.28,ink,blaster);barrel.rotation_euler.x=math.pi/2
muzzle=cylinder('Muzzle',(0,-.535,.4),.077,.015,glow,blaster);muzzle.rotation_euler.x=math.pi/2
export(blaster,'Blaster')

tile=empty('Tile')
cube('TileMesh',(0,0,0),(1,1,.13),ivory,tile,.045)
export(tile,'Tile')

# Keep editable source with all models separated for easy inspection.
for i,r in enumerate([o for o in bpy.data.objects if o.parent is None]):r.location.x=i*2.1
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(ROOT,'ArtSource','LudoCombat.blend'))

# Original, non-musical effects: impact, hop, roll and blaster noise.
audio=os.path.join(ROOT,'Assets','Resources','Audio'); os.makedirs(audio,exist_ok=True)
random.seed(17)
for name,duration in [('Hop',.12),('Roll',.45),('Impact',.35),('Blaster',.28),('Home',.35)]:
    sr=22050; samples=[]
    for i in range(int(duration*sr)):
        t=i/sr; u=t/duration; noise=random.uniform(-1,1)
        if name=='Hop': sample=math.sin(2*math.pi*(520*t-900*t*t))*math.exp(-30*t)*.23
        elif name=='Roll': sample=noise*max(0,math.sin(2*math.pi*25*t))**12*(1-u)*.35
        elif name=='Impact':sample=(noise*.5+math.sin(2*math.pi*85*t)*.5)*math.exp(-14*t)*.7
        elif name=='Blaster':sample=(math.sin(2*math.pi*(1100*t-1600*t*t))*.65+noise*.2)*math.exp(-17*t)*.4
        else: sample=noise*math.sin(math.pi*u)**2*math.exp(-4*u)*.4
        samples.append(struct.pack('<h',int(max(-1,min(1,sample))*32767)))
    with wave.open(os.path.join(audio,name+'.wav'),'wb') as f:
        f.setparams((1,2,sr,0,'NONE','not compressed')); f.writeframes(b''.join(samples))
print('Created original FBX models, editable Blender source, and five sound effects.')
