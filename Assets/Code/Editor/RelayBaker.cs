using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using static MazeArt;

internal static class RelayBaker
{
    private const float Cell = 2.70f;
    private static bool Orbital => SectorLayouts.Orbital;
    private static string Title => Orbital ? "Orbital Relay" : "The Sunward Citadel";

    [MenuItem("Maze/Rebuild the three levels")]
    public static void Bake()
    {
        EnsureDirectory("Assets/Content/SurfaceLibrary");
        EnsureDirectory("Assets/Content/Maps");
        var art = new MazeArt(Orbital);
        var collision = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>("Assets/Content/SurfaceLibrary/Collision.physicMaterial");
        if (!collision)
        {
            collision = new PhysicsMaterial("Maze movement")
            {
                dynamicFriction = 0, staticFriction = 0, bounciness = 0,
                frictionCombine = PhysicsMaterialCombine.Minimum
            };
            AssetDatabase.CreateAsset(collision, "Assets/Content/SurfaceLibrary/Collision.physicMaterial");
        }

        var sceneList = new List<EditorBuildSettingsScene>();
        for (int i = 0; i < SectorLayouts.Levels.Length; i++)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var layout = SectorLayouts.Levels[i];
            BakeLevel(art, layout.Blueprint, i + 1, layout.Location, layout.Time);
            string slug = layout.Location.ToLowerInvariant().Replace(' ', '-');
            string path = $"Assets/Content/Maps/sector-{i + 1:00}-{slug}.unity";
            if (!EditorSceneManager.SaveScene(scene, path)) throw new IOException("Could not save " + path);
            sceneList.Add(new EditorBuildSettingsScene(path, true));
        }
        EditorBuildSettings.scenes = sceneList.ToArray();
        PlayerSettings.productName = Title;
        PlayerSettings.companyName = "Maze Workshop";
        PlayerSettings.bundleVersion = "1.2.0";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,
            Orbital ? "com.mazeworkshop.orbitalrelay" : "com.mazeworkshop.sunwardcitadel");
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.runInBackground = true;
        EditorSceneManager.OpenScene(sceneList[0].path);
        AssetDatabase.SaveAssets();
    }

    public static void BakeAndBuild()
    {
        Bake();
        Build();
    }

    public static void Build()
    {
        string output = Environment.GetEnvironmentVariable("MAZE_BUILD_OUTPUT");
        if (string.IsNullOrWhiteSpace(output)) throw new ArgumentException("Set MAZE_BUILD_OUTPUT to a Windows build folder.");
        Directory.CreateDirectory(output);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = Array.ConvertAll(EditorBuildSettings.scenes, entry => entry.path),
            target = BuildTarget.StandaloneWindows64,
            locationPathName = Path.Combine(output, Title + ".exe"),
            options = Environment.GetEnvironmentVariable("MAZE_DEVELOPMENT") == "1" ? BuildOptions.Development : BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException("Windows build failed: " + report.summary.result);
        Debug.Log($"MAZE_BUILD_OK {Title} {report.summary.totalSize} bytes");
    }

    private static void BakeLevel(MazeArt art, string[] blueprint, int level, string location, int time)
    {
        int width = (blueprint[0].Length + 1) / 2;
        int depth = (blueprint.Length + 1) / 2;
        Vector3 At(float col, float row) => V(Cell * (col - (width - 1) * .5f), 0, Cell * ((depth - 1) * .5f - row));
        var scenery = new MazeScenery(art);
        scenery.SetScene(width * Cell, depth * Cell, level);
        var board = Node("Maze layout", null, Vector3.zero);
        var paving = Node("Paving", board, Vector3.zero);
        var walls = Node("Static walls", board, Vector3.zero);
        var traps = Node("Timed obstacles", board, Vector3.zero);
        var pieces = new MazeSetPieces(art);
        var joints = new HashSet<Vector2Int>();
        var hazards = new List<MazeHazard>();
        Vector2Int start = new(-1, -1);
        Vector2Int end = new(-1, -1);

        void Edge(int x, int z, bool alongX, bool boundary, char token)
        {
            if (boundary || token == '#')
            {
                pieces.Wall(walls, At(x * .5f, z * .5f), alongX);
                Vector2Int axis = alongX ? Vector2Int.right : Vector2Int.up;
                var center = new Vector2Int(x, z);
                joints.Add(center - axis);
                joints.Add(center + axis);
            }
            else if (token != '+')
            {
                hazards.Add(pieces.Hazard(traps, At(x * .5f, z * .5f), alongX, token, hazards.Count, level));
            }
        }

        for (int z = 0; z < depth; z++)
        for (int x = 0; x < width; x++)
        {
            pieces.Tile(paving, At(x, z), x, z, level);
            char tile = blueprint[z * 2][x * 2];
            if (tile == 'S') start = new Vector2Int(x, z);
            if (tile == 'E') end = new Vector2Int(x, z);
            Edge(x * 2 - 1, z * 2, false, x == 0, x == 0 ? '#' : blueprint[z * 2][x * 2 - 1]);
            Edge(x * 2, z * 2 - 1, true, z == 0, z == 0 ? '#' : blueprint[z * 2 - 1][x * 2]);
            if (x == width - 1) Edge(x * 2 + 1, z * 2, false, true, '#');
            if (z == depth - 1) Edge(x * 2, z * 2 + 1, true, true, '#');
        }

        foreach (var joint in joints)
        {
            bool boundary = joint.x == -1 || joint.y == -1 || joint.x == width * 2 - 1 || joint.y == depth * 2 - 1;
            pieces.Pier(walls, At(joint.x * .5f, joint.y * .5f), boundary);
        }
        foreach (var root in new[] { paving, walls })
            foreach (var mesh in root.GetComponentsInChildren<MeshRenderer>())
                GameObjectUtility.SetStaticEditorFlags(mesh.gameObject, StaticEditorFlags.BatchingStatic);

        pieces.Dock(paving, At(start.x, start.y));
        var player = pieces.Player(At(start.x, start.y));
        var exit = pieces.Destination(At(end.x, end.y));
        var controller = new GameObject("Level and interface");
        controller.AddComponent<LevelTimer>().timeLimit = time;
        var round = controller.AddComponent<SectorSession>();
        round.player = player;
        round.exit = exit;
        round.level = level;
        round.location = location;
        round.orbital = Orbital;
        controller.AddComponent<RelayDisplay>().typography = AssetDatabase.LoadAssetAtPath<Font>(
            Orbital ? "Assets/Content/Interface/ShareTechMono.ttf" : "Assets/Content/Interface/IMFellEnglish.ttf");

        var camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.gameObject.tag = "MainCamera";
        camera.gameObject.AddComponent<AudioListener>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = ColorOf(Orbital ? 0x090f20 : 0x653f36);
        camera.farClipPlane = 150f;
        var framing = camera.gameObject.AddComponent<OverheadSectorView>();
        framing.orbital = Orbital;
        framing.boardSize = new Vector2(width * Cell, depth * Cell);
        framing.Frame();

        Vector2Int[] route = FindExit(blueprint, start, end, width, depth);
        if (hazards.Count < 3) throw new InvalidOperationException("Each level must have all three hazards.");
        var verification = controller.AddComponent<MazeVerification>();
        verification.route = Array.ConvertAll(route, cell => At(cell.x, cell.y));
        verification.hazards = hazards.ToArray();
        Debug.Log($"MAZE_LAYOUT {location} {route.Length - 1} steps / {hazards.Count} hazards / {time}s");
    }

    private static Vector2Int[] FindExit(string[] definition, Vector2Int start, Vector2Int finish, int width, int depth)
    {
        var parents = new Dictionary<Vector2Int, Vector2Int> { [start] = start };
        var queue = new Queue<Vector2Int>();
        queue.Enqueue(start);
        var directions = new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };
        while (queue.Count > 0)
        {
            var spot = queue.Dequeue();
            foreach (var direction in directions)
            {
                var next = spot + direction;
                if (next.x < 0 || next.x >= width || next.y < 0 || next.y >= depth || parents.ContainsKey(next)) continue;
                if (definition[spot.y + next.y][spot.x + next.x] == '#') continue;
                parents[next] = spot;
                queue.Enqueue(next);
            }
        }
        if (parents.Count != width * depth || !parents.ContainsKey(finish))
            throw new InvalidOperationException("The maze contains unreachable cells.");
        var route = new List<Vector2Int>();
        for (var cell = finish; cell != start; cell = parents[cell]) route.Add(cell);
        route.Add(start);
        route.Reverse();
        return route.ToArray();
    }

    private static void EnsureDirectory(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        Directory.CreateDirectory(path);
        AssetDatabase.Refresh();
    }
}

