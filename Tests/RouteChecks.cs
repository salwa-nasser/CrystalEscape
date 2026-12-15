// Standalone checks. Compile with Assets/Editor/AdventureMaps.cs and Assets/Scripts/CourseRules.cs.
// No scene, PlayerPrefs or Unity installation is used.
using System;
using System.Linq;
using static System.Math;
using static AdventureMap;

class RouteChecks
{
    static int checks;
    static void Check(bool ok,string reason)
    {
        checks++;
        if(!ok) throw new Exception(reason);
    }
    static bool Supported(AdventureMap map,Spot feet)
    {
        return map.decks.Any(d=>d.travel==0 && d.crumble==0 && d.top==feet.y &&
            feet.z>=d.start+0.45 && feet.z<=d.end-0.45 && Abs(feet.x-d.x)<d.width/2-0.45);
    }
    // Same semi-implicit Euler step as PlayerController; don't count coyote time,
    // character radius or stepOffset as useful jump distance.
    static double Range(int fps,double rise)
    {
        double y=0,vy=Sqrt(1.8*40);
        for(int frame=1;frame<fps*2;frame++)
        {
            vy-=20.0/fps;
            y+=vy/fps;
            if(vy<=0 && y<=rise) return (frame-1)*6.0/fps;
        }
        throw new Exception("Jump never landed");
    }
    static double Gap(Deck a,Deck b,int fps)
    {
        // Allow 60 cm on both lips and time spent off the exact end of a ferry cycle.
        double drift=0;
        foreach(var d in new[]{a,b}) if(d.travel>0)
            drift+=d.travel*CourseRules.Travel(0.5f,d.period);
        double dz=Max(0,b.start-a.end-a.travel+1.2+drift);
        double dx=Max(0,Abs(a.x+a.shift-b.x)-(a.width+b.width)/2+1.2);
        double spare=Range(fps,b.top-a.top)-Sqrt(dz*dz+dx*dx);
        Check(spare>=0,"Jump to "+b.start+" short by "+(-spare));
        if(b.crumble>0)
            Check(b.crumble>(b.end-b.start)/6.0+0.65,"Crumble too quick");
        return spare;
    }
    static void Timing(Trap trap)
    {
        // A 0.6s crossing at 6 m/s covers 3.6 m including the player's diameter.
        // Look for a contiguous departure window with at least half a second of leeway.
        int streak=0, best=0;
        for(int j=0;j<1800;j++)
        {
            float t=trap.phase+j/100f;
            bool safe=trap.period>0 ? Abs((CourseRules.Travel(t,trap.period)-0.5f)*trap.width)>1.05f :
                CourseRules.Fire(t,trap.safe)==CourseRules.Heat.Cool;
            streak=safe?streak+1:0;
            best=Max(best,streak);
        }
        Check(best>=110,"Insufficient crossing time at "+trap.feet.z+" ("+best+")");
    }

    // Mirror the level-plane steering of GhostGuardian for a run down the crystal's lane.
    // Wait at a safe distance, cross the patrol at normal run speed, then clear its leash.
    static bool Clear(AdventureMap map,Spot gem,int wait)
    {
        var brain=new PatrolBrain {speed=map.speed, sprint=map.sprint,detection=map.radius,duration=map.chase};
        double x=map.route[0].x,z=map.route[0].z;
        const float dt=1f/60;
        for(int i=0;i<wait+240;i++)
        {
            double px=gem.x, pz=map.near-4+Max(0,i-wait)*dt*6;
            if(pz>map.far+2) return true;
            double distance=Sqrt(Pow(px-x,2)+Pow(pz-z,2));
            Spot r=map.route[brain.Target];
            brain.Tick(dt,(float)distance,Pow(x-r.x,2)+Pow(z-r.z,2)<0.0016,map.route.Length);
            if(brain.State!=PatrolBrain.Mode.Return && distance<0.86) return false;
            bool pursue=brain.State==PatrolBrain.Mode.Pursuit;
            r=map.route[brain.Target];
            double dx=(pursue?px:r.x)-x;
            double dz=(pursue?Max(map.near,Min(map.far,pz+6*map.prediction)):r.z)-z;
            double factor=Min(1,(pursue?map.sprint:map.speed)*dt/Max(1e-8,Sqrt(dx*dx+dz*dz)));
            x+=factor*dx;
            z+=factor*dz;
        }
        return false;
    }

    public static void Main()
    {
        for(int i=0;i<3;i++)
        {
            var map=AdventureMap.Get(i);
            Check(map.gems.Length==5 && map.gems.All(p=>Supported(map,p)) && Supported(map,map.portal),"Goal support");
            Check(map.markers.Where(m=>m.save).All(m=>Supported(map,m.feet)),"Checkpoint support");
            Check(map.markers.Where(m=>m.save).All(m=>map.traps.All(t=>Abs(t.feet.z-m.feet.z)>2)),"Spawn hazard");
            Check(map.markers.Where(m=>m.save).All(m=>m.feet.z<map.near-1.5 || m.feet.z>map.far+1.5),"Spawn chase");
            Check(map.route.All(p=>Supported(map,p)),"Ghost route");
            foreach(var t in map.traps) Timing(t);
            var ds=map.decks.Where(d=>!d.net).ToArray();
            foreach(int fps in new[]{30,60,120})
            {
                double margin=10;
                for(int j=1;j<ds.Length;j++)
                    margin=Min(margin,Gap(ds[j-1],ds[j],fps));
                foreach(var d in map.decks.Where(d=>d.net))
                    Check(Range(fps,-d.top)>3,"Can't jump out of practice pit");
                Console.WriteLine("Level {0}, {1} fps, smallest spare reach {2:F2} m",i+1,fps,margin);
            }
            int passes=0, streak=0, longest=0;
            for(int wait=0;wait<1800;wait+=3)
            {
                if(Clear(map,map.gems[i==1?3:4],wait)) {passes++;streak++;} else streak=0;
                longest=Max(longest,streak);
            }
            Console.WriteLine("Straight runs past guardian {0}/600. Longest safe departure window {1:F2} s",passes,longest/20.0);
            Check(passes>0 && longest>=15,"Guardian blocks lane");
            var ai=new PatrolBrain();
            ai.Tick(0.1f,2,false,3);
            Check(ai.State==PatrolBrain.Mode.Pursuit,"Detection");
            ai.Tick(1.2f,2,false,3);
            Check(ai.State==PatrolBrain.Mode.Return,"Timeout");
            ai.Tick(0.1f,1,true,3);
            Check(ai.State==PatrolBrain.Mode.Patrol && ai.Target==2,"Rejoin");
            ai.Tick(0.2f,1,false,3);
            Check(ai.State==PatrolBrain.Mode.Patrol,"Cooldown");
        }
        Check(CourseRules.Fire(2.3f,2)==CourseRules.Heat.Warning && CourseRules.Fire(3.2f,2)==CourseRules.Heat.Burning,"Fire warning");
        Console.WriteLine(checks+" assertions passed");
    }
}
