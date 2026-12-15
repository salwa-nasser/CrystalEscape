using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// EDITOR-ONLY tool. Builds the whole project automatically:
/// textures, materials, prefabs, the MainMenu scene, the three game scenes, the UI and the Build Settings.
/// Run it from the Unity menu:  Crystal Escape > Build Project
/// (It also runs by itself the first time the project is opened, if the scenes do not exist yet.)
/// Everything uses Unity primitive shapes - no external models or paid assets.
/// </summary>
public static partial class CrystalEscapeBuilder
{
    private const string ScenesFolder = "Assets/Scenes";
    private const string MaterialsFolder = "Assets/Materials";
    private const string PrefabsFolder = "Assets/Prefabs";
    private const string TexturesFolder = "Assets/Textures";
    public const string MenuScenePath = ScenesFolder + "/MainMenu.unity";
    public const string GameScenePath = ScenesFolder + "/GameScene.unity";

    // Five different bright colours so every crystal is easy to recognise.
    private static readonly Color[] CrystalColors =
    {
        new Color(0.2f, 0.9f, 1.0f),   // cyan
        new Color(1.0f, 0.2f, 0.9f),   // magenta
        new Color(0.4f, 1.0f, 0.3f),   // lime
        new Color(1.0f, 0.85f, 0.2f),  // gold
        new Color(0.7f, 0.4f, 1.0f),   // violet
    };

    public static string ScenePath(int level) => ScenesFolder + "/" + Adventure.Scenes[level] + ".unity";
    private static AdventureMap map;
    private static PlayerController hero;
    private static int world;
    private static GameObject guardianPrefab, playerPrefab, crystalPrefab, portalPrefab;

    private static Material floorMat, wallMat, platformMat, obstacleMat, pillarMat,
        pillarOrbMat, decorMat, playerMat, visorMat, portalGlowMat;
    private static Material[] crystalMats;
    private static Font uiFont;

    // =====================================================================
    //  ENTRY POINT
    // =====================================================================

    [MenuItem("Crystal Escape/Build Project (Scenes, Materials, Prefabs)")]
    public static void BuildAll()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EnsureFolders();
        uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        CreateMaterials();
        CreateArt();
        BuildMenuScene();
        crystalPrefab = CreateCrystalPrefab();
        portalPrefab = CreatePortalPrefab();
        playerPrefab = CreatePlayerPrefab();
        guardianPrefab = CreateGuardianPrefab();
        var scenes = new EditorBuildSettingsScene[Adventure.Final + 2];
        scenes[0] = new EditorBuildSettingsScene(MenuScenePath, true);
        for (int i = 0; i <= Adventure.Final; i++)
        {
            BuildGameScene(i);
            scenes[i+1] = new EditorBuildSettingsScene(ScenePath(i), true);
        }
        EditorBuildSettings.scenes = scenes;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        VerifyScenes();
        EditorSceneManager.OpenScene(MenuScenePath);
        Debug.Log("Crystal Escape: project built. Press Play on the MainMenu scene.");
    }

    // =====================================================================
    //  FOLDERS, TEXTURES, MATERIALS
    // =====================================================================

    private static void EnsureFolders()
    {
        foreach (string folder in new[] { ScenesFolder, MaterialsFolder, PrefabsFolder, TexturesFolder })
        {
            Directory.CreateDirectory(folder);
        }
        AssetDatabase.Refresh();
    }

    /// <summary>Picks the "Lit" shader of whichever render pipeline the project uses (URP or built-in).</summary>
    private static Shader FindLitShader()
    {
        RenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline;
        if (pipeline != null && pipeline.defaultMaterial != null)
        {
            return pipeline.defaultMaterial.shader;
        }
        return Shader.Find("Standard");
    }

    private static void CreateMaterials()
    {
        Texture2D floorTexture = CreateTexture("FloorTiles", false);
        Texture2D wallTexture = CreateTexture("WallBricks", true);

        // Textured materials (texture mapping). Tiling repeats the picture across the surface.
        floorMat = MakeMaterial("Floor", new Color(0.35f, 0.42f, 0.9f), 0.1f, 0.35f, null, 0f, floorTexture, new Vector2(20f, 20f));
        wallMat = MakeMaterial("Wall", new Color(0.55f, 0.35f, 0.9f), 0.05f, 0.25f, null, 0f, wallTexture, new Vector2(21f, 3f));

        // Materials with different shading properties (colour, metallic, smoothness = specular highlight).
        platformMat = MakeMaterial("Platform", new Color(0.15f, 0.65f, 0.8f), 0.2f, 0.55f);
        obstacleMat = MakeMaterial("Obstacle", new Color(0.65f, 0.2f, 0.55f), 0.6f, 0.75f);
        pillarMat = MakeMaterial("Pillar", new Color(0.4f, 0.3f, 0.8f), 0.2f, 0.4f);
        pillarOrbMat = MakeMaterial("PillarOrb", new Color(0.5f, 0.5f, 1f), 0f, 0.8f, new Color(0.5f, 0.5f, 1f), 2f);
        decorMat = MakeMaterial("DecorShard", new Color(0.2f, 0.1f, 0.4f), 0.8f, 0.85f);
        playerMat = MakeMaterial("Player", new Color(1f, 0.45f, 0.35f), 0.1f, 0.5f);
        visorMat = MakeMaterial("PlayerVisor", new Color(0.2f, 0.9f, 1f), 0f, 0.9f, new Color(0.2f, 0.9f, 1f), 2f);
        portalGlowMat = MakeMaterial("PortalGlow", new Color(1f, 0.15f, 0.15f), 0f, 0.9f, new Color(1f, 0.15f, 0.15f), 2.5f);

        crystalMats = new Material[CrystalColors.Length];
        for (int i = 0; i < CrystalColors.Length; i++)
        {
            // Shiny (smoothness 0.95, metallic 0.3) and glowing (emission).
            crystalMats[i] = MakeMaterial("Crystal_" + (i + 1), CrystalColors[i], 0.3f, 0.95f, CrystalColors[i], 0.64f);
        }
    }

    private static Material MakeMaterial(string name, Color color, float metallic, float smoothness,
        Color? emission = null, float emissionStrength = 2f, Texture2D texture = null, Vector2? tiling = null)
    {
        string path = MaterialsFolder + "/" + name + ".mat";
        Shader shader = FindLitShader();
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        bool isNew = mat == null;
        if (isNew) mat = new Material(shader);
        else mat.shader = shader;

        mat.color = color;
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);   // URP
        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);   // built-in Standard

        if (emission.HasValue)
        {
            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", emission.Value * emissionStrength);
        }

        if (texture != null)
        {
            mat.mainTexture = texture;
            if (tiling.HasValue) mat.mainTextureScale = tiling.Value;
        }

        if (isNew) AssetDatabase.CreateAsset(mat, path);
        else EditorUtility.SetDirty(mat);
        return mat;
    }

    /// <summary>Generates a simple grey tile/brick texture as a PNG (multiplied by the material colour).</summary>
    private static Texture2D CreateTexture(string name, bool bricks)
    {
        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        Color32[] pixels = new Color32[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool isLine;
                if (bricks)
                {
                    int row = y / 32;
                    int brickX = (x + (row % 2 == 0 ? 0 : 32)) % 64;
                    isLine = (y % 32 < 3) || (brickX < 3);   // mortar between bricks
                }
                else
                {
                    isLine = x < 3 || y < 3;                 // grid lines between floor tiles
                }
                float noise = Mathf.Abs(Mathf.Sin(x * 12.9898f + y * 78.233f) * 43758.5453f) % 1f;
                float value = isLine ? 0.45f : 0.9f + 0.1f * noise;
                byte b = (byte)Mathf.RoundToInt(value * 255f);
                pixels[y * size + x] = new Color32(b, b, b, 255);
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();

        string path = TexturesFolder + "/" + name + ".png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.mipmapEnabled = true;
            importer.anisoLevel = 4;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // =====================================================================
    //  SMALL HELPERS
    // =====================================================================

    private static GameObject MakePrimitive(PrimitiveType type, string name, Vector3 position, Vector3 scale,
        Material material, Transform parent = null, bool keepCollider = true)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        if (parent != null) go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        if (material != null) go.GetComponent<Renderer>().sharedMaterial = material;
        if (!keepCollider)
        {
            Collider collider = go.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
        }
        return go;
    }

    private static Light MakeLight(string name, LightType type, Color color, float intensity, float range,
        Vector3 position, Transform parent = null)
    {
        GameObject go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        Light light = go.AddComponent<Light>();
        light.type = type;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        return light;
    }

    private static Transform MakeGroup(string name)
    {
        return new GameObject(name).transform;
    }

    private static void SetupWorldAppearance(Color ambient, Color background)
    {
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = ambient;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = background;
        RenderSettings.fogStartDistance = 35f;
        RenderSettings.fogEndDistance = 110f;
    }

    private static Camera MakeCamera(Color background, Vector3 position, Quaternion rotation)
    {
        GameObject go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        go.transform.SetPositionAndRotation(position, rotation);
        Camera cam = go.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = background;
        go.AddComponent<AudioListener>();
        return cam;
    }

    // =====================================================================
    //  MAIN MENU SCENE
    // =====================================================================

    private static void BuildMenuScene()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Color background = new Color(0.04f, 0.03f, 0.12f);
        SetupWorldAppearance(new Color(0.3f, 0.28f, 0.5f), background);

        MakeCamera(background, new Vector3(0f, 0f, -6f), Quaternion.identity);

        Light sun = MakeLight("Directional Light", LightType.Directional, new Color(0.8f, 0.8f, 1f), 1.1f, 10f, Vector3.zero);
        sun.transform.rotation = Quaternion.Euler(40f, -30f, 0f);

        // A big spinning crystal on the right side of the menu.
        GameObject holder = new GameObject("MenuCrystal");
        SimpleAnimation spin = holder.AddComponent<SimpleAnimation>();
        spin.rotationSpeed = new Vector3(0f, 50f, 0f);
        spin.bobHeight = 0.25f;
        spin.pulseAmount = 0.05f;
        MenuDiorama(holder.transform);
        MakeLight("CrystalGlow", LightType.Point, CrystalColors[0], 3f, 8f, new Vector3(3.3f, 0.5f, -2f));

        // ----- UI -----
        Canvas canvas = MakeCanvas("Canvas");
        MakeEventSystem();

        Transform mainPanel = MakeEmptyUI("MainPanel", canvas.transform);
        MakeText(mainPanel, "Title", "CRYSTAL ESCAPE", 91, new Color(0.6f, 0.9f, 1f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(-330f, 300f), new Vector2(1100f, 150f));
        MakeText(mainPanel, "Subtitle", "T H R E E   W O R L D S     /     F I F T E E N   C R Y S T A L S", 24, new Color(0.85f, 0.8f, 1f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(-330f, 200f), new Vector2(1100f, 60f));
        Button start = MakeButton(mainPanel, "StartButton", "Start Game", new Vector2(-330f, 65f));
        Button select = MakeButton(mainPanel, "SelectButton", "Level Selection", new Vector2(-330f, -45f));
        Button howTo = MakeButton(mainPanel, "HowToPlayButton", "How to Play", new Vector2(-330f, -155f));
        Button exit = MakeButton(mainPanel, "ExitButton", "Exit Game", new Vector2(-330f, -265f));
        MakeText(mainPanel, "Credits", "Malak Fathy Mohamed  |  Nada Mohamed Khamis  |  Salwa Nasser Hussien", 26,
            new Color(0.7f, 0.7f, 0.9f), TextAnchor.LowerCenter, new Vector2(0.5f, 0f), new Vector2(0f, 25f), new Vector2(1700f, 50f));

        GameObject howToPanel = MakePanel("HowToPanel", canvas.transform, new Color(0.03f, 0.02f, 0.1f, 0.92f));
        MakeText(howToPanel.transform, "HowToTitle", "HOW TO PLAY", 80, new Color(0.6f, 0.9f, 1f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 340f), new Vector2(1200f, 120f));
        MakeText(howToPanel.transform, "HowToText",
            "WASD (or Arrow Keys)  -  Move\n" +
            "Mouse  -  Control the camera\n" +
            "SPACE  -  Jump\n" +
            "ESC  -  Pause\n\n" +
            "Collect five crystals in each world to open its portal.\n" +
            "Cross the striped markers to save your position.\nPink ghosts chase you. Blue-grey ghosts are retreating.", 38, Color.white, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(1300f, 560f));
        Button back = MakeButton(howToPanel.transform, "BackButton", "Back", new Vector2(0f, -340f));

        GameObject controllerObject = new GameObject("MenuController");
        MenuController menu = controllerObject.AddComponent<MenuController>();
        BuildSelection(canvas.transform, menu);
        howToPanel.SetActive(false);
        menu.selectButton = select;
        menu.mainPanel = mainPanel.gameObject;
        menu.howToPlayPanel = howToPanel;
        menu.startButton = start;
        menu.howToPlayButton = howTo;
        menu.exitButton = exit;
        menu.backButton = back;

        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), MenuScenePath);
    }

    // =====================================================================
    //  GAME SCENE
    // =====================================================================

    private static void BuildGameScene(int level)
    {
        world = level;
        map = AdventureMap.Get(level);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Color background = Hex(new[]{"1C1644","509587","55192B"}[level]);
        SetupWorldAppearance(Hex(new[]{"716C9A","9BB7AC","B3797D"}[level]), background);
        RenderSettings.fogStartDistance = 16;
        RenderSettings.fogEndDistance = level == 0 ? 58 : 66;
        BuildLights();
        RenderSettings.sun.color = Hex(new[]{"9CD6FF","FFF4C4","FFB974"}[level]);

        GameObject player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
        player.transform.position = new Vector3(0f, 0.06f, 0f);
        hero = player.GetComponent<PlayerController>();
        hero.fallRespawnHeight = level == 2 ? -1.25f : -3.2f;
        PrefabUtility.RecordPrefabInstancePropertyModifications(hero);
        BuildEnvironment();

        // ----- Crystals (exactly five) -----
        Transform crystalGroup = MakeGroup("Crystals");
        for (int i = 0; i < map.gems.Length; i++)
        {
            GameObject crystal = (GameObject)PrefabUtility.InstantiatePrefab(crystalPrefab);
            crystal.name = "Crystal_" + (i + 1);
            crystal.transform.SetParent(crystalGroup, false);
            crystal.transform.position = At(map.gems[i]) + Vector3.up * 1.2f;
            Renderer gem = crystal.transform.Find("Gem").GetComponent<Renderer>();
            Light glow = crystal.transform.Find("GlowLight").GetComponent<Light>();
            gem.sharedMaterial = crystalMats[i];
            glow.color = CrystalColors[i];
            PrefabUtility.RecordPrefabInstancePropertyModifications(gem);
            PrefabUtility.RecordPrefabInstancePropertyModifications(glow);
            PrefabUtility.RecordPrefabInstancePropertyModifications(crystal.transform);
        }

        // ----- Portal -----
        GameObject portal = (GameObject)PrefabUtility.InstantiatePrefab(portalPrefab);
        portal.transform.position = At(map.portal);
        PrefabUtility.RecordPrefabInstancePropertyModifications(portal.transform);
        PrefabUtility.RecordPrefabInstancePropertyModifications(player.transform);

        // ----- Camera -----
        Camera cam = MakeCamera(background, new Vector3(0f, 4f, -5.7f), Quaternion.Euler(20f, 0f, 0f));
        CameraController cameraController = cam.gameObject.AddComponent<CameraController>();
        cameraController.target = player.transform;

        // ----- Managers -----
        GameObject managers = new GameObject("Managers");
        managers.AddComponent<GameManager>().level = level;
        managers.AddComponent<CrystalManager>();

        // ----- UI -----
        BuildGameUI(crystalGroup);

        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), ScenePath(level));
    }

    private static void BuildLights()
    {
        Transform group = MakeGroup("Lights");
        // Main light: directional "moonlight" with soft shadows. Gives diffuse shading + specular highlights.
        Light sun = MakeLight("Directional Light", LightType.Directional, new Color(0.75f, 0.8f, 1f), 1.2f, 10f, Vector3.zero, group);
        sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        sun.shadows = LightShadows.Soft;
        RenderSettings.sun = sun;
    }

    // =====================================================================
    //  PREFABS
    // =====================================================================

    private static GameObject CreateCrystalPrefab()
    {
        GameObject root = new GameObject("Crystal");

        SphereCollider trigger = root.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 1f;

        // A kinematic Rigidbody makes trigger events reliable for an object that moves (bobs) every frame.
        Rigidbody body = root.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;

        SimpleAnimation anim = root.AddComponent<SimpleAnimation>();
        anim.rotationSpeed = new Vector3(0f, 90f, 0f);   // continuous rotation
        anim.bobHeight = 0.25f;
        anim.bobSpeed = 2f;
        anim.pulseAmount = 0.1f;
        anim.pulseSpeed = 3f;

        root.AddComponent<CrystalCollectible>();

        Shape(jewel, "Gem", Vector3.zero, new Vector3(0.49f,0.83f,0.49f), crystalMats[0], root.transform);

        MakeLight("GlowLight", LightType.Point, CrystalColors[0], 2f, 5f, Vector3.zero, root.transform);

        return SavePrefab(root, "Crystal");
    }

    private static GameObject CreatePortalPrefab()
    {
        GameObject root = new GameObject("Portal");

        BoxCollider trigger = root.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.center = new Vector3(0f, 1.7f, 0f);
        trigger.size = new Vector3(2.6f, 3.4f, 1.8f);

        Rigidbody portalBody = root.AddComponent<Rigidbody>();
        portalBody.isKinematic = true;
        portalBody.useGravity = false;

        PortalController controller = root.AddComponent<PortalController>();

        MakePrimitive(PrimitiveType.Cube, "Base", new Vector3(0f, 0.1f, 0f), new Vector3(5f, 0.2f, 5f), platformMat, root.transform);

        // The glowing disc. A cylinder turned on its side and squashed flat.
        GameObject surface = MakePrimitive(PrimitiveType.Cylinder, "Surface", new Vector3(0f, 1.8f, 0f), new Vector3(2.4f, 0.05f, 2.4f), portalGlowMat, root.transform, false);
        surface.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        // The ring: 16 small cubes placed on a circle.
        GameObject ringRoot = new GameObject("Ring");
        ringRoot.transform.SetParent(root.transform, false);
        ringRoot.transform.localPosition = new Vector3(0f, 1.8f, 0f);
        const int blocks = 16;
        for (int i = 0; i < blocks; i++)
        {
            float angle = i * (360f / blocks);
            float radians = angle * Mathf.Deg2Rad;
            Vector3 position = new Vector3(Mathf.Cos(radians), Mathf.Sin(radians), 0f) * 1.5f;
            GameObject block = MakePrimitive(PrimitiveType.Cube, "RingBlock_" + i, position, new Vector3(0.45f, 0.3f, 0.3f), portalGlowMat, ringRoot.transform, false);
            block.transform.localRotation = Quaternion.Euler(0f, 0f, angle + 90f);
        }

        Light light = MakeLight("PortalLight", LightType.Point, new Color(1f, 0.15f, 0.15f), 4f, 12f, new Vector3(0f, 1.8f, -1f), root.transform);

        controller.portalSurface = surface.GetComponent<Renderer>();
        controller.ringRoot = ringRoot.transform;
        controller.portalLight = light;

        return SavePrefab(root, "Portal");
    }

    private static GameObject CreatePlayerPrefab()
    {
        GameObject root = new GameObject("Player");
        root.tag = "Player";

        CharacterController character = root.AddComponent<CharacterController>();
        character.height = 1.8f;
        character.radius = 0.4f;
        character.center = new Vector3(0f, 0.9f, 0f);
        character.stepOffset = 0.4f;
        character.slopeLimit = 50f;

        PlayerController controller = root.AddComponent<PlayerController>();

        // Visual body made of primitives; it bobs and squashes (see PlayerController).
        GameObject body = new GameObject("Body");
        body.transform.SetParent(root.transform, false);
        MakePrimitive(PrimitiveType.Capsule, "BodyCapsule", new Vector3(0f, 0.9f, 0f), new Vector3(0.8f, 0.9f, 0.8f), playerMat, body.transform, false);
        MakePrimitive(PrimitiveType.Cube, "Visor", new Vector3(0f, 1.4f, 0.3f), new Vector3(0.5f, 0.2f, 0.2f), visorMat, body.transform, false);
        MakePrimitive(PrimitiveType.Cube, "Backpack", new Vector3(0f, 1.0f, -0.35f), new Vector3(0.5f, 0.6f, 0.25f), platformMat, body.transform, false);
        controller.bodyVisual = body.transform;

        return SavePrefab(root, "Player");
    }

    private static GameObject SavePrefab(GameObject root, string name)
    {
        string path = PrefabsFolder + "/" + name + ".prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }

    // =====================================================================
    //  GAME UI
    // =====================================================================

    private static void BuildGameUI(Transform crystals)
    {
        Canvas canvas = MakeCanvas("Canvas");
        MakeEventSystem();

        // HUD
        Transform hud = MakeEmptyUI("HUD", canvas.transform);
        MakeText(hud, "World", "0" + (world + 1) + "   /   " + Adventure.Names[world].ToUpperInvariant(),
            30, Hex("AEFBFF"), TextAnchor.UpperCenter, new Vector2(0.5f,1), new Vector2(0,-29), new Vector2(680,55));
        Text counter = MakeText(hud, "CrystalCounter", "Crystals Collected: 0 / 5", 46, Color.white, TextAnchor.UpperLeft,
            new Vector2(0f, 1f), new Vector2(30f, -25f), new Vector2(900f, 60f));
        Text objective = MakeText(hud, "Objective", "Find all 5 crystals to unlock the portal.", 28, new Color(0.85f, 0.85f, 1f), TextAnchor.UpperLeft,
            new Vector2(0f, 1f), new Vector2(30f, -90f), new Vector2(1100f, 45f));
        Text portalStatus = MakeText(hud, "PortalStatus", "Portal: LOCKED", 36, new Color(1f, 0.4f, 0.4f), TextAnchor.UpperRight,
            new Vector2(1f, 1f), new Vector2(-30f, -25f), new Vector2(700f, 55f));
        GameObject toast = MakePanel("Hint",hud,new Color(0.035f,0.03f,0.14f,0.9f));
        RectTransform bar = toast.GetComponent<RectTransform>();
        bar.anchorMin = bar.anchorMax = bar.pivot = new Vector2(0.5f,1);
        bar.sizeDelta = new Vector2(1340,78);
        bar.anchoredPosition = new Vector2(0,-144);
        Text notification = MakeText(toast.transform, "Notification", "", 32, new Color(1f, 0.92f, 0.4f), TextAnchor.MiddleCenter,
            new Vector2(0.5f, 1f), Vector2.zero, new Vector2(1310f, 78f));
        MakeText(hud, "PauseHint", "ESC - Pause", 24, new Color(0.8f, 0.8f, 1f), TextAnchor.LowerRight,
            new Vector2(1f, 0f), new Vector2(-30f, 25f), new Vector2(500f, 40f));

        // Pause panel
        GameObject pausePanel = MakePanel("PausePanel", canvas.transform, new Color(0.03f, 0.02f, 0.1f, 0.85f));
        MakeText(pausePanel.transform, "PauseTitle", "PAUSED", 90, Color.white, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 250f), new Vector2(1000f, 130f));
        Button resume = MakeButton(pausePanel.transform, "ResumeButton", "Resume", new Vector2(0f, 60f));
        Button restart = MakeButton(pausePanel.transform, "RestartButton", "Restart", new Vector2(0f, -60f));
        Button menu = MakeButton(pausePanel.transform, "MainMenuButton", "Main Menu", new Vector2(0f, -180f));

        // Winning screen
        GameObject winPanel = MakePanel("WinPanel", canvas.transform, new Color(0.03f, 0.02f, 0.1f, 0.9f));
        bool final = world == Adventure.Final;
        MakeText(winPanel.transform, "WinTitle", final ? "GAME COMPLETED" : "LEVEL COMPLETED", 94,
            Hex("FFD878"), TextAnchor.MiddleCenter, Vector2.one * 0.5f, new Vector2(0,320), new Vector2(1580,145));
        MakeText(winPanel.transform, "WinMessage", final ? "15 crystals collected. You escaped all three worlds!" :
            Adventure.Names[world] + " cleared.  " + Adventure.Names[world+1] + " unlocked!",
            40, Color.white, TextAnchor.MiddleCenter, Vector2.one * 0.5f, new Vector2(0,190), new Vector2(1560,120));
        Button next = final ? null : MakeButton(winPanel.transform, "NextButton", "Next Level", new Vector2(0,42));
        Button winRestart = MakeButton(winPanel.transform, "WinRestartButton", "Restart Level", new Vector2(0,-74));
        Button winMenu = MakeButton(winPanel.transform, "WinMainMenuButton", "Main Menu", new Vector2(0,-190));

        pausePanel.SetActive(false);
        winPanel.SetActive(false);

        UIManager ui = canvas.gameObject.AddComponent<UIManager>();
        ui.player = hero.transform;
        ui.crystals = crystals.GetComponentsInChildren<CrystalCollectible>();
        ui.crystalCounterText = counter;
        ui.objectiveText = objective;
        ui.portalStatusText = portalStatus;
        ui.nextButton = next;
        ui.toast = toast;
        ui.audioFeedback = canvas.gameObject.AddComponent<AudioSource>();
        ui.audioFeedback.playOnAwake = false;
        ui.notificationText = notification;
        ui.hudPanel = hud.gameObject;
        ui.pausePanel = pausePanel;
        ui.winPanel = winPanel;
        ui.winRestartButton = winRestart;
        ui.winMainMenuButton = winMenu;

        PauseMenu pause = canvas.gameObject.AddComponent<PauseMenu>();
        pause.resumeButton = resume;
        pause.restartButton = restart;
        pause.mainMenuButton = menu;
    }

    // =====================================================================
    //  UI HELPERS
    // =====================================================================

    private static Canvas MakeCanvas(string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private static void MakeEventSystem()
    {
        GameObject go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<MenuInput>();
#if ENABLE_INPUT_SYSTEM
        go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        // OnEnable assigns the default UI actions at runtime when none are serialized.
        // Leave the generated scene free of temporary InputActionAsset references.
#else
        go.AddComponent<StandaloneInputModule>();
#endif
    }

    private static Transform MakeEmptyUI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>());
        return go.transform;
    }

    private static GameObject MakePanel(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>());
        go.GetComponent<Image>().color = color;
        return go;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    /// <summary>Creates a text element. The anchor is a single point (for example (0,1) = top-left).</summary>
    private static Text MakeText(Transform parent, string name, string content, int fontSize, Color color,
        TextAnchor alignment, Vector2 anchor, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        Text text = go.AddComponent<Text>();
        text.font = uiFont;
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        go.AddComponent<Shadow>();   // small drop shadow keeps text readable
        return text;
    }

    private static Button MakeButton(Transform parent, string name, string label, Vector2 anchoredPosition)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(420f, 90f);

        Image image = go.GetComponent<Image>();
        bool primary = name == "StartButton" || name == "NextButton" || name == "ResumeButton";
        image.color = primary ? Hex("87F1FB") : Hex("48338C");
        var outline = go.AddComponent<Outline>();
        outline.effectColor = primary ? Hex("C9FFFF") : Hex("8570DA");
        outline.effectDistance = new Vector2(2,2);
        var colors = go.GetComponent<Button>().colors;
        colors.highlightedColor = new Color(1.25f,1.35f,1.4f);
        colors.colorMultiplier = 1.03f;
        go.GetComponent<Button>().colors = colors;
        go.GetComponent<Button>().targetGraphic = image;

        GameObject labelObject = new GameObject("Label", typeof(RectTransform));
        labelObject.transform.SetParent(go.transform, false);
        Stretch(labelObject.GetComponent<RectTransform>());
        Text text = labelObject.AddComponent<Text>();
        text.font = uiFont;
        text.text = label;
        text.fontSize = 36;
        text.color = primary ? Hex("141139") : Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;

        return go.GetComponent<Button>();
    }
}

/// <summary>Builds the project automatically the first time it is opened in Unity.</summary>
[InitializeOnLoad]
public static class CrystalEscapeAutoBuild
{
    static CrystalEscapeAutoBuild()
    {
        EditorApplication.delayCall += TryBuild;
    }

    private static void TryBuild()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += TryBuild;   // wait until Unity is idle
            return;
        }
        // Only bootstrap the uploaded source distribution. Never auto-replace an edited scene.
        if (File.Exists(CrystalEscapeBuilder.MenuScenePath) || File.Exists(CrystalEscapeBuilder.GameScenePath)) return;
        for (int i = 1; i <= Adventure.Final; i++)
            if (File.Exists(CrystalEscapeBuilder.ScenePath(i))) return;

        CrystalEscapeBuilder.BuildAll();
    }
}
