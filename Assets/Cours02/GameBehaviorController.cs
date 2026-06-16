using UnityEngine;
using TMPro;

public class GameBehaviorController : MonoBehaviour
{
    [Header("References")]
    public TMP_InputField inputField;
    public Renderer targetRenderer;
    public Transform followTarget;
    public TMP_Text statusText;
    public Light sceneLight;

    [Header("Movement settings")]
    public float moveSpeed = 0f;
    public float rotateSpeed = 50f;
    public float orbitDistance = 3f;

    private string currentMode = "default";
    private Vector3 startScale;
    private Color startColor = Color.white;
    private Color startLightColor = Color.white;
    private float startLightIntensity = 1f;
    private Transform shieldRoot;
    private Renderer[] shieldRenderers = new Renderer[0];

    void Start()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<Renderer>();

        startScale = transform.localScale;

        if (targetRenderer != null)
            startColor = targetRenderer.material.color;

        if (sceneLight != null)
        {
            startLightIntensity = sceneLight.intensity;
            startLightColor = sceneLight.color;
        }

        UpdateStatus("Ready. Describe the situation for the AI guard.");
    }

    void Update()
    {
        if (currentMode == "chase" && followTarget != null)
        {
            Vector3 direction = (followTarget.position - transform.position).normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;
        }
        else if (currentMode == "flee" && followTarget != null)
        {
            Vector3 direction = (transform.position - followTarget.position).normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;
        }
        else if (currentMode == "orbit" && followTarget != null)
        {
            transform.RotateAround(followTarget.position, Vector3.up, rotateSpeed * Time.deltaTime);
        }
        else if (currentMode == "beacon")
        {
            float pulse = 1f + Mathf.Sin(Time.time * 4f) * 0.25f;
            transform.localScale = startScale * pulse;
            transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
        }
        else if (currentMode == "scan")
        {
            float hover = Mathf.Sin(Time.time * 3f) * 0.15f;
            transform.localPosition += Vector3.up * hover * Time.deltaTime;
            transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
            SetColor(Color.Lerp(Color.cyan, Color.blue, (Mathf.Sin(Time.time * 5f) + 1f) * 0.5f));
        }
        else if (currentMode == "shield")
        {
            transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);

            if (shieldRoot != null)
                shieldRoot.Rotate(Vector3.up, 240f * Time.deltaTime, Space.Self);

            float glow = (Mathf.Sin(Time.time * 6f) + 1f) * 0.5f;
            foreach (Renderer renderer in shieldRenderers)
            {
                if (renderer != null)
                    renderer.material.color = Color.Lerp(Color.cyan, Color.yellow, glow);
            }
        }
        else if (currentMode == "overload")
        {
            float pulse = 1.2f + Mathf.Sin(Time.time * 12f) * 0.35f;
            transform.localScale = startScale * pulse;
            transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
            Color rainbow = Color.HSVToRGB(Mathf.Repeat(Time.time * 1.4f, 1f), 1f, 1f);
            SetColor(rainbow);
            SetLight(3.2f, rainbow);
        }
        else
        {
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
            transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
        }
    }

    public void ApplyBehavior()
    {
        string input = inputField.text.ToLower().Trim();

        ResetBehavior();

        if (input.Contains("fast"))
        {
            moveSpeed = 4f;
            rotateSpeed = 120f;
            SetColor(Color.yellow);
            currentMode = "fast";
        }
        else if (input.Contains("calm"))
        {
            moveSpeed = 0.5f;
            rotateSpeed = 20f;
            SetColor(Color.blue);
            currentMode = "calm";
        }
        else if (input.Contains("aggressive"))
        {
            moveSpeed = 5f;
            rotateSpeed = 180f;
            SetColor(Color.red);
            currentMode = "aggressive";
        }
        else if (input.Contains("chase"))
        {
            moveSpeed = 3f;
            rotateSpeed = 80f;
            SetColor(Color.red);
            currentMode = "chase";
        }
        else if (input.Contains("flee"))
        {
            moveSpeed = 3f;
            rotateSpeed = 80f;
            SetColor(Color.cyan);
            currentMode = "flee";
        }
        else if (input.Contains("orbit"))
        {
            moveSpeed = 0f;
            rotateSpeed = 60f;
            SetColor(Color.magenta);
            currentMode = "orbit";
        }
        else if (input.Contains("giant"))
        {
            moveSpeed = 0.8f;
            rotateSpeed = 25f;
            transform.localScale = startScale * 2f;
            SetColor(new Color(0.4f, 0.4f, 0.4f));
            currentMode = "giant";
        }
        else if (input.Contains("tiny"))
        {
            moveSpeed = 2.5f;
            rotateSpeed = 140f;
            transform.localScale = startScale * 0.5f;
            SetColor(Color.green);
            currentMode = "tiny";
        }
        else if (input.Contains("beacon"))
        {
            moveSpeed = 0f;
            rotateSpeed = 120f;
            SetColor(new Color(1f, 0.45f, 0f));
            SetLight(2.5f, new Color(1f, 0.75f, 0.35f));
            currentMode = "beacon";
        }
        else if (input.Contains("scan"))
        {
            moveSpeed = 0f;
            rotateSpeed = 180f;
            SetColor(Color.cyan);
            SetLight(2f, Color.cyan);
            currentMode = "scan";
        }
        else if (input.Contains("shield"))
        {
            moveSpeed = 0f;
            rotateSpeed = 60f;
            SetColor(Color.white);
            SetLight(2.4f, Color.cyan);
            ShowShield(true);
            currentMode = "shield";
        }
        else if (input.Contains("overload"))
        {
            moveSpeed = 0f;
            rotateSpeed = 420f;
            currentMode = "overload";
        }

        UpdateStatus("Current mode: " + currentMode);
    }

    void ResetBehavior()
    {
        moveSpeed = 1f;
        rotateSpeed = 50f;
        currentMode = "default";
        transform.localScale = startScale == Vector3.zero ? Vector3.one : startScale;
        SetColor(startColor);
        SetLight(startLightIntensity, startLightColor);
        ShowShield(false);
    }

    void SetColor(Color color)
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        if (renderers.Length == 0 && targetRenderer != null)
        {
            targetRenderer.material.color = color;
            return;
        }

        foreach (Renderer renderer in renderers)
        {
            if (renderer != null && renderer.enabled)
                renderer.material.color = color;
        }
    }

    void SetLight(float intensity, Color color)
    {
        if (sceneLight == null) return;

        sceneLight.intensity = intensity;
        sceneLight.color = color;
    }

    public void ApplyMode(string mode)
    {
        if (inputField != null)
            inputField.text = mode;

        ApplyBehavior();
    }

    public void UpdateStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }

    void ShowShield(bool visible)
    {
        if (visible && shieldRoot == null)
            CreateShield();

        if (shieldRoot != null)
            shieldRoot.gameObject.SetActive(visible);
    }

    void CreateShield()
    {
        GameObject root = new GameObject("SurpriseShield");
        root.transform.SetParent(transform, false);
        root.transform.localPosition = Vector3.zero;
        shieldRoot = root.transform;

        Vector3[] positions =
        {
            new Vector3(1.25f, 0.35f, 0f),
            new Vector3(-1.25f, 0.35f, 0f),
            new Vector3(0f, 0.35f, 1.25f),
            new Vector3(0f, 0.35f, -1.25f)
        };

        shieldRenderers = new Renderer[positions.Length];

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            orb.name = "ShieldOrb";
            orb.transform.SetParent(shieldRoot, false);
            orb.transform.localPosition = positions[i];
            orb.transform.localScale = Vector3.one * 0.22f;

            Collider collider = orb.GetComponent<Collider>();
            if (collider != null)
                Destroy(collider);

            Renderer renderer = orb.GetComponent<Renderer>();
            shieldRenderers[i] = renderer;
            renderer.material.color = Color.cyan;
        }
    }
}
