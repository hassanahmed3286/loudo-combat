using System.Collections.Generic;
using LudoCombat.Core;
using UnityEngine;

namespace LudoCombat
{
    public sealed class BoardView : MonoBehaviour
    {
        public static readonly Color[] TeamColors = {
            Hex("E85563"), Hex("45C69B"), Hex("F3C45C"), Hex("59A9F4")
        };
        public static readonly string[] TeamNames = { "CRIMSON", "JADE", "AMBER", "AZURE" };
        public const float Cell = .66f;
        public readonly List<PawnView> Pawns = new List<PawnView>();
        public Transform World;
        private readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        private static readonly Vector2Int[] Track = {
            V(1,6),V(2,6),V(3,6),V(4,6),V(5,6),V(6,5),V(6,4),V(6,3),V(6,2),V(6,1),V(6,0),V(7,0),V(8,0),
            V(8,1),V(8,2),V(8,3),V(8,4),V(8,5),V(9,6),V(10,6),V(11,6),V(12,6),V(13,6),V(14,6),V(14,7),V(14,8),
            V(13,8),V(12,8),V(11,8),V(10,8),V(9,8),V(8,9),V(8,10),V(8,11),V(8,12),V(8,13),V(8,14),V(7,14),V(6,14),
            V(6,13),V(6,12),V(6,11),V(6,10),V(6,9),V(5,8),V(4,8),V(3,8),V(2,8),V(1,8),V(0,8),V(0,7),V(0,6)
        };
        private static Vector2Int V(int x, int y) { return new Vector2Int(x,y); }
        public static Color Hex(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out Color c); return c; }

        public Material Mat(string name, Color color, float metallic = .1f)
        {
            if (materials.TryGetValue(name, out var existing)) return existing;
            var material = new Material(Shader.Find("Standard")) { name = name, color = color };
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Glossiness", .38f);
            materials[name] = material;
            return material;
        }

        public void Create(LudoRules rules)
        {
            World = new GameObject("Handcrafted Ludo board").transform;
            World.SetParent(transform);
            var dark = Mat("Board / midnight", Hex("17283C"));
            var gold = Mat("Board / champagne", Hex("CEAA68"), .65f);
            var cream = Mat("Board / ceramic", Hex("DCE5E8"));
            Shape(PrimitiveType.Cube,"Floating table",new Vector3(0,-.42f,0),new Vector3(10.7f,.50f,10.7f),dark,World);
            Shape(PrimitiveType.Cube,"Brass edge",new Vector3(0,-.15f,0),new Vector3(10.55f,.08f,10.55f),gold,World);
            Shape(PrimitiveType.Cube,"Inlay",new Vector3(0,-.06f,0),new Vector3(10.4f,.12f,10.4f),dark,World);
            for (int p=0; p<4; p++)
            {
                int col = p == 0 || p == 3 ? 0 : 9;
                int row = p < 2 ? 0 : 9;
                Vector3 center = Grid(col+2.5f,row+2.5f);
                var team = Mat("Team"+p,TeamColors[p],.23f);
                Shape(PrimitiveType.Cube,TeamNames[p]+" courtyard",center + Vector3.up * .015f,new Vector3(3.87f,.12f,3.87f),team,World);
                Shape(PrimitiveType.Cube,"Courtyard inset",center+Vector3.up*.09f,new Vector3(3.39f,.08f,3.39f),dark,World);
                for (int i=0;i<4;i++)
                {
                    Vector3 position = BasePosition(p,i);
                    Shape(PrimitiveType.Cylinder,"Launch pad",position-Vector3.up*.07f,new Vector3(.92f,.045f,.92f),team,World);
                    Shape(PrimitiveType.Cylinder,"Pad center",position-Vector3.up*.015f,new Vector3(.75f,.015f,.75f),dark,World);
                }
            }
            for (int i=0;i<52;i++)
            {
                var grid=Track[i];
                Material mat = i%13==0 ? Mat("Team"+(i/13),TeamColors[i/13],.23f) : cream;
                Tile("Track "+i,Grid(grid.x,grid.y),mat);
                if (LudoRules.IsSafe(i)) Star(Grid(grid.x,grid.y)+Vector3.up*.13f,.17f,i%13==0?dark:gold,World);
                else if(i%13==12) FloorLabel("›",Grid(grid.x,grid.y)+Vector3.up*.13f,.09f,Hex("516577"),World);
            }
            for(int p=0;p<4;p++)
                for(int step=51;step<=56;step++)
                {
                    Vector3 pos=Position(p,0,step);
                    Tile("Home lane "+p+" / "+step,pos-Vector3.up*.14f,Mat("Team"+p,TeamColors[p],.23f));
                    if(step<56) Shape(PrimitiveType.Cylinder,"Home dot",pos-Vector3.up*.002f,new Vector3(.065f,.009f,.065f),gold,World);
                }
            Shape(PrimitiveType.Cylinder,"Victory medallion",new Vector3(0,.12f,0),new Vector3(1.0f,.10f,1.0f),gold,World);
            Star(new Vector3(0,.225f,0),.33f,dark,World);
            foreach(var pawn in rules.Pawns) Pawns.Add(CreatePawn(pawn));
        }

        private void Tile(string name, Vector3 position, Material material)
        {
            var prefab=Resources.Load<GameObject>("Models/Tile");
            if(prefab)
            {
                var obj=new GameObject(name);obj.transform.SetParent(World,false);
                obj.transform.localPosition=position+Vector3.up*.07f;
                obj.transform.localScale=new Vector3(Cell*.94f,.9f,Cell*.94f);
                Instantiate(prefab,obj.transform,false);
                foreach(var r in obj.GetComponentsInChildren<Renderer>())r.sharedMaterial=material;
            }
            else Shape(PrimitiveType.Cube,name,position+Vector3.up*.07f,new Vector3(Cell*.94f,.1f,Cell*.94f),material,World);
        }

        public static Vector3 Grid(float col,float row) { return new Vector3((col-7)*Cell,0,(7-row)*Cell); }
        public static Vector3 BasePosition(int player,int index)
        {
            int col=player==0||player==3?0:9;
            int row=player<2?0:9;
            return Grid(col+1.35f+(index%2)*2.3f,row+1.35f+(index/2)*2.3f)+Vector3.up*.24f;
        }
        public static Vector3 Position(int player,int index,int progress)
        {
            if(progress<0)return BasePosition(player,index);
            if(progress<=50){var g=Track[(player*13+progress)%52];return Grid(g.x,g.y)+Vector3.up*.14f;}
            int h=progress-50;
            if(player==0)return Grid(h,7)+Vector3.up*.14f;
            if(player==1)return Grid(7,h)+Vector3.up*.14f;
            if(player==2)return Grid(14-h,7)+Vector3.up*.14f;
            return Grid(7,14-h)+Vector3.up*.14f;
        }

        public PawnView CreatePawn(Pawn pawn)
        {
            var root=new GameObject(TeamNames[pawn.Player]+" pawn "+(pawn.Index+1));
            root.transform.SetParent(World);
            var view=root.AddComponent<PawnView>();view.Pawn=pawn;
            var prefab=Resources.Load<GameObject>("Models/Knight");
            view.Model=new GameObject("Knight visual").transform;view.Model.SetParent(root.transform,false);
            Instantiate(prefab,view.Model,false);
            view.Model.localPosition=Vector3.zero;view.Model.localRotation=Quaternion.identity;
            view.BaseScale=Vector3.one*.42f;view.Model.localScale=view.BaseScale;
            Recolor(view.Model.gameObject,pawn.Player);
            foreach(var t in view.Model.GetComponentsInChildren<Transform>())
            {
                if(t.name=="ArmR")view.RightArm=t;
                if(t.name=="ArmL")view.LeftArm=t;
                if(t.name=="Head")view.Head=t;
            }
            var collider=root.AddComponent<BoxCollider>(); collider.center=new Vector3(0,.4f,0);collider.size=new Vector3(.58f,.9f,.58f);
            view.Highlight=Shape(PrimitiveType.Cylinder,"Legal move halo",new Vector3(0,.012f,0),new Vector3(.6f,.018f,.6f),Mat("Selection",Hex("FFF0AF")),root.transform).transform;
            view.Highlight.gameObject.SetActive(false);
            root.transform.position=Position(pawn.Player,pawn.Index,pawn.Progress);
            return view;
        }

        public void Recolor(GameObject model,int player)
        {
            foreach(var renderer in model.GetComponentsInChildren<Renderer>())
            {
                var mats=renderer.sharedMaterials;
                for(int i=0;i<mats.Length;i++)
                {
                    string name=mats[i] ? mats[i].name : "Porcelain";
                    if(name.StartsWith("Team"))mats[i]=Mat("Team"+player,TeamColors[player],.25f);
                    else if(name.StartsWith("Brass"))mats[i]=Mat("Brass",Hex("E8BE71"),.65f);
                    else if(name.StartsWith("Obsidian")||name.StartsWith("Rubber"))mats[i]=Mat("Obsidian",Hex("192638"),.35f);
                    else if(name.StartsWith("Steel"))mats[i]=Mat("Steel",Hex("A9D2DD"),.6f);
                    else if(name.StartsWith("Energy"))mats[i]=Mat("Energy",Hex("95FAFF"),.15f);
                    else mats[i]=Mat("Porcelain",Hex("E5EADE"),.2f);
                }
                renderer.sharedMaterials=mats;
            }
        }

        public void Refresh(LudoRules rules,bool selectable)
        {
            var occupied=new Dictionary<string,List<PawnView>>();
            foreach(var view in Pawns)
            {
                view.Highlight.gameObject.SetActive(selectable&&rules.CanMove(view.Pawn));
                Vector3 pos=Position(view.Pawn.Player,view.Pawn.Index,view.Pawn.Progress);
                string key=pos.ToString("F3");
                if(!occupied.ContainsKey(key))occupied[key]=new List<PawnView>();
                occupied[key].Add(view);
            }
            foreach(var group in occupied.Values)
                for(int i=0;i<group.Count;i++)
                {
                    var view=group[i];Vector3 pos=Position(view.Pawn.Player,view.Pawn.Index,view.Pawn.Progress);
                    if(group.Count>1)
                    {
                        float angle=i*Mathf.PI*2/group.Count;
                        pos+=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*.16f;
                    }
                    view.transform.position=pos;
                    view.Model.localScale=view.BaseScale*(group.Count>1?.65f:1f);
                    view.Model.localRotation=Quaternion.identity;view.Pose(0);
                }
        }

        public PawnView Find(Pawn pawn) { return Pawns.Find(v=>v.Pawn==pawn); }

        public static GameObject Shape(PrimitiveType type,string name,Vector3 position,Vector3 scale,Material material,Transform parent)
        {
            var obj=GameObject.CreatePrimitive(type);obj.name=name;obj.transform.SetParent(parent,false);
            obj.transform.localPosition=position;obj.transform.localScale=scale;
            obj.GetComponent<Renderer>().sharedMaterial=material;
            var collider=obj.GetComponent<Collider>(); if(collider)Destroy(collider);
            return obj;
        }

        public static void Star(Vector3 position,float radius,Material material,Transform parent)
        {
            var obj=new GameObject("Protected star");obj.transform.SetParent(parent,false);obj.transform.localPosition=position;
            var vertices=new Vector3[11];var triangles=new int[30];
            for(int i=0;i<10;i++)
            {
                float angle=i*Mathf.PI/5;float r=i%2==0?radius:radius*.43f;
                vertices[i+1]=new Vector3(Mathf.Sin(angle)*r,0,Mathf.Cos(angle)*r);
                triangles[i*3]=0;triangles[i*3+1]=i+1;triangles[i*3+2]=(i+1)%10+1;
            }
            var mesh=new Mesh();mesh.vertices=vertices;mesh.triangles=triangles;mesh.RecalculateNormals();
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=material;
        }

        private void FloorLabel(string label,Vector3 position,float size,Color color,Transform parent)
        {
            var obj=new GameObject("Board mark");obj.transform.SetParent(parent,false);obj.transform.localPosition=position;
            obj.transform.localRotation=Quaternion.Euler(90,0,0);
            var text=obj.AddComponent<TextMesh>();text.text=label;text.fontSize=48;text.characterSize=size;text.anchor=TextAnchor.MiddleCenter;text.color=color;
        }
    }
}
