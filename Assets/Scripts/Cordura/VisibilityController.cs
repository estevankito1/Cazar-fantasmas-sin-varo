using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VisibilityController : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Camera playerCamera;
    public Image maskImage;

    [Header("UI - Cordura")]
    public Slider corduraBar;
    public TMP_Text corduraText;

    [Header("Cordura")]
    [Range(0, 10)]
    public int cordura = 10;

    public static int corduraPersistente = 10;

    private static VisibilityController instance;

    [Header("Visibility Settings")]
    public float maxRadius = 0.35f;
    public float edgeSoftness = 0.03f;

    private Material runtimeMaterial;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        cordura = corduraPersistente;

        if (maskImage == null || maskImage.material == null)
        {
            Debug.LogError("Falta asignar Mask Image o su material.");
            return;
        }

        runtimeMaterial = new Material(maskImage.material);
        maskImage.material = runtimeMaterial;

        UpdateVisibility();
        UpdateCorduraUI();
    }

    void LateUpdate()
    {
        if (player == null || playerCamera == null ||
            runtimeMaterial == null)
            return;

        Vector3 screenPosition =
            playerCamera.WorldToViewportPoint(player.position);

        runtimeMaterial.SetVector(
            "_PlayerScreenPos",
            new Vector4(screenPosition.x, screenPosition.y, 0, 0)
        );
    }

    public void ReduceCordura()
    {
        SetCordura(cordura - 2);
    }

    public void SetCordura(int value)
    {
        cordura = Mathf.Clamp(value, 0, 10);
        corduraPersistente = cordura;

        UpdateVisibility();
        UpdateCorduraUI();

        Debug.Log("Cordura actual: " + cordura);
    }

    public static void ReducirCorduraGlobal(int cantidad)
    {
        corduraPersistente = Mathf.Clamp(
            corduraPersistente - cantidad,
            0,
            10
        );

        if (instance != null)
            instance.SetCordura(corduraPersistente);

        Debug.Log("Cordura actual: " + corduraPersistente);
    }

    public static void RecuperarCorduraGlobal(int cantidad)
    {
        corduraPersistente = Mathf.Clamp(
            corduraPersistente + cantidad,
            0,
            10
        );

        if (instance != null)
            instance.SetCordura(corduraPersistente);

        Debug.Log("Cordura recuperada: " + corduraPersistente);
    }

    void UpdateCorduraUI()
    {
        if (corduraBar != null)
        {
            corduraBar.minValue = 0;
            corduraBar.maxValue = 10;
            corduraBar.value = cordura;
        }

        if (corduraText != null)
        {
            corduraText.text = cordura + " / 10";
        }
    }

    void UpdateVisibility()
    {
        if (runtimeMaterial == null)
            return;

        float radius = maxRadius * (cordura / 10f);

        runtimeMaterial.SetFloat("_Radius", radius);
        runtimeMaterial.SetFloat("_Softness", edgeSoftness);
    }

    [ContextMenu("Reducir cordura (-2)")]
    void TestCordura()
    {
        ReduceCordura();
    }

    void OnDestroy()
    {
        if (instance == this)
            instance = null;

        if (runtimeMaterial != null)
            Destroy(runtimeMaterial);
    }
}
