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
        Material ground = CreateMaterial(new Color(0.09f, 0.14f, 0.13f));
        Material building = CreateMaterial(new Color(0.25f, 0.3f, 0.36f));
        Material carPaint = CreateMaterial(new Color(0.04f, 0.72f, 0.95f));
        Material accent = CreateMaterial(new Color(1f, 0.47f, 0.12f));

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

        CreateBuildings(prototype.transform, building);

        GameObject raceObject = new GameObject("Prototype Race");
        raceObject.transform.SetParent(prototype.transform);
        PrototypeRaceManager raceManager =
            raceObject.AddComponent<PrototypeRaceManager>();
        PrototypeCareer career = raceObject.AddComponent<PrototypeCareer>();

        GameObject car = new GameObject("Player Car (placeholder)");
        car.transform.SetParent(prototype.transform);
        car.transform.position = new Vector3(-70f, 0.8f, -7f);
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
        AddCarDetails(car.transform, carPaint, asphalt, accent);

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
        AddCarDetails(rivalObject.transform, rivalPaint, asphalt, accent);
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

    private void CreateBuildings(Transform parent, Material material)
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
        }
    }

    private void AddCarDetails(
        Transform car,
        Material bodyMaterial,
        Material tireMaterial,
        Material highlightMaterial)
    {
        CreateVisualPart(car, new Vector3(0f, 0.55f, -0.1f),
            new Vector3(1.35f, 0.55f, 1.8f), bodyMaterial);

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

        CreateVisualPart(car, new Vector3(0f, 0.05f, 1.95f),
            new Vector3(1.4f, 0.14f, 0.12f), highlightMaterial);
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
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        if (shader == null)
        {
            Debug.LogError("No compatible shader was found for the prototype scene.");
            return null;
        }

        Material material = new Material(shader);
        material.color = color;
        runtimeMaterials.Add(material);
        return material;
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
