using System.Collections.Generic;
using UnityEngine;

public sealed class PrototypeBootstrap : MonoBehaviour
{
    private readonly List<Material> runtimeMaterials = new List<Material>();

    private void Start()
    {
        if (FindObjectOfType<PrototypeRaceManager>() != null)
        {
            return;
        }

        GameObject prototype = new GameObject("Neon Run Prototype");
        Material asphalt = CreateMaterial(new Color(0.13f, 0.15f, 0.18f));
        Material tireRubber = CreateMaterial(new Color(0.035f, 0.045f, 0.055f));
        Material ground = CreateMaterial(new Color(0.09f, 0.14f, 0.13f));
        Material building = CreateMaterial(new Color(0.25f, 0.3f, 0.36f));
        Material glass = CreateMaterial(new Color(0.025f, 0.09f, 0.13f));
        Material windows = CreateMaterial(new Color(0.05f, 0.32f, 0.42f));
        Material carPaint = CreateMaterial(new Color(0.04f, 0.72f, 0.95f));
        Material accent = CreateMaterial(new Color(1f, 0.47f, 0.12f));
        Material headlights = CreateMaterial(new Color(0.84f, 0.94f, 1f));
        Material tailLights = CreateMaterial(new Color(0.82f, 0.06f, 0.08f));
        Material roadMarking = CreateMaterial(new Color(0.76f, 0.81f, 0.81f));
        ApplyTexture(asphalt, "Textures/asphalt_tile", new Vector2(12f, 12f));
        ApplyTexture(windows, "Textures/city_facade", Vector2.one);
        SetSurface(asphalt, 0.04f, 0.28f);
        SetSurface(tireRubber, 0.08f, 0.42f);
        SetSurface(carPaint, 0.72f, 0.72f);
        SetSurface(glass, 0.48f, 0.82f);
        SetEmission(headlights, new Color(0.55f, 0.75f, 1f));
        SetEmission(tailLights, new Color(0.65f, 0.025f, 0.02f));
        SetEmission(windows, new Color(0.04f, 0.22f, 0.3f));
        SetEmission(accent, new Color(0.9f, 0.18f, 0.025f));

        CreateBox(
            "Ground",
            new Vector3(0f, -0.22f, 0f),
            new Vector3(280f, 0.2f, 280f),
            Quaternion.identity,
            ground,
            prototype.transform,
            true);

        CreateBox("West road", new Vector3(-70f, -0.08f, 0f),
            new Vector3(14f, 0.12f, 140f), Quaternion.identity,
            asphalt, prototype.transform, true);
        CreateBox("North road", new Vector3(0f, -0.08f, 70f),
            new Vector3(140f, 0.12f, 14f), Quaternion.identity,
            asphalt, prototype.transform, true);
        CreateBox("East road", new Vector3(70f, -0.08f, 0f),
            new Vector3(14f, 0.12f, 140f), Quaternion.identity,
            asphalt, prototype.transform, true);
        CreateBox("South road", new Vector3(0f, -0.08f, -70f),
            new Vector3(140f, 0.12f, 14f), Quaternion.identity,
            asphalt, prototype.transform, true);

        CreateRoadMarkings(prototype.transform, roadMarking);
        CreateStreetLights(prototype.transform, accent, headlights);
        CreateBuildings(prototype.transform, building, windows);

        GameObject raceObject = new GameObject("Prototype Race");
        raceObject.transform.SetParent(prototype.transform);
        PrototypeRaceManager raceManager =
            raceObject.AddComponent<PrototypeRaceManager>();
        PrototypeCareer career = raceObject.AddComponent<PrototypeCareer>();

        GameObject car = new GameObject("Player Car (placeholder)");
        car.transform.SetParent(prototype.transform);
        car.transform.position = new Vector3(-70f, 0.38f, -7f);
        BoxCollider carCollider = car.AddComponent<BoxCollider>();
        carCollider.size = new Vector3(1.9f, 0.8f, 4.1f);
        Rigidbody body = car.AddComponent<Rigidbody>();
        body.mass = 1250f;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        ArcadeCarController controller = car.AddComponent<ArcadeCarController>();
        Renderer paintRenderer = CreateVisualPart(
            car.transform,
            Vector3.zero,
            new Vector3(1.9f, 0.8f, 4.1f),
            carPaint);
        paintRenderer.sharedMaterial.color = career.CurrentPaint;
        AddCarDetails(car.transform, carPaint, tireRubber, glass, headlights, tailLights, accent);
        car.AddComponent<PrototypeAudio>();

        GameObject rivalObject = new GameObject("Rival Car (placeholder)");
        rivalObject.transform.SetParent(prototype.transform);
        Vector3 rivalStart = new Vector3(-70f, 0.38f, -23f);
        rivalObject.transform.position = rivalStart;
        Material rivalPaint = CreateMaterial(new Color(0.94f, 0.18f, 0.22f));
        CreateVisualPart(
            rivalObject.transform,
            Vector3.zero,
            new Vector3(1.9f, 0.8f, 4.1f),
            rivalPaint);
        SetSurface(rivalPaint, 0.68f, 0.7f);
        AddCarDetails(rivalObject.transform, rivalPaint, tireRubber, glass, headlights, tailLights, accent);
        PrototypeRival rival = rivalObject.AddComponent<PrototypeRival>();
        rival.Initialize(
            rivalStart,
            new[]
            {
                new Vector3(-70f, 0.38f, 66f),
                new Vector3(-66f, 0.38f, 70f),
                new Vector3(66f, 0.38f, 70f),
                new Vector3(70f, 0.38f, 66f),
                new Vector3(70f, 0.38f, -66f),
                new Vector3(66f, 0.38f, -70f),
                new Vector3(-66f, 0.38f, -70f),
                new Vector3(-70f, 0.38f, -66f),
                new Vector3(-70f, 0.38f, 66f)
            });

        AddCheckpoint(
            "Checkpoint 1",
            new Vector3(-70f, 0f, 34f),
            Quaternion.identity,
            0,
            raceManager,
            prototype.transform,
            accent);
        AddCheckpoint(
            "Checkpoint 2",
            new Vector3(34f, 0f, 70f),
            Quaternion.Euler(0f, 90f, 0f),
            1,
            raceManager,
            prototype.transform,
            accent);
        AddCheckpoint(
            "Checkpoint 3",
            new Vector3(70f, 0f, -34f),
            Quaternion.Euler(0f, 180f, 0f),
            2,
            raceManager,
            prototype.transform,
            accent);
        AddCheckpoint(
            "Checkpoint 4",
            new Vector3(-34f, 0f, -70f),
            Quaternion.Euler(0f, 270f, 0f),
            3,
            raceManager,
            prototype.transform,
            accent);
        AddCheckpoint(
            "Finish",
            new Vector3(-70f, 0f, 0f),
            Quaternion.identity,
            4,
            raceManager,
            prototype.transform,
            carPaint);
        controller.SetUpgradeLevels(
            career.EngineLevel,
            career.HandlingLevel,
            career.BoostLevel);
        raceManager.Initialize(controller, 5, career, rival);
        PrototypeMenu menu = raceObject.AddComponent<PrototypeMenu>();
        menu.Initialize(raceManager, career, controller, paintRenderer);
        raceObject.AddComponent<PrototypeMusic>();

        SetupCamera(car.transform);
        SetupLighting();
    }

    private void AddCheckpoint(
        string checkpointName,
        Vector3 position,
        Quaternion rotation,
        int order,
        PrototypeRaceManager raceManager,
        Transform parent,
        Material gateMaterial)
    {
        GameObject gate = new GameObject(checkpointName);
        gate.transform.SetParent(parent);
        gate.transform.SetPositionAndRotation(position, rotation);

        BoxCollider trigger = gate.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(14f, 4f, 2f);
        RaceCheckpoint checkpoint = gate.AddComponent<RaceCheckpoint>();
        checkpoint.Initialize(order, raceManager);

        CreateVisualPart(gate.transform, new Vector3(-7f, 2f, 0f),
            new Vector3(0.45f, 4f, 0.45f), gateMaterial);
        CreateVisualPart(gate.transform, new Vector3(7f, 2f, 0f),
            new Vector3(0.45f, 4f, 0.45f), gateMaterial);
    }

    private void CreateBuildings(
        Transform parent,
        Material material,
        Material windowMaterial)
    {
        Vector3[] positions =
        {
            new Vector3(-38f, 0f, -38f),
            new Vector3(-18f, 0f, -40f),
            new Vector3(18f, 0f, -40f),
            new Vector3(40f, 0f, -38f),
            new Vector3(-40f, 0f, 18f),
            new Vector3(-38f, 0f, 40f),
            new Vector3(38f, 0f, 18f),
            new Vector3(40f, 0f, 40f),
            new Vector3(-105f, 0f, 35f),
            new Vector3(105f, 0f, -35f),
            new Vector3(28f, 0f, 105f),
            new Vector3(-28f, 0f, -105f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            float width = 9f + (i % 3) * 3f;
            float height = 12f + (i % 4) * 5f;
            CreateBox(
                $"Placeholder building {i + 1}",
                positions[i] + Vector3.up * (height * 0.5f),
                new Vector3(width, height, width),
                Quaternion.identity,
                material,
                parent,
                true);
            CreateBox(
                $"Building front windows {i + 1}",
                positions[i] + new Vector3(0f, height * 0.55f, width * 0.5f + 0.04f),
                new Vector3(width - 2f, height - 4f, 0.08f),
                Quaternion.identity,
                windowMaterial,
                parent,
                false);
            CreateBox(
                $"Building side windows {i + 1}",
                positions[i] + new Vector3(width * 0.5f + 0.04f, height * 0.55f, 0f),
                new Vector3(0.08f, height - 4f, width - 2f),
                Quaternion.identity,
                windowMaterial,
                parent,
                false);
        }
    }

    private void AddCarDetails(
        Transform car,
        Material bodyMaterial,
        Material tireMaterial,
        Material glassMaterial,
        Material headlightMaterial,
        Material tailLightMaterial,
        Material highlightMaterial)
    {
        CreateVisualPart(car, new Vector3(0f, 0.22f, 0.95f),
            new Vector3(1.72f, 0.25f, 1.55f), bodyMaterial);
        CreateVisualPart(car, new Vector3(0f, 0.55f, -0.05f),
            new Vector3(1.35f, 0.58f, 1.65f), glassMaterial);
        CreateVisualPart(car, new Vector3(0f, 0.88f, -0.08f),
            new Vector3(1.18f, 0.12f, 0.92f), bodyMaterial);
        CreateVisualPart(car, new Vector3(0f, -0.16f, 0f),
            new Vector3(1.48f, 0.16f, 3.5f), tireMaterial);
        CreateVisualPart(car, new Vector3(0f, -0.05f, 2.03f),
            new Vector3(0.9f, 0.16f, 0.12f), tireMaterial);
        CreateVisualPart(car, new Vector3(0f, -0.08f, -2.04f),
            new Vector3(1.45f, 0.19f, 0.15f), tireMaterial);

        CreateVisualPart(car, new Vector3(-0.57f, 0.19f, 2.08f),
            new Vector3(0.45f, 0.16f, 0.1f), headlightMaterial);
        CreateVisualPart(car, new Vector3(0.57f, 0.19f, 2.08f),
            new Vector3(0.45f, 0.16f, 0.1f), headlightMaterial);
        CreateVisualPart(car, new Vector3(-0.58f, 0.16f, -2.08f),
            new Vector3(0.42f, 0.17f, 0.1f), tailLightMaterial);
        CreateVisualPart(car, new Vector3(0.58f, 0.16f, -2.08f),
            new Vector3(0.42f, 0.17f, 0.1f), tailLightMaterial);

        Vector3[] wheelPositions =
        {
            new Vector3(-0.96f, -0.2f, 1.25f),
            new Vector3(0.96f, -0.2f, 1.25f),
            new Vector3(-0.96f, -0.2f, -1.25f),
            new Vector3(0.96f, -0.2f, -1.25f)
        };

        for (int i = 0; i < wheelPositions.Length; i++)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = $"Placeholder wheel {i + 1}";
            wheel.transform.SetParent(car, false);
            wheel.transform.localPosition = wheelPositions[i];
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.26f, 0.2f, 0.26f);
            wheel.GetComponent<Renderer>().sharedMaterial = tireMaterial;
            wheel.GetComponent<Collider>().enabled = false;
        }

        CreateVisualPart(car, new Vector3(-0.95f, 0.02f, -0.15f),
            new Vector3(0.12f, 0.18f, 2.5f), highlightMaterial);
        CreateVisualPart(car, new Vector3(0.95f, 0.02f, -0.15f),
            new Vector3(0.12f, 0.18f, 2.5f), highlightMaterial);
        CreateVisualPart(car, new Vector3(0f, 0.58f, -1.72f),
            new Vector3(1.55f, 0.1f, 0.22f), bodyMaterial);
        CreateVisualPart(car, new Vector3(-0.55f, 0.43f, -1.68f),
            new Vector3(0.1f, 0.34f, 0.12f), bodyMaterial);
        CreateVisualPart(car, new Vector3(0.55f, 0.43f, -1.68f),
            new Vector3(0.1f, 0.34f, 0.12f), bodyMaterial);
    }

    private void CreateRoadMarkings(Transform parent, Material markingMaterial)
    {
        for (int offset = -56; offset <= 56; offset += 16)
        {
            CreateBox(
                "West lane marker",
                new Vector3(-70f, -0.005f, offset),
                new Vector3(0.18f, 0.025f, 6f),
                Quaternion.identity,
                markingMaterial,
                parent,
                false);
            CreateBox(
                "East lane marker",
                new Vector3(70f, -0.005f, offset),
                new Vector3(0.18f, 0.025f, 6f),
                Quaternion.identity,
                markingMaterial,
                parent,
                false);
            CreateBox(
                "North lane marker",
                new Vector3(offset, -0.005f, 70f),
                new Vector3(0.18f, 0.025f, 6f),
                Quaternion.Euler(0f, 90f, 0f),
                markingMaterial,
                parent,
                false);
            CreateBox(
                "South lane marker",
                new Vector3(offset, -0.005f, -70f),
                new Vector3(0.18f, 0.025f, 6f),
                Quaternion.Euler(0f, 90f, 0f),
                markingMaterial,
                parent,
                false);
        }
    }

    private void CreateStreetLights(
        Transform parent,
        Material poleMaterial,
        Material lampMaterial)
    {
        Vector3[] positions =
        {
            new Vector3(-60f, 0f, 60f),
            new Vector3(60f, 0f, 60f),
            new Vector3(60f, 0f, -60f),
            new Vector3(-60f, 0f, -60f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            CreateBox(
                $"Street light pole {i + 1}",
                positions[i] + Vector3.up * 3f,
                new Vector3(0.18f, 6f, 0.18f),
                Quaternion.identity,
                poleMaterial,
                parent,
                false);
            CreateBox(
                $"Street light arm {i + 1}",
                positions[i] + new Vector3(0.8f, 5.85f, 0f),
                new Vector3(1.6f, 0.16f, 0.16f),
                Quaternion.identity,
                poleMaterial,
                parent,
                false);
            CreateBox(
                $"Street light fixture {i + 1}",
                positions[i] + new Vector3(1.45f, 5.7f, 0f),
                new Vector3(0.55f, 0.2f, 0.48f),
                Quaternion.identity,
                lampMaterial,
                parent,
                false);
        }
    }

    private static void SetEmission(Material material, Color color)
    {
        if (material == null || !material.HasProperty("_EmissionColor"))
        {
            return;
        }

        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", color * 1.6f);
    }

    private static Renderer CreateVisualPart(
        Transform parent,
        Vector3 localPosition,
        Vector3 localScale,
        Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        part.GetComponent<Collider>().enabled = false;
        return renderer;
    }

    private static GameObject CreateBox(
        string objectName,
        Vector3 position,
        Vector3 scale,
        Quaternion rotation,
        Material material,
        Transform parent,
        bool hasCollider)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = objectName;
        box.transform.SetParent(parent);
        box.transform.SetPositionAndRotation(position, rotation);
        box.transform.localScale = scale;
        box.GetComponent<Renderer>().sharedMaterial = material;
        box.GetComponent<Collider>().enabled = hasCollider;
        return box;
    }

    private Material CreateMaterial(Color color)
    {
        Material template = Resources.Load<Material>("Materials/NeonRunStandard");
        Material material;
        if (template != null)
        {
            material = new Material(template);
        }
        else
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null)
            {
                throw new System.InvalidOperationException(
                    "Unity's Standard shader is unavailable. Run Neon Run project setup.");
            }

            material = new Material(shader);
        }

        material.color = color;
        SetSurface(material, 0.08f, 0.36f);
        runtimeMaterials.Add(material);
        return material;
    }

    private void ApplyTexture(Material material, string resourcePath, Vector2 tiling)
    {
        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
        {
            Debug.LogError($"Missing visual asset at Resources/{resourcePath}.");
            return;
        }

        material.mainTexture = texture;
        material.mainTextureScale = tiling;
    }

    private static void SetSurface(Material material, float metallic, float smoothness)
    {
        if (material == null)
        {
            return;
        }

        if (material.HasProperty("_Metallic"))
        {
            material.SetFloat("_Metallic", metallic);
        }

        if (material.HasProperty("_Smoothness"))
        {
            material.SetFloat("_Smoothness", smoothness);
        }
    }

    private static void SetupCamera(Transform target)
    {
        Camera camera = Camera.main;
        if (camera == null)
        {
            GameObject cameraObject = new GameObject("Prototype Camera");
            cameraObject.tag = "MainCamera";
            camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }

        PrototypeCamera followCamera = camera.GetComponent<PrototypeCamera>();
        if (followCamera == null)
        {
            followCamera = camera.gameObject.AddComponent<PrototypeCamera>();
        }

        if (camera.GetComponent<AudioListener>() == null)
        {
            camera.gameObject.AddComponent<AudioListener>();
        }

        camera.fieldOfView = 62f;
        camera.farClipPlane = 350f;
        followCamera.SetTarget(target);
    }

    private static void SetupLighting()
    {
        if (FindObjectOfType<Light>() != null)
        {
            return;
        }

        GameObject lightObject = new GameObject("Prototype Sun");
        Light sun = lightObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        lightObject.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
    }

    private void OnDestroy()
    {
        for (int i = 0; i < runtimeMaterials.Count; i++)
        {
            Destroy(runtimeMaterials[i]);
        }

        runtimeMaterials.Clear();
    }
}
