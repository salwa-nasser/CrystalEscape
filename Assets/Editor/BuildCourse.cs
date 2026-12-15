using UnityEditor;
using UnityEngine;

public static partial class CrystalEscapeBuilder
{
    private static void BuildEnvironment()
    {
        Transform env = MakeGroup("Environment");
        Scenery(env);
        foreach (var deck in map.decks) BuildDeck(deck,env);
        if (world == 1) ForestFork(env);
        var guide = Group(env,"Landing guide",Vector3.zero).gameObject.AddComponent<LandingGuide>();
        guide.player=hero;
        guide.ring=Group(guide.transform,"Ring",Vector3.zero).gameObject;
        for(int i=0;i<12;i++)
        {
            float angle=i*30f;
            Quaternion rotation=Quaternion.Euler(0,angle,0);
            Piece(guide.ring.transform,pearl,rotation*Vector3.forward*0.39f,new Vector3(0.17f,0.02f,0.05f),"Tick").localRotation=rotation;
        }
        guide.ring.SetActive(false);
        int checkpoint=0;
        foreach (var m in map.markers)
        {
            var t=Group(env,m.save?"Checkpoint":"Lesson",At(m.feet));
            var marker=t.gameObject.AddComponent<TrailMarker>();
            marker.player=hero;
            marker.number=m.save?++checkpoint:0;
            marker.hint=m.hint;
            marker.size=new Vector2(m.width,m.depth);
            if(!m.save) continue;
            marker.beacons=new Renderer[2];
            for(int i=-1;i<=1;i+=2)
            {
                Piece(t,lilac,new Vector3(0,0.015f,i*0.19f),new Vector3(m.width,0.03f,0.055f),"Checkpoint line");
                float x=i*(m.width*0.5f-0.22f);
                Piece(t,shadow,new Vector3(x,0.38f,0),new Vector3(0.18f,0.76f,0.18f),"Post");
                var lamp=Shape(jewel,"Beacon",new Vector3(x,1,0),new Vector3(0.19f,0.4f,0.19f),lilac,t);
                marker.beacons[i<0?0:1]=lamp.GetComponent<Renderer>();
                marker.lit=ice;
            }
        }
        foreach(var trap in map.traps) BuildTrap(trap,env);

        var go=(GameObject)PrefabUtility.InstantiatePrefab(guardianPrefab);
        var ghost=go.GetComponent<GhostGuardian>();
        ghost.player=hero;
        ghost.route=System.Array.ConvertAll(map.route,At);
        go.transform.position=ghost.route[0];
        ghost.minXZ=new Vector2(map.left,map.near);
        ghost.maxXZ=new Vector2(map.right,map.far);
        ghost.prediction=map.prediction;
        ghost.brain=new PatrolBrain { speed=map.speed, sprint=map.sprint, detection=map.radius, duration=map.chase };
        PrefabUtility.RecordPrefabInstancePropertyModifications(ghost);
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
    }

    // Two approaches to the guardian. Both paths meet before its first patrol point.
    private static void ForestFork(Transform env)
    {
        var fork=Group(env,"Split boardwalk",new Vector3(2,0.55f,60.5f));
        Shape(rock,"Stump",Vector3.zero,new Vector3(1.05f,1.3f,1.05f),bark,fork);
        var trunk=fork.gameObject.AddComponent<BoxCollider>();
        trunk.center=Up*0.62f;
        trunk.size=new Vector3(1.78f,1.24f,1.78f);
        for(int side=-1;side<=1;side+=2)
        {
            var path=Group(fork,"Branch",Vector3.zero);
            for(int j=0;j<=10;j++)
            {
                float t=j/10f;
                float bend=Mathf.Sin(t*Mathf.PI);
                float x=side*3.1f*bend;
                Piece(path,timber,new Vector3(x,0.036f,10*t-4.1f),new Vector3(2.45f,0.024f,0.94f),"Plank");
            }
        }
        Shape(crown,"Moss cap",Up*1.18f,new Vector3(0.58f,0.22f,0.58f),fern,fork);
    }

    private static void BuildDeck(AdventureMap.Deck d,Transform env)
    {
        bool moving=d.travel>0, fragile=d.crumble>0;
        float len=d.end-d.start;
        float thickness=moving||fragile?0.34f:1.55f;
        var pos=new Vector3(d.x,d.top,(d.start+d.end)/2);
        var root=Group(env,moving?"Ferry":fragile?"Fragile":d.net?"Recovery moss":"Trail",pos);
        var size=new Vector3(d.width,thickness,len);
        var box=root.gameObject.AddComponent<BoxCollider>();
        box.size=size;
        box.center=Vector3.down*(thickness/2);
        var material=moving?raft:fragile?tile:world==0?(d.top>0?platformMat:floorMat):
            world==1?moss:ruin;
        var deck=Piece(root,material,box.center,size,"Deck");
        var trim=Group(root,"Inlays",Vector3.zero);
        if(moving || fragile)
        {
            RidePlatform ride=root.gameObject.AddComponent<RidePlatform>();
            ride.deck=deck.GetComponent<Renderer>();
            ride.trim=trim;
            ride.warning=heat;
            ride.collapseAfter=d.crumble;
            ride.travel=new Vector3(d.shift,0,d.travel);
            ride.period=d.period;
            for(int i=-1;i<=1;i+=2)
            {
                var slash=Piece(trim,moving?ice:amber,new Vector3(i*0.36f,0.019f,0),new Vector3(0.13f,0.038f,1.3f),"Mark");
                slash.localRotation=Quaternion.Euler(0,moving?-i*36:i*53,0);
            }
            if(moving)
            {
                for(int i=1;i<=6;i++)
                {
                    Vector3 p=pos+ride.travel*(i/6f)-Up*0.32f;
                    Shape(jewel,"Ferry path",p,Vector3.one*0.095f,ice,env);
                }
            }
        }
        for(int i=-1;i<=1;i+=2)
        {
            Material edge=moving?ice:fragile?amber:world==0?quartz:world==1?timber:brass;
            Piece(trim,edge,new Vector3(i*(d.width/2-0.11f),0,0),new Vector3(0.16f,0.055f,len),"Rim");
            if(moving||fragile||world==2)
                Piece(trim,edge,new Vector3(0,0,i*(len/2-0.08f)),new Vector3(d.width,0.034f,0.13f),"Sill");
        }
        if(world==1 && !d.net && !moving && !fragile)
        {
            int planks=Mathf.CeilToInt(len/0.8f);
            for (int j=0;j<planks;j++)
                Piece(trim,timber,new Vector3(0,0,(j+0.5f)*len/planks-len/2),new Vector3(3.2f,0.048f,len/planks-0.055f),"Boardwalk");
            for(int side=-1;side<=1;side+=2)
            {
                var bank=new Vector3(side*(d.width/2-0.35f),-4.1f,0);
                Shape(rock,"Roots",bank,new Vector3(1.8f,4.1f,len*0.57f),bark,trim);
                for(int j=0;j<5;j++)
                    Shape(jewel,"Reed",new Vector3(bank.x,0.28f,j*0.46f-1),new Vector3(0.15f,0.56f,0.14f),
                        j%2==0?fern:leaves,trim).localRotation=Quaternion.Euler(j*18,0,side*27);
            }
        }
        if (world==2 && !moving && !fragile)
        {
            for(float z=1;z<len;z+=2)
                Piece(trim,basalt,new Vector3(0,0,z-len/2),new Vector3(d.width-0.4f,0.016f,0.045f),"Joint");
        }
    }

    private static void BuildTrap(AdventureMap.Trap t,Transform env)
    {
        bool sweeps=t.period>0;
        Transform root=Group(env,sweeps?"Ember crossing":"Vent",At(t.feet));
        var trap=root.gameObject.AddComponent<TempleTrap>();
        trap.player=hero;
        trap.width=t.width;
        trap.period=t.period;
        trap.safeSeconds=t.safe;
        trap.offset=t.phase;
        trap.effect=Group(root,"Hazard",Vector3.zero);
        if (sweeps)
        {
            Piece(root,amber,Up*0.028f,new Vector3(t.width,0.04f,0.09f),"Track");
            Piece(trap.effect,heat,Vector3.zero,Vector3.one*1.22f,"Core",PrimitiveType.Sphere);
            for(int i=0;i<3;i++)
                Shape(jewel,"Corona",Vector3.zero,new Vector3(0.35f,0.92f,0.35f),amber,trap.effect)
                    .localRotation=Quaternion.Euler(0,0,60*i);
        }
        else
        {
            trap.cool=ice; trap.warn=amber; trap.hot=heat;
            trap.grate=Piece(root,ice,Up*0.035f,new Vector3(t.width,0.07f,1.8f),"Vent").GetComponent<Renderer>();
            for(float x=-t.width/2+0.2f;x<t.width/2;x+=0.48f)
            {
                Piece(root,shadow,new Vector3(x,0.08f,0),new Vector3(0.12f,0.04f,1.5f),"Grate");
                Shape(spire,"Fire",new Vector3(x,0,0),new Vector3(0.47f,3.3f+0.43f*Mathf.Sin(10*x),0.72f),
                    heat,trap.effect);
                Shape(spire,"Spark",new Vector3(x,0,-0.56f),new Vector3(0.23f,1.95f,0.29f),amber,trap.effect);
            }
            trap.effect.gameObject.SetActive(false);
        }
    }
}
