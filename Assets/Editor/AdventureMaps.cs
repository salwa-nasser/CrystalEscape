/// <summary>Hand-authored in metres. Z increases towards the portal. Y is always the walking surface.</summary>
public sealed class AdventureMap
{
    public struct Spot
    {
        public float x, y, z;
        public Spot(float x, float y, float z) { this.x=x; this.y=y; this.z=z; }
    }

    public struct Deck
    {
        public float x, top, start, end, width, travel, period, crumble, shift;
        public bool net;
        public Deck(float x, float top, float start, float end, float width,
            float travel=0, float period=0, float crumble=0, float shift=0, bool net=false)
        {
            this.x=x; this.top=top; this.start=start; this.end=end; this.width=width;
            this.travel=travel; this.period=period; this.crumble=crumble; this.shift=shift; this.net=net;
        }
    }

    public struct Marker
    {
        public Spot feet;
        public float width, depth;
        public bool save;
        public string hint;
        public Marker(float x,float y,float z,float width,float depth,string hint,bool save=true)
        {
            feet = new Spot(x,y,z); this.width=width; this.depth=depth; this.hint=hint; this.save=save;
        }
    }

    public struct Trap
    {
        public Spot feet;
        public float width, safe, period, phase;
        public Trap(float x,float y,float z,float width,float safe=0,float period=0,float phase=0)
        {
            feet = new Spot(x,y,z); this.width=width; this.safe=safe; this.period=period; this.phase=phase;
        }
    }

    public Deck[] decks;
    public Spot[] gems, route;
    public Marker[] markers;
    public Trap[] traps = new Trap[0];
    public Spot portal;
    public float speed, sprint, radius, chase, prediction;
    public float left, right, near, far;

    public static AdventureMap Get(int index)
    {
        switch (index)
        {
            case 0: return Caverns();
            case 1: return Forest();
            case 2: return Temple();
            default: throw new System.ArgumentOutOfRangeException(nameof(index));
        }
    }

    private static AdventureMap Caverns() => new AdventureMap {
        decks = new[] {
            new Deck(0,0,-5,40,18),
            new Deck(-2,0.8f,8,13,6),
            new Deck(2,1.05f,15,20,6)
        },
        gems = new[] {
            new Spot(0,0,4), new Spot(-2,0.8f,10.5f), new Spot(2,1.05f,17.5f),
            new Spot(0,0,23), new Spot(0,0,31)
        },
        markers = new[] {
            new Marker(0,0,1,18,6,"WASD or arrows to move    /    Mouse to look    /    Walk into the crystal",false),
            new Marker(0,0,6,18,3,"Press Space while moving to jump onto the blue steps",false),
            new Marker(0,0,23,18,5,"Wait for the ghost to pass, then cross behind it")
        },
        route = new[] { new Spot(-5,0,29), new Spot(5,0,29) },
        left=-5, right=5, near=27, far=31, speed=1.1f, sprint=2.1f, radius=2.7f, chase=1.1f,
        portal = new Spot(0,0,36)
    };

    private static AdventureMap Forest() => new AdventureMap {
        decks = new[] {
            new Deck(0,0,-5,8,10),
            new Deck(0,-1.15f,8,18,12,net:true),
            new Deck(0,0,9,13,5,4,6),
            new Deck(0,0,18,26,10),
            new Deck(0,-1.15f,26,33,12,net:true),
            new Deck(0,0,27.8f,31.2f,4.6f,crumble:2.4f),
            new Deck(0,0,33,41,9),
            new Deck(0,0.25f,43.3f,47.3f,4.8f,6,7,shift:2),
            new Deck(2,0.55f,55.6f,74,14),
            new Deck(1,0.55f,76.4f,80.4f,4.4f,5.6f,6.6f,shift:-3),
            new Deck(-2,0.55f,88.4f,92,4,crumble:1.75f),
            new Deck(-2,0.8f,94.4f,106,10)
        },
        gems = new[] { new Spot(0,0,5), new Spot(0,0,22), new Spot(0,0,36),
            new Spot(5,0.55f,64), new Spot(-2,0.8f,97) },
        markers = new[] {
            new Marker(0,0,2,10,7,"Ride the turquoise raft. If you slip, jump up from the moss.",false),
            new Marker(0,0,22,10,7,"Gold planks fall after you land. Keep moving and jump again."),
            new Marker(0,0,37,9,7,"Wait for the raft to dock, then ride it across the ravine."),
            new Marker(2,0.55f,58,14,4,"Take either path around the stump. Look right for the crystal."),
            new Marker(2,0.55f,71,14,5,"Ride left, then jump across the gold planks.")
        },
        route = new[] { new Spot(-2,0.55f,63), new Spot(6,0.55f,63), new Spot(3,0.55f,67) },
        left=-3, right=7, near=61, far=68, speed=1.65f, sprint=3.15f, radius=3.9f, chase=1.55f,
        portal = new Spot(-2,0.8f,102)
    };

    private static AdventureMap Temple() => new AdventureMap {
        decks = new[] {
            new Deck(0,0,-5,15,8),
            new Deck(0,0,15,26,7),
            new Deck(-1,0.55f,28.5f,35,6),
            new Deck(-1,0.55f,35,51,5.6f),
            new Deck(-1,0.55f,53.8f,57.4f,3.8f,6,6.2f,shift:3),
            new Deck(2,0.8f,66,69.6f,3.6f,crumble:1.45f),
            new Deck(2,1,72.3f,81,7),
            new Deck(0,1,83.8f,87.2f,3.6f,crumble:1.35f),
            new Deck(-1,1.25f,90,109,14),
            new Deck(-1,1.25f,109,125,4.8f),
            new Deck(0,1.5f,128,138,9)
        },
        gems = new[] { new Spot(0,0,12.5f),new Spot(-1,0.55f,32), new Spot(-1,0.55f,48.5f),
            new Spot(2,1,76), new Spot(-4,1.25f,100) },
        markers = new[] {
            new Marker(0,0,2,8,8,"Blue is safe. Amber warns of fire. Wait for the flames to die.",false),
            new Marker(0,0,16,7,3.8f,"Pass behind the moving ember or jump over it."),
            new Marker(-1,0.55f,32,6,5,"Cross the vent, then stop in the space before the ember."),
            new Marker(-1,0.55f,49,5.6f,3.6f,"Ride right. Jump from the far dock to the crumbling tile."),
            new Marker(2,1,76,7,7,"Line up to the left before jumping to the gold tile."),
            new Marker(-1,1.25f,92.5f,14,4,"The guardian leads your turns. Draw it away, then cut left."),
            new Marker(-1,1.25f,107,14,4,"Cross the fire, dodge the ember, then jump to the gate.")
        },
        traps = new[] {
            new Trap(0,0,9,8,safe:3.5f), new Trap(0,0,21,7,period:5.8f),
            new Trap(-1,0.55f,39,5.6f,safe:2.65f,phase:1.1f), new Trap(-1,0.55f,45,5.6f,period:4.7f),
            new Trap(-1,1.25f,113.5f,4.8f,safe:2.1f,phase:2), new Trap(-1,1.25f,118.5f,4.8f,period:4.2f,phase:1),
            new Trap(-1,1.25f,122.5f,4.8f,safe:2.25f,phase:0.2f)
        },
        route = new[] { new Spot(-6,1.25f,98), new Spot(4,1.25f,102), new Spot(4,1.25f,97),
            new Spot(-5,1.25f,101), new Spot(-6,1.25f,100) },
        left=-6, right=4, near=96, far=104, speed=2.25f, sprint=4.2f, radius=5.1f, chase=2.1f, prediction=0.25f,
        portal = new Spot(0,1.5f,134)
    };
}
