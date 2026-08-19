using System.Collections.Generic;
using UnityEngine;

public static class AtmosphericPlatformerBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        if (GameObject.Find("AtmosphericPlatformerRuntime") != null) return;
        var root = new GameObject("AtmosphericPlatformerRuntime");
        Object.DontDestroyOnLoad(root);
        root.AddComponent<AtmosphericWorldBuilder>();
    }
}

public sealed class AtmosphericWorldBuilder : MonoBehaviour
{
    private static readonly Color Ink = new Color(0.008f, 0.010f, 0.012f, 1f);
    private static readonly Color Charcoal = new Color(0.035f, 0.042f, 0.048f, 1f);
    private static readonly Color Haze = new Color(0.19f, 0.22f, 0.23f, 1f);
    private static readonly Color Pale = new Color(0.64f, 0.68f, 0.67f, 1f);
    private readonly List<GameObject> spawned = new List<GameObject>();
    private Sprite pixel;
    private Sprite fog;

    private void Start()
    {
        if (Object.FindFirstObjectByType<AtmosphericWorldBuilder>() != this) return;
        Build();
    }

    private void Build()
    {
        pixel = MakePixelSprite();
        fog = MakeFogSprite();
        BuildCamera();
        BuildBackdrop();
        BuildWorldGeometry();
        BuildPlayer();
        BuildAtmosphere();
    }

    private void BuildCamera()
    {
        var cameraObject = GameObject.Find("Main Camera") ?? new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 1.8f, -10f);
        var camera = cameraObject.GetComponent<Camera>() ?? cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5.2f;
        camera.backgroundColor = Ink;
        camera.clearFlags = CameraClearFlags.SolidColor;
        var follow = cameraObject.GetComponent<AtmosphericCamera>() ?? cameraObject.AddComponent<AtmosphericCamera>();
        follow.framingOffset = 2.25f;
        follow.target = null;
    }

    private void BuildBackdrop()
    {
        for (var i = 0; i < 8; i++)
        {
            var layer = MakeSprite("Atmosphere Layer " + i, new Vector3(0, 2.1f + i * 0.25f, 3.5f + i * 0.1f), new Vector2(42f, 12f), Color.Lerp(Ink, Haze, (i + 1) / 12f), -100 + i);
            layer.GetComponent<SpriteRenderer>().sprite = fog;
            var drift = layer.AddComponent<AtmosphericDrift>();
            drift.amplitude = 0.025f + i * 0.008f;
            drift.speed = 0.08f + i * 0.012f;
            drift.parallax = 0.03f + i * 0.018f;
        }
        for (var i = 0; i < 5; i++)
        {
            var ridge = MakeSprite("Distant Ridge " + i, new Vector3(i * 8f - 15f, -0.8f + (i % 2) * 0.4f, 2.4f), new Vector2(11f, 2.4f + (i % 3) * 0.8f), Color.Lerp(Charcoal, Haze, 0.3f), -20);
            ridge.transform.rotation = Quaternion.Euler(0, 0, (i % 2 == 0 ? 1 : -1) * 4f);
            var drift = ridge.AddComponent<AtmosphericDrift>();
            drift.amplitude = 0.12f + i * 0.03f;
            drift.speed = 0.035f + i * 0.006f;
            drift.parallax = 0.12f + i * 0.035f;
        }
        var openingHaze = MakeSprite("Opening Haze", new Vector3(-15.1f, 0.65f, 2.0f), new Vector2(5.5f, 6.1f), new Color(0.42f, 0.45f, 0.43f, 0.30f), -11);
        openingHaze.GetComponent<SpriteRenderer>().sprite = fog;
        var openingDrift = openingHaze.AddComponent<AtmosphericDrift>();
        openingDrift.amplitude = 0.16f;
        openingDrift.speed = 0.07f;
        openingDrift.parallax = 0.15f;
        var farLight = MakeSprite("Far Light Shaft", new Vector3(9f, 3.2f, 1.8f), new Vector2(3.8f, 9.5f), new Color(0.52f, 0.56f, 0.55f, 0.10f), -10);
        farLight.GetComponent<SpriteRenderer>().sprite = fog;
        var farLightTwo = MakeSprite("Far Light Shaft 2", new Vector3(-7f, 2.9f, 1.9f), new Vector2(2.4f, 8.0f), new Color(0.68f, 0.70f, 0.67f, 0.07f), -9);
        farLightTwo.GetComponent<SpriteRenderer>().sprite = fog;
    }

    private void BuildWorldGeometry()
    {
        Platform("Ground", new Vector2(0, -2.55f), new Vector2(34f, 1.2f), Ink);
        Platform("Starting Shelf", new Vector2(-15.3f, -1.62f), new Vector2(4.4f, 0.38f), Charcoal);
        Platform("Bank", new Vector2(-10.2f, -1.75f), new Vector2(7f, 0.5f), Charcoal);
        Platform("Beam", new Vector2(-2.4f, -0.65f), new Vector2(4.4f, 0.28f), Ink);
        Platform("Upper Shelf", new Vector2(4.8f, 0.35f), new Vector2(3.4f, 0.35f), Ink);
        Platform("Final Ledge", new Vector2(10.5f, 1.15f), new Vector2(5.2f, 0.45f), Ink);
        Platform("Bridge", new Vector2(1.5f, -1.55f), new Vector2(5.7f, 0.22f), Ink);
        Spikes(new Vector2(-5.4f, -1.15f), 5, 0.6f);
        Spikes(new Vector2(7.3f, -1.15f), 4, 0.6f);
        MakeSprite("Industrial Tower", new Vector3(-9.6f, 1.4f, 1f), new Vector2(1.1f, 8f), Ink, -5);
        MakeSprite("Tower Crossbeam", new Vector3(-8.3f, 3.2f, 1f), new Vector2(4.2f, 0.22f), Ink, -5);
        MakeSprite("Hanging Counterweight", new Vector3(-7.1f, 1.4f, 0.8f), new Vector2(0.5f, 2.0f), Ink, -4);
        MakeSprite("Root", new Vector3(3.3f, 3.4f, 0.8f), new Vector2(0.45f, 7f), Ink, -4).transform.rotation = Quaternion.Euler(0, 0, -24f);
        MakeSprite("Root Branch", new Vector3(5.0f, 2.5f, 0.8f), new Vector2(3.4f, 0.3f), Ink, -4).transform.rotation = Quaternion.Euler(0, 0, -18f);
        BuildChain(new Vector2(8.2f, 4.1f), 7);
    }

    private void BuildPlayer()
    {
        var player = new GameObject("Player");
        var spawnPosition = new Vector3(-15.25f, -0.72f, -1f);
        player.transform.position = spawnPosition;
        var collider = player.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(0.48f, 1.25f);
        var rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3.8f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        var body = player.AddComponent<PlayerController2D>();
        body.groundMask = LayerMask.GetMask("Default");
        body.respawnPosition = spawnPosition;
        body.presentation = BuildPlayerPresentation(player.transform, rb);
        var camera = Camera.main.GetComponent<AtmosphericCamera>();
        camera.target = player.transform;
    }

    private PlayerSilhouetteAnimator BuildPlayerPresentation(Transform player, Rigidbody2D body)
    {
        CreateVisualPart("Player Backlight", player, MakeGlowSprite(), new Vector2(0f, 0.16f), new Vector2(1.75f, 2.2f), new Color(0.50f, 0.54f, 0.51f, 0.16f), 35);
        var rig = new GameObject("Player Visual Rig").transform;
        rig.SetParent(player, false);

        var backArm = CreateLimb("Back Arm", rig, new Vector2(-0.17f, 0.25f), 0.075f, 0.44f, 41);
        var backLeg = CreateLimb("Back Leg", rig, new Vector2(-0.095f, -0.18f), 0.09f, 0.58f, 41);
        var torso = CreateVisualPart("Player Torso", rig, pixel, new Vector2(0f, 0.08f), new Vector2(0.31f, 0.60f), Ink, 43);
        var head = CreateVisualPart("Player Head", rig, MakeCircleSprite(), new Vector2(0f, 0.50f), new Vector2(0.37f, 0.37f), Ink, 44);
        var frontLeg = CreateLimb("Front Leg", rig, new Vector2(0.095f, -0.18f), 0.095f, 0.58f, 44);
        var frontArm = CreateLimb("Front Arm", rig, new Vector2(0.17f, 0.25f), 0.08f, 0.44f, 45);
        var eye = CreateVisualPart("Player Eye", head, pixel, new Vector2(0.105f, 0.015f), new Vector2(0.062f, 0.062f), Pale, 46);

        var animator = player.gameObject.AddComponent<PlayerSilhouetteAnimator>();
        animator.body = body;
        animator.rig = rig;
        animator.torso = torso;
        animator.head = head;
        animator.backArm = backArm;
        animator.frontArm = frontArm;
        animator.backLeg = backLeg;
        animator.frontLeg = frontLeg;
        animator.eye = eye;
        return animator;
    }

    private void BuildAtmosphere()
    {
        for (var i = 0; i < 32; i++)
        {
            var particle = MakeSprite("Drifting Dust", new Vector3(-16f + (i * 3.17f) % 30f, -1.5f + (i * 1.71f) % 7f, -0.4f), new Vector2(0.025f + (i % 3) * 0.02f, 0.025f + (i % 3) * 0.02f), new Color(0.72f, 0.75f, 0.72f, 0.17f), 12);
            var drift = particle.AddComponent<AtmosphericDrift>();
            drift.amplitude = 0.18f + (i % 4) * 0.08f;
            drift.speed = 0.15f + (i % 5) * 0.07f;
            drift.parallax = 0.22f + (i % 3) * 0.08f;
        }
        for (var i = 0; i < 16; i++)
        {
            var grass = MakeSprite("Grass", new Vector3(-15f + i * 1.9f, -1.95f, -0.7f), new Vector2(0.05f, 0.8f + (i % 3) * 0.2f), Ink, 5);
            grass.transform.rotation = Quaternion.Euler(0, 0, -10f + (i % 4) * 6f);
            var drift = grass.AddComponent<AtmosphericDrift>();
            drift.amplitude = 3f;
            drift.speed = 0.55f + (i % 3) * 0.1f;
            drift.parallax = 0.70f;
        }
        var waterGlow = MakeSprite("Water Glow", new Vector3(-8.5f, -1.6f, 0.2f), new Vector2(13f, 0.18f), new Color(0.7f, 0.74f, 0.71f, 0.18f), 3);
        waterGlow.GetComponent<SpriteRenderer>().sprite = fog;
        var waterDrift = waterGlow.AddComponent<AtmosphericDrift>();
        waterDrift.amplitude = 0.12f;
        waterDrift.speed = 0.09f;
        waterDrift.parallax = 0.3f;
    }

    private void BuildChain(Vector2 top, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var link = MakeSprite("Chain Link", new Vector3(top.x, top.y - i * 0.42f, -0.2f), new Vector2(0.09f, 0.34f), Charcoal, 5);
            link.transform.rotation = Quaternion.Euler(0, 0, i % 2 == 0 ? 18f : -18f);
            var drift = link.AddComponent<AtmosphericDrift>();
            drift.amplitude = 2f + i * 0.15f;
            drift.speed = 0.7f;
            drift.parallax = 0.45f;
        }
    }

    private void Spikes(Vector2 position, int count, float spacing)
    {
        for (var i = 0; i < count; i++)
        {
            var spike = MakeSprite("Hazard Spike", position + new Vector2(i * spacing, 0.22f), new Vector2(0.32f, 0.52f), Ink, 20);
            spike.transform.rotation = Quaternion.Euler(0, 0, 45f);
            var hazard = spike.AddComponent<Hazard2D>();
            hazard.size = new Vector2(0.42f, 0.4f);
        }
    }

    private void Platform(string name, Vector2 position, Vector2 size, Color color)
    {
        var platform = MakeSprite(name, new Vector3(position.x, position.y, 0), size, color, 10);
        var collider = platform.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;
    }

    private GameObject MakeSprite(string name, Vector3 position, Vector2 scale, Color color, int order = 0)
    {
        var obj = new GameObject(name);
        obj.transform.position = position;
        obj.transform.localScale = new Vector3(scale.x, scale.y, 1f);
        var renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = pixel;
        renderer.color = color;
        renderer.sortingOrder = order;
        spawned.Add(obj);
        return obj;
    }

    private Transform CreateVisualPart(string name, Transform parent, Sprite sprite, Vector2 localPosition, Vector2 scale, Color color, int order)
    {
        var part = MakeSprite(name, Vector3.zero, scale, color, order);
        part.GetComponent<SpriteRenderer>().sprite = sprite;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        return part.transform;
    }

    private Transform CreateLimb(string name, Transform parent, Vector2 pivotPosition, float width, float length, int order)
    {
        var pivot = new GameObject(name + " Pivot").transform;
        pivot.SetParent(parent, false);
        pivot.localPosition = pivotPosition;
        CreateVisualPart(name, pivot, pixel, new Vector2(0f, -length * 0.5f), new Vector2(width, length), Ink, order);
        return pivot;
    }

    private Sprite MakePixelSprite()
    {
        var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.name = "Procedural Pixel";
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        texture.filterMode = FilterMode.Bilinear;
        return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }

    private Sprite MakeFogSprite()
    {
        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = "Procedural Soft Fog";
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var nx = Mathf.Abs((x - (size - 1) * 0.5f) / (size * 0.5f));
                var ny = Mathf.Abs((y - (size - 1) * 0.5f) / (size * 0.5f));
                var horizontalFade = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(1f - nx * nx * nx));
                var verticalFade = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(1f - ny * ny));
                var grain = 0.92f + Mathf.Sin(x * 1.91f + y * 0.71f) * 0.035f + Mathf.Sin(x * 0.37f - y * 1.27f) * 0.025f;
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, horizontalFade * verticalFade * grain));
            }
        }
        texture.Apply();
        texture.filterMode = FilterMode.Bilinear;
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private Sprite MakeCircleSprite()
    {
        const int size = 32;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = "Procedural Character Head";
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var dx = x - (size - 1) * 0.5f;
                var dy = y - (size - 1) * 0.5f;
                var radius = size * 0.5f - 1f;
                texture.SetPixel(x, y, dx * dx + dy * dy <= radius * radius ? Color.white : Color.clear);
            }
        }
        texture.Apply();
        texture.filterMode = FilterMode.Bilinear;
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private Sprite MakeGlowSprite()
    {
        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = "Procedural Player Backlight";
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var dx = (x - (size - 1) * 0.5f) / (size * 0.5f);
                var dy = (y - (size - 1) * 0.5f) / (size * 0.5f);
                var falloff = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, falloff * falloff * 0.72f));
            }
        }
        texture.Apply();
        texture.filterMode = FilterMode.Bilinear;
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}

public sealed class AtmosphericDrift : MonoBehaviour
{
    public float amplitude = 0.1f;
    public float speed = 0.2f;
    [Range(0f, 1f)] public float parallax;
    private Quaternion baseRotation;
    private Vector3 basePosition;
    private Transform cameraTransform;
    private Vector3 cameraStartPosition;
    private float phaseOffset;

    private void Awake()
    {
        basePosition = transform.position;
        baseRotation = transform.rotation;
        phaseOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Start()
    {
        var activeCamera = Camera.main;
        if (activeCamera == null) return;
        cameraTransform = activeCamera.transform;
        cameraStartPosition = cameraTransform.position;
    }

    private void Update()
    {
        var phase = Time.time * speed + phaseOffset;
        var cameraOffset = cameraTransform != null ? cameraTransform.position - cameraStartPosition : Vector3.zero;
        cameraOffset.z = 0f;
        var driftOffset = new Vector3(Mathf.Sin(phase) * amplitude * 0.04f, Mathf.Cos(phase * 0.73f) * amplitude * 0.035f, 0);
        transform.position = basePosition + cameraOffset * parallax + driftOffset;
        transform.rotation = baseRotation * Quaternion.Euler(0, 0, Mathf.Sin(phase) * amplitude);
    }
}

public sealed class Hazard2D : MonoBehaviour
{
    public Vector2 size = new Vector2(0.4f, 0.4f);

    private void Start()
    {
        var collider = gameObject.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = size;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerController2D>();
        if (player != null) player.Kill();
    }
}
