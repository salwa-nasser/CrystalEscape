using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public static partial class CrystalEscapeBuilder
{
    private static Mesh jewel, spire, rock, robe, crown;
    private static Material basalt, quartz, amethyst, bark, moss, leaves, fern, timber, ruin, brass,
        lava, heat, amber, ice, shadow, pearl, blush, mist, lilac, raft, tile;
    private static readonly Vector3 Up = Vector3.up;
    private static Color Hex(string code)
    {
        ColorUtility.TryParseHtmlString("#" + code, out Color c);
        return c;
    }
    private static Vector3 At(AdventureMap.Spot p) => new Vector3(p.x,p.y,p.z);
    private static Material Paint(string name, string rgb, float glow=0)
    {
        Color c = Hex(rgb);
        return MakeMaterial(name,c,0.07f,0.35f,glow>0 ? (Color?)c : null,glow);
    }

    private static void CreateArt()
    {
        // Consecutive pairs specify radius and height. Split vertices keep crisp facets.
        jewel = Facets("CutGem",6, 0,-1, 1,0.19f, 0.62f,0.64f, 0,1);
        spire = Facets("Spire",6, 0,0, 1,0, 0.85f,0.76f, 0,1);
        rock = Facets("Outcrop",7, 0,0, 1,0, 0.77f,0.78f, 0.35f,1, 0,1);
        robe = Facets("Mantle",16, 0,-0.5f, 1,-0.6f, 0.76f,0.2f, 0.63f,0.52f, 0,0.6f);
        crown = Facets("Canopy",8, 0,-1, 0.95f,-0.27f, 1,0.16f, 0.62f,0.72f, 0,1);
        basalt=Paint("Basalt","352C56"); quartz=Paint("Quartz","447DE2",0.48f);
        amethyst=Paint("Amethyst","9854D7",0.48f); bark=Paint("Trunk","583836");
        moss=Paint("Moss","439965"); leaves=Paint("Jade","187760"); fern=Paint("Fern","83CA65");
        timber=Paint("Ironwood","AF7047"); ruin=Paint("Obsidian","51445B");
        brass=Paint("TempleGold","DD934A"); heat=Paint("Flame","FF491B",1.3f);
        amber=Paint("Amber","FFB324",1.1f); ice=Paint("Safe","35F8E8",0.7f);
        shadow=Paint("Ink","1E163A"); pearl=Paint("MoonSilk","A6E5FF",0.6f);
        blush=Paint("Pursuit","FF418A",1.0f); mist=Paint("Retreat","60749E",0.28f);
        lilac=Paint("Lantern","BD94FF",0.9f);
        raft=Paint("Ferry","097E89"); tile=Paint("Fragile","C68A34");
        lava=Paint("Magma","D52E18",0.68f);
    }

    private static Mesh Facets(string name, int count, params float[] rings)
    {
        string path = PrefabsFolder + "/" + name + ".asset";
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool create = mesh == null;
        if (create) mesh = new Mesh { name=name };
        else mesh.Clear();
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        Vector3 Point(int r,int i)
        {
            float a = i * 2 * Mathf.PI / count + r * 0.085f;
            return new Vector3(Mathf.Cos(a)*rings[r],rings[r+1],Mathf.Sin(a)*rings[r]);
        }
        void Face(Vector3 a,Vector3 b,Vector3 c)
        {
            int k=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            triangles.Add(k); triangles.Add(k+1); triangles.Add(k+2);
        }
        for (int r=0;r<rings.Length-2;r+=2)
        for (int i=0;i<count;i++)
        {
            var a=Point(r,i); var b=Point(r+2,i); var c=Point(r+2,i+1); var d=Point(r,i+1);
            if (rings[r+2]>0) Face(a,b,c);
            if (rings[r]>0) Face(a,c,d);
        }
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles,0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        if (create) AssetDatabase.CreateAsset(mesh,path);
        else EditorUtility.SetDirty(mesh);
        return mesh;
    }

    private static Transform Shape(Mesh mesh,string name,Vector3 pos,Vector3 size,Material mat,Transform parent)
    {
        Transform t = new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer)).transform;
        t.SetParent(parent,false);
        t.localPosition=pos;
        t.localScale=size;
        t.GetComponent<MeshFilter>().sharedMesh=mesh;
        t.GetComponent<Renderer>().sharedMaterial=mat;
        return t;
    }

    private static Transform Piece(Transform parent,Material mat,Vector3 position,Vector3 scale,string name="Trim",
        PrimitiveType kind=PrimitiveType.Cube) =>
        MakePrimitive(kind,name,position,scale,mat,parent,false).transform;

    private static Transform Group(Transform parent,string name,Vector3 pos)
    {
        Transform t = MakeGroup(name);
        t.SetParent(parent,false);
        t.localPosition=pos;
        return t;
    }

    private static void MenuDiorama(Transform holder)
    {
        holder.position = new Vector3(2.65f,0,0);
        Shape(jewel,"Gem",Vector3.zero,new Vector3(1.05f,1.76f,1.05f),crystalMats[0],holder);
        for (int i=0;i<7;i++)
        {
            float a=i*2*Mathf.PI/7;
            var p=new Vector3(1.65f*Mathf.Cos(a),Mathf.Sin(a)*0.58f,1.65f*Mathf.Sin(a));
            Shape(jewel,"Satellite",p,new Vector3(0.13f,0.29f,0.13f),i%2==0?amethyst:pearl,holder);
        }
        var sky=MakeGroup("Crystal vault");
        var rng=new System.Random(5);
        for(int i=0;i<95;i++)
        {
            Vector3 p = new Vector3(rng.Next(-120,120)/10f,rng.Next(-66,66)/10f,rng.Next(3,8));
            Shape(jewel,"Starlight",p,new Vector3(0.021f,0.047f,0.021f),i%2==0?quartz:lilac,sky);
        }
        for(int i=-10;i<=10;i++)
        {
            float h=rng.Next(2,6);
            Shape(rock,"Geode",new Vector3(i,-8,5),new Vector3(2,h,2),basalt,sky);
            Shape(spire,"Spires",new Vector3(i,-7,4),new Vector3(0.5f,h,0.5f),
                i%2==0?quartz:amethyst,sky).localRotation=Quaternion.Euler(0,0,rng.Next(-25,25));
        }
    }

    private static GameObject CreateGuardianPrefab()
    {
        GameObject root = new GameObject("Guardian");
        var ghost = root.AddComponent<GhostGuardian>();
        var body = Group(root.transform,"Spirit",Up);
        ghost.cloak=body;
        ghost.calm=pearl; ghost.alert=blush; ghost.returning=mist;
        var cloth = new List<Renderer>();
        cloth.Add(Shape(robe,"Cloak",Vector3.zero,new Vector3(0.68f,1,0.68f),pearl,body).GetComponent<Renderer>());
        cloth.Add(Piece(body,pearl,Up*0.31f,Vector3.one*1.04f,"Hood",PrimitiveType.Sphere).GetComponent<Renderer>());
        Piece(body,shadow,new Vector3(0,0.31f,0.38f),new Vector3(0.8f,0.62f,0.36f),"Mask",PrimitiveType.Sphere);
        foreach (int side in new[]{-1,1})
        {
            Piece(body,ice,new Vector3(0.15f*side,0.32f,0.55f),new Vector3(0.09f,0.21f,0.07f),"Eye",PrimitiveType.Sphere);
            cloth.Add(Shape(jewel,"Hand",new Vector3(0.64f*side,0,0.19f),new Vector3(0.15f,0.26f,0.16f),pearl,body).GetComponent<Renderer>());
        }
        for(int i=0;i<8;i++)
        {
            float a=i*Mathf.PI*0.25f;
            cloth.Add(Shape(jewel,"Hem",new Vector3(0.44f*Mathf.Cos(a),-0.51f,0.44f*Mathf.Sin(a)),
                new Vector3(0.23f,0.29f,0.23f),pearl,body).GetComponent<Renderer>());
        }
        ghost.fabric=cloth.ToArray();
        return SavePrefab(root,"Guardian");
    }

    private static void Scenery(Transform env)
    {
        var rng=new System.Random(501+world);
        float length=map.portal.z+16;
        Vector3 pool=new Vector3(0,world==2?-1.5f:-4.2f,length/2-7);
        Piece(env,world==2?lava:world==1?leaves:basalt,pool,new Vector3(85,0.3f,length+24),"Depths");
        if(world==2)
        {
            for(int i=0;i<110;i++)
            {
                var vein=Piece(env,i%3==0?amber:heat,new Vector3(rng.Next(-16,17),-1.337f,rng.Next(0,(int)length)),
                    new Vector3(0.12f,0.025f,rng.Next(2,10)),"Lava stream");
                vein.localRotation=Quaternion.Euler(0,rng.Next(-30,30),0);
            }
        }
        for(int side=-1;side<=1;side+=2)
        for(int z=-6;z<length;z+=world==0?4:7)
        {
            float x=side*rng.Next(world==1?14:12,world==1?17:15);
            Vector3 origin = new Vector3(x,-4.6f,z);
            var ridge=Group(env,"Ridge",origin);
            float h=rng.Next(9,17);
            if(world==0)
            {
                Shape(rock,"Cave wall",Vector3.zero,new Vector3(5,h,5),basalt,ridge);
                Shape(spire,"Overhang",new Vector3(-side*4,18,0),new Vector3(3.2f,h*0.57f,3.2f),basalt,ridge)
                    .localRotation=Quaternion.Euler(180,0,0);
                for (int j=0;j<4;j++)
                {
                    Shape(spire,"Geode",new Vector3(-side*4,3.6f,j-2),new Vector3(0.68f,rng.Next(3,9),0.7f),
                        j%2==0?quartz:amethyst,ridge).localRotation=Quaternion.Euler(0,0,side*rng.Next(4,28));
                }
                if(z%8==2) MakeLight("Refraction",LightType.Point,side<0?Hex("A458FF"):Hex("31CDFF"),4,10,
                    new Vector3(-side*6,7,0),ridge);
            }
            else if(world==1)
            {
                Shape(rock,"Green bank",Vector3.zero,new Vector3(4.4f,6,5),moss,ridge);
                Shape(spire,"Ancient cedar",Vector3.zero,new Vector3(1.8f,h+5,1.8f),bark,ridge);
                for(int j=0;j<4;j++)
                {
                    var p=new Vector3(side*(j-2)*2,h+j*0.8f,(j%2)*3);
                    Shape(crown,"Bough",p,new Vector3(5,3.6f,4.7f),j%2==0?leaves:fern,ridge);
                    Piece(ridge,leaves,p-Up*3,new Vector3(0.09f,7,0.09f),"Vine");
                    Shape(jewel,"Firefly",p-Up*6.6f,new Vector3(0.1f,0.16f,0.1f),ice,ridge);
                    var sprout=Shape(jewel,"Fern",new Vector3(-side*3,4,j-2),new Vector3(0.5f,2,0.4f),j%2==0?fern:leaves,ridge);
                    sprout.localRotation=Quaternion.Euler(j*20,0,side*30);
                }
            }
            else
            {
                Shape(rock,"Volcano",Vector3.zero,new Vector3(5,h*0.65f,5),basalt,ridge);
                Shape(spire,"Peak",new Vector3(side*6,0,2),new Vector3(7,h*1.5f,7),ruin,ridge);
                if((z+6)%14==0)
                {
                    float pier=side*9.2f;
                    Piece(env,ruin,new Vector3(pier,4,z),new Vector3(1.7f,12,1.7f),"Temple pier");
                    for(int j=0;j<3;j++)
                        Piece(env,j==1?heat:brass,new Vector3(pier,8+j*0.5f,z),new Vector3(2.2f,0.23f,2.2f),"Inlay");
                    if(side==1) Piece(env,ruin,new Vector3(0,10,z),new Vector3(21,1.1f,2),"Lintel");
                    MakeLight("Brazier",LightType.Point,Hex("FF592A"),4,11,new Vector3(pier,3,z));
                    Shape(jewel,"Seal",new Vector3(pier-side*0.92f,3.4f,z),new Vector3(0.15f,1.3f,0.57f),heat,env);
                }
            }
        }
        if(world==0)
        {
            Piece(env,basalt,new Vector3(0,13,20),new Vector3(32,2,58),"Vault");
            Piece(env,wallMat,new Vector3(0,4,43),new Vector3(30,18,1),"Far wall");
            for(int i=-1;i<=1;i+=2)
                for(int j=0;j<3;j++) Shape(rock,"Outcrop",new Vector3(i*9.4f,-1,5+j*11),new Vector3(2.1f,3,2),basalt,env);
        }
        if(world==0 || world==1)
        {
            // Avoid walking through the non-colliding scenery on broad banks.
            for(int side=-1;side<=1;side+=2)
            {
                var edge=Group(env,"Boundary",new Vector3(side*(world==0?8.5f:10),2,length/2-7));
                edge.gameObject.AddComponent<BoxCollider>().size=new Vector3(1,8,length+12);
            }
        }
        var gate=Group(env,"Sanctuary",At(map.portal));
        for(int side=-1;side<=1;side+=2)
        {
            var mat=world==0?pillarMat:world==1?bark:ruin;
            Piece(gate,mat,new Vector3(side*3.1f,2.7f,0),new Vector3(0.95f,5.4f,1),"Arch");
            for(int j=0;j<3;j++)
                Piece(gate,world==2?brass:ice,new Vector3(side*3.1f,4.3f+j*0.29f,0),new Vector3(1.18f,0.11f,1.2f),"Band");
            Shape(spire,"Finial",new Vector3(side*3.1f,5.4f,0),new Vector3(0.68f,2,0.68f),world==2?amber:quartz,gate);
        }
        Piece(gate,world==2?ruin:world==1?bark:pillarMat,Up*5.5f,new Vector3(8,0.65f,1),"Crown");
        for(int i=-2;i<=2;i++)
            Shape(jewel,"Crest",new Vector3(i*0.78f,5.9f,-0.57f),new Vector3(0.31f,1.45f-0.38f*Mathf.Abs(i),0.24f),crystalMats[i+2],gate);
    }
}
