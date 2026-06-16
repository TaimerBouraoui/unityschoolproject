using UnityEngine;

[ExecuteAlways]
public class DroneVisualBuilder : MonoBehaviour
{
    const string GeneratedPrefix = "GeneratedDrone_";

    public Material bodyMaterial;
    public Material rotorMaterial;

    void OnEnable()
    {
        BuildDrone();
    }

    void Awake()
    {
        BuildDrone();
    }

    void Update()
    {
        SpinRotors();
    }

    public void BuildDrone()
    {
        ClearGeneratedParts();

        Renderer baseRenderer = GetComponent<Renderer>();
        if (baseRenderer != null)
            baseRenderer.enabled = false;

        CreatePart("Body", PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(1.2f, 0.25f, 0.75f), BodyMaterial());
        CreatePart("Nose", PrimitiveType.Cube, new Vector3(0f, 0.02f, 0.48f), new Vector3(0.45f, 0.18f, 0.25f), BodyMaterial());

        CreatePart("ArmFront", PrimitiveType.Cube, new Vector3(0f, 0f, 0.78f), new Vector3(1.85f, 0.08f, 0.08f), BodyMaterial());
        CreatePart("ArmBack", PrimitiveType.Cube, new Vector3(0f, 0f, -0.78f), new Vector3(1.85f, 0.08f, 0.08f), BodyMaterial());
        CreatePart("ArmLeft", PrimitiveType.Cube, new Vector3(-0.78f, 0f, 0f), new Vector3(0.08f, 0.08f, 1.85f), BodyMaterial());
        CreatePart("ArmRight", PrimitiveType.Cube, new Vector3(0.78f, 0f, 0f), new Vector3(0.08f, 0.08f, 1.85f), BodyMaterial());

        CreateRotor(new Vector3(-0.95f, 0.1f, 0.95f));
        CreateRotor(new Vector3(0.95f, 0.1f, 0.95f));
        CreateRotor(new Vector3(-0.95f, 0.1f, -0.95f));
        CreateRotor(new Vector3(0.95f, 0.1f, -0.95f));
    }

    void CreateRotor(Vector3 position)
    {
        CreatePart("RotorHub", PrimitiveType.Cylinder, position, new Vector3(0.18f, 0.04f, 0.18f), RotorMaterial());
        CreatePart("RotorBladeA", PrimitiveType.Cube, position + Vector3.up * 0.05f, new Vector3(0.75f, 0.025f, 0.08f), RotorMaterial());
        CreatePart("RotorBladeB", PrimitiveType.Cube, position + Vector3.up * 0.055f, new Vector3(0.08f, 0.025f, 0.75f), RotorMaterial());
    }

    GameObject CreatePart(string partName, PrimitiveType primitive, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(primitive);
        part.name = GeneratedPrefix + partName;
        part.transform.SetParent(transform, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;

        Collider collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            if (Application.isPlaying)
                Destroy(collider);
            else
                DestroyImmediate(collider);
        }

        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null)
            renderer.sharedMaterial = material;

        return part;
    }

    Material BodyMaterial()
    {
        if (bodyMaterial != null)
            return bodyMaterial;

        Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.color = new Color(0.18f, 0.28f, 0.36f);
        bodyMaterial = material;
        return material;
    }

    Material RotorMaterial()
    {
        if (rotorMaterial != null)
            return rotorMaterial;

        Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.color = new Color(0.03f, 0.04f, 0.05f);
        rotorMaterial = material;
        return material;
    }

    void SpinRotors()
    {
        if (!Application.isPlaying) return;

        foreach (Transform child in transform)
        {
            if (child.name.Contains("RotorBlade"))
                child.Rotate(Vector3.up, 900f * Time.deltaTime, Space.Self);
        }
    }

    void ClearGeneratedParts()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (!child.name.StartsWith(GeneratedPrefix)) continue;

            if (Application.isPlaying)
                Destroy(child.gameObject);
            else
                DestroyImmediate(child.gameObject);
        }
    }
}
