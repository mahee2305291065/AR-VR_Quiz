using System;
using UnityEngine;
using UnityEngine.Rendering;
using static MazeArt;

internal sealed class MazeScenery
{
    private readonly MazeArt art;
    public MazeScenery(MazeArt art) => this.art = art;

    public void SetScene(float width, float depth, int level)
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = ColorOf(art.orbital ? 0xa6b8ee : 0xe6b996);
        RenderSettings.reflectionIntensity = .19f;
        var key = new GameObject(art.orbital ? "Cold white key" : "Late afternoon sun").AddComponent<Light>();
        key.type = LightType.Directional;
        key.color = ColorOf(art.orbital ? 0xc1d6ff : 0xffdeb1);
        key.intensity = art.orbital ? 1.30f : 1.26f;
        key.shadows = LightShadows.Soft;
        key.shadowStrength = art.orbital ? .62f : .81f;
        key.transform.rotation = Quaternion.Euler(art.orbital ? 57 : 48, -36, 0);
        var fill = new GameObject("Reflected light").AddComponent<Light>();
        fill.type = LightType.Directional;
        fill.color = ColorOf(art.orbital ? 0x5ca9e8 : 0xc39cff);
        fill.intensity = art.orbital ? .48f : .29f;
        fill.transform.rotation = Quaternion.Euler(35, 146, 0);

        var outdoors = Node(art.orbital ? "Station exterior" : "Citadel grounds", null, Vector3.zero);
        Box(outdoors, "Foundation", V(0, -.65f, 0), V(width + .40f, 1.18f, depth + .40f), art.Shadow);
        Box(outdoors, "Upper rim", V(0, -.32f, 0), V(width + .83f, .20f, depth + .83f), art.Trim);
        Box(outdoors, "Lower rim", V(0, -.89f, 0), V(width + .69f, .15f, depth + .69f), art.WallFace);

        if (art.orbital) Orbital(outdoors, width, depth, level);
        else Citadel(outdoors, width, depth, level);
    }

    private void Citadel(Transform root, float width, float depth, int level)
    {
        Box(root, "Terrace slab", V(0, -1.21f, 0), V(width + 1.8f, .42f, depth + 1.8f), art.WallFace);
        Box(root, "Rammed earth bed", V(0, -2.53f, 0), V(width + 10f, 1.90f, depth + 9f), art.Grout);
        Box(root, "Sand valley", V(0, -3.76f, 0), V(116f, .45f, 110f), art.Shadow);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = -1; i <= 1; i++)
            {
                float z = (depth * .5f - .95f) * i;
                var grove = Node("Terrace planter", root, V(side * (width * .5f + 1.17f), -1.41f, z));
                art.Shape(grove, "Potted clay", 1, V(0, .1f, 0), V(.74f, .50f, .74f), art.WallFace);
                Box(grove, "Trunk", V(0, .50f, 0), V(.12f, .75f, .12f), art.Black);
                art.Shape(grove, "Cypress crown", 0, V(0, .95f, 0), V(.49f, 1.42f, .49f), art.Accent);
                art.Shape(grove, "Cypress top", 2, V(0, 1.65f, 0), V(.41f, .48f, .41f), art.Accent);
            }
            if (level != 1)
            {
                float x = side * (width * .5f + 1.56f);
                Box(root, "Glazed aqueduct", V(x, -1.49f, 0), V(.40f, .09f, depth - 2.5f), art.Accent);
                Box(root, "Channel cap", V(x + side * .26f, -1.42f, 0), V(.13f, .22f, depth - 2.5f), art.Trim);
            }
        }
        var stairs = Node("Terrace approach", root, V(0, 0, -depth * .5f - .91f));
        for (int step = 0; step < 5; step++)
            Box(stairs, "Sandstone step", V(0, -1.21f - step * .135f, -step * .33f), V(3.47f, .22f, .54f), art.Trim);

        var random = new System.Random(140 + level);
        for (int i = 0; i < 40; i++)
        {
            float x = ((float)random.NextDouble() - .5f) * (width + 15f);
            float z = ((float)random.NextDouble() - .5f) * (depth + 14f);
            if (Mathf.Abs(x) < width * .5f + 4.7f && Mathf.Abs(z) < depth * .5f + 4.7f) continue;
            float size = (float)random.NextDouble() * 1.3f + .35f;
            art.Shape(root, "Wind-worn stone", 1, V(x, -3.48f, z), V(size * 1.3f, size * .43f, size), art.Grout, i * 31f);
        }
    }

    private void Orbital(Transform root, float width, float depth, int level)
    {
        var random = new System.Random(602 + level);
        for (int i = 0; i < 155; i++)
        {
            var at = V(((float)random.NextDouble() - .5f) * 110f, -29f, ((float)random.NextDouble() - .5f) * 54f);
            float size = .03f + (float)random.NextDouble() * .085f;
            Box(root, "Distant star", at, V(size, .016f, size), i % 8 == 0 ? art.Bright : art.Trim, 45f);
        }

        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * (width * .5f + 1.11f);
            Box(root, "Power bus", V(x, -.87f, 0), V(1.74f, .30f, depth * .79f), art.Grout);
            Box(root, "Bus indicator", V(x, -.70f, 0), V(.065f, .05f, depth * .65f), art.Accent);
            for (int i = -1; i <= 1; i++)
            {
                float z = i * (depth * .23f);
                float span = i == 0 && level == 3 ? 2.9f : 2.12f;
                var panel = Node("Solar wing", root, V(x + side * (span * .64f), -1.05f, z));
                Box(panel, "Panel frame", V(0, 0, 0), V(span, .19f, 2.44f), art.Trim);
                Box(panel, "Photovoltaic glass", V(0, .105f, 0), V(span - .15f, .035f, 2.29f), art.Shadow);
                for (int j = -2; j <= 2; j++)
                    Box(panel, "Cell traces", V(0, .129f, j * .44f), V(span - .23f, .022f, .028f), art.Detail);
                for (int j = -2; j <= 2; j++)
                    Box(panel, "Cell traces", V(j * (span - .21f) / 5f, .129f, 0), V(.028f, .022f, 2.15f), art.Detail);
                Box(panel, "Outer marker", V(side * (span * .5f - .08f), .13f, 0), V(.06f, .045f, 2.24f), art.Accent);
            }
        }
    }
}
