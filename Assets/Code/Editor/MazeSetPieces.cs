using UnityEngine;
using static MazeArt;

internal sealed class MazeSetPieces
{
    private readonly MazeArt art;
    private bool Orbital => art.orbital;
    public MazeSetPieces(MazeArt art) => this.art = art;

    public void Wall(Transform parent, Vector3 at, bool alongX)
    {
        var t = Node(Orbital ? "Bulkhead" : "Adobe rampart", parent, at);
        t.localRotation = Quaternion.Euler(0, alongX ? 0 : 90, 0);
        Box(t, "Main wall", V(0, .38f, 0), V(2.72f, .81f, .32f), art.WallFace, collision: true);
        Box(t, "Footing", V(0, .08f, 0), V(2.72f, .18f, .45f), art.Shadow);
        Box(t, "Coping", V(0, .80f, 0), V(2.71f, .12f, .48f), art.Trim);
        if (Orbital)
        {
            for (int i = -2; i <= 2; i++)
                Box(t, "Hull seam", V(i * .51f, .866f, 0), V(.40f, .015f, .086f), i == 0 ? art.Accent : art.Shadow);
        }
        else
        {
            for (int i = -2; i <= 2; i++)
                Box(t, "Merlon", V(i * .49f, .902f, 0), V(.25f, .16f, .39f), i % 2 == 0 ? art.Trim : art.WallFace);
        }
    }

    public void Pier(Transform parent, Vector3 at, bool boundary)
    {
        var t = Node(Orbital ? "Junction" : "Buttress", parent, at);
        float height = boundary && !Orbital ? 1.45f : .96f;
        art.Shape(t, "Pier body", 1, V(0, height * .5f, 0), V(.77f, height, .77f), art.Shadow);
        art.Shape(t, "Pier cap", 1, V(0, height, 0), V(.80f, .18f, .80f), art.Trim);
        if (Orbital)
            art.Shape(t, "Junction diode", 0, V(0, height + .102f, 0), V(.28f, .04f, .28f), art.Bright);
        else if (boundary)
            art.Shape(t, "Glazed finial", 2, V(0, height + .22f, 0), V(.49f, .38f, .49f), art.WallFace);
    }

    public void Tile(Transform parent, Vector3 at, int x, int z, int level)
    {
        var t = Node("Floor panel", parent, at);
        Box(t, "Paving", V(0, -.065f, 0), V(2.66f, .13f, 2.66f), art.Ground);
        if (Orbital)
        {
            float side = (x + z) % 2 == 0 ? -1 : 1;
            Box(t, "Service seam", V(.98f * side, .008f, 0), V(.018f, .012f, 2.48f), art.Detail);
            if ((x + z + level) % 3 == 0)
            {
                for (int i = -1; i <= 1; i++)
                    Box(t, "Inspection light", V(.98f * side, .016f, i * .21f), V(.054f, .015f, .10f), art.Trim, 45);
            }
        }
        else
        {
            for (int i = -1; i <= 1; i++)
                Box(t, "Stone joint", V(i * .85f, .008f, 0), V(.016f, .01f, 2.41f), art.Detail);
            if ((x * 2 + z + level) % 4 == 0)
                Box(t, "Terracotta mosaic", V(0, .017f, 0), V(.28f, .018f, .28f), art.Trim, 45f);
        }
    }

    public PlayerController Player(Vector3 at)
    {
        var root = Node(Orbital ? "Courier drone" : "Citadel courier", null, at);
        root.tag = "Player";
        var body = root.gameObject.AddComponent<Rigidbody>();
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        var hitbox = root.gameObject.AddComponent<CapsuleCollider>();
        hitbox.radius = .30f;
        hitbox.height = .84f;
        hitbox.center = V(0, .43f, 0);
        hitbox.sharedMaterial = UnityEditor.AssetDatabase.LoadAssetAtPath<PhysicsMaterial>("Assets/Content/SurfaceLibrary/Collision.physicMaterial");
        art.Shape(root, "Contact shadow", 0, V(0, .024f, 0), V(.91f, .026f, .82f), art.Shadow);
        var model = Node("Courier model", root, Vector3.zero);
        if (Orbital)
        {
            art.Shape(model, "Faceted hull", 1, V(0, .58f, 0), V(1.12f, .42f, 1.05f), art.Pale);
            art.Shape(model, "Emblem plate", 0, V(0, .81f, .09f), V(.50f, .09f, .52f), art.Model);
            Box(model, "Optical sensor", V(0, .61f, .49f), V(.46f, .22f, .19f), art.Black);
            Box(model, "Lens", V(0, .65f, .597f), V(.32f, .082f, .04f), art.Bright);
            for (int side = -1; side <= 1; side += 2)
            {
                Box(model, "Thruster nacelle", V(side * .54f, .48f, -.04f), V(.23f, .29f, .75f), art.Model);
                Box(model, "Thruster strip", V(side * .54f, .645f, -.09f), V(.09f, .045f, .48f), art.Bright);
            }
        }
        else
        {
            art.Shape(model, "Turquoise travel cloak", 1, V(0, .43f, 0), V(.90f, .71f, .72f), art.Model);
            Primitive(model, "Face", PrimitiveType.Sphere, V(0, .83f, .10f), V(.39f, .44f, .43f), art.Pale);
            art.Shape(model, "Linen hood", 1, V(0, 1.03f, 0), V(.71f, .34f, .66f), art.Pale);
            Box(model, "Eye slit", V(0, .868f, .308f), V(.25f, .06f, .04f), art.Black);
            Box(model, "Terracotta satchel", V(.36f, .41f, -.11f), V(.18f, .30f, .24f), art.Patrol, 12);
            for (int side = -1; side <= 1; side += 2)
                Box(model, "Boot", V(side * .16f, .11f, .09f), V(.18f, .21f, .30f), art.Black);
        }
        var player = root.gameObject.AddComponent<PlayerController>();
        player.model = model;
        player.moveSpeed = 5.6f;
        return player;
    }

    public void Dock(Transform parent, Vector3 position)
    {
        var dock = Node("Maintenance hatch", parent, position);
        Box(dock, "Hatch casing", V(0, .052f, 0), V(1.82f, .10f, 1.24f), art.Black);
        Box(dock, "Grated lid", V(0, .112f, 0), V(1.36f, .035f, .82f), art.Shadow);
        for (int rib = -3; rib <= 3; rib++)
            Box(dock, "Tread", V(rib * .18f, .142f, 0), V(.038f, .020f, .73f), art.Trim);
        for (int side = -1; side <= 1; side += 2)
        {
            Box(dock, "Caution rail", V(side * .76f, .105f, 0), V(.13f, .15f, 1.12f), art.Model);
            Box(dock, "Dock bumper", V(side * .92f, .16f, -.49f), V(.28f, .31f, .28f), art.Grout);
        }
    }

    public EndObject Destination(Vector3 position)
    {
        var receiver = Node("Uplink receiver", null, position);
        Box(receiver, "Receiver outline", V(0, .045f, 0), V(2.04f, .09f, 2.04f), art.Accent);
        Box(receiver, "Receiver plate", V(0, .10f, 0), V(1.87f, .055f, 1.87f), art.Grout);
        Box(receiver, "Central contact", V(0, .16f, 0), V(.72f, .085f, .72f), art.Bright);
        for (int side = -1; side <= 1; side += 2)
        {
            Box(receiver, "Receiver rail", V(side * .73f, .22f, 0), V(.17f, .22f, 1.38f), art.Trim);
            for (int row = -1; row <= 1; row++)
                Box(receiver, "Link state light", V(side * .74f, .345f, row * .44f), V(.12f, .039f, .19f), art.Accent);
        }
        Trigger(receiver, V(0, .40f, 0), V(1.55f, .80f, 1.55f));
        return receiver.gameObject.AddComponent<EndObject>();
    }

    public MazeHazard Hazard(Transform parent, Vector3 at, bool alongX, char kind, int index, int level)
    {
        var threshold = Node("Obstacle threshold", parent, at);
        threshold.localRotation = Quaternion.Euler(0, alongX ? 0 : 90, 0);
        var mat = kind == 'P' ? art.Spike : kind == 'R' ? art.Patrol : art.Gate;
        Box(threshold, "Floor channel", V(0, .016f, 0), V(2.58f, .035f, .36f), art.Black);
        for (int side = -1; side <= 1; side += 2)
        {
            Box(threshold, "Warning inlay", V(0, .035f, side * .23f), V(2.38f, .025f, .045f), mat);
            art.Shape(threshold, "Side marker", 1, V(side * 1.22f, .17f, 0), V(.30f, .33f, .44f), mat);
        }

        var t = Node(kind == 'R' ? "Rotating patrol" : kind == 'P' ? "Retracting spikes" : "Disappearing barrier",
            parent, at);
        if (kind != 'R') t.localRotation = threshold.localRotation;
        if (kind == 'G')
        {
            for (int i = -1; i <= 1; i++)
            {
                if (Orbital)
                    Box(t, "Photonic bar", V(0, .58f + i * .28f, i * .145f), V(2.44f, .095f, .080f), mat);
                else
                    Box(t, "Enchanted lattice rail", V(0, .53f + i * .31f, i * .08f), V(2.46f, .12f, .105f), mat);
            }
            if (!Orbital)
                for (int i = -3; i <= 3; i++)
                    art.Shape(t, "Glazed lattice knot", 0, V(i * .33f, .56f, 0), V(.16f, .79f, .15f), mat);
            var gate = t.gameObject.AddComponent<DisappearingWall>();
            gate.hazardName = Orbital ? "Energy barrier contact" : "The lattice gate caught you.";
            gate.wallRenderers = t.GetComponentsInChildren<Renderer>();
            Trigger(t, V(0, .52f, 0), V(2.48f, 1.03f, .37f));
            return gate;
        }

        var body = t.gameObject.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        if (kind == 'R')
        {
            art.Shape(t, Orbital ? "Rotor hub" : "Clay sentinel", Orbital ? 0 : 1,
                V(0, .48f, 0), V(Orbital ? .47f : .69f, .68f, .64f), mat);
            art.Shape(t, "Crown", 1, V(0, .88f, 0), V(.43f, .22f, .43f), art.Trim);
            for (int i = 0; i < (Orbital ? 3 : 4); i++)
            {
                var vane = Node("Rotor vane", t, Vector3.zero);
                vane.localRotation = Quaternion.Euler(0, i * (Orbital ? 120 : 90), 0);
                Box(vane, "Blade", V(0, .51f, .32f), V(.17f, .13f, .34f), mat);
            }
            var hit = t.gameObject.AddComponent<SphereCollider>();
            hit.center = V(0, .42f, 0);
            hit.radius = .43f;
            hit.isTrigger = true;
            var patrol = t.gameObject.AddComponent<MovingObstacle>();
            patrol.hazardName = Orbital ? "Rotor contact" : "The sentinel caught you.";
            patrol.movementDirection = alongX ? MovingObstacle.MovementDirection.LeftRight
                : MovingObstacle.MovementDirection.FrontBack;
            patrol.initialPhase = index * .37f;
            patrol.moveSpeed += (level - 1) * .16f;
            return patrol;
        }

        for (int i = -2; i <= 2; i++)
        {
            Vector3 p = V(i * .45f, .53f, 0);
            art.Shape(t, Orbital ? "Conductive lance" : "Bronze spike", Orbital ? 1 : 2,
                p, V(Orbital ? .18f : .42f, .96f, .39f), mat, Orbital ? 45f : 0);
            if (Orbital) art.Shape(t, "Lance tip", 2, p + V(0, .48f, 0), V(.23f, .34f, .35f), art.Pale);
        }
        Trigger(t, V(0, .53f, 0), V(2.44f, 1.02f, .40f));
        var spikes = t.gameObject.AddComponent<MovingSpikes>();
        spikes.hazardName = Orbital ? "Retractable spike contact" : "The bronze spikes caught you.";
        spikes.initialPhase = index * .30f;
        return spikes;
    }

    private static void Trigger(Transform root, Vector3 center, Vector3 size)
    {
        var hitbox = root.gameObject.AddComponent<BoxCollider>();
        hitbox.center = center;
        hitbox.size = size;
        hitbox.isTrigger = true;
    }
}
