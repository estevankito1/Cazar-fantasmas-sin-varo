
using UnityEngine;
using System.Collections.Generic;

public class CameraWallTransparency : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Detection")]
    public LayerMask obstacleLayer;

    [Header("Transparency")]
    [Range(0f, 1f)]
    public float transparentAlpha = 0.25f;

    public float fadeSpeed = 5f;

    private class RendererData
    {
        public Material[] materials;
        public Color[][] originalColors;
        public bool shouldFade;
    }

    private Dictionary<Renderer, RendererData> trackedRenderers =
        new Dictionary<Renderer, RendererData>();

    void LateUpdate()
    {
        if (player == null)
            return;

        HashSet<Renderer> visibleObstacles =
            new HashSet<Renderer>();

        Vector3 direction = player.position - transform.position;
        float distance = direction.magnitude;

        RaycastHit[] hits = Physics.RaycastAll(
            transform.position,
            direction.normalized,
            distance,
            obstacleLayer
        );

        foreach (RaycastHit hit in hits)
        {
            Renderer[] renderers =
                hit.collider.GetComponentsInParent<Renderer>();

            foreach (Renderer rend in renderers)
            {
                if (rend == null) continue;

                visibleObstacles.Add(rend);

                if (!trackedRenderers.ContainsKey(rend))
                    RegisterRenderer(rend);

                trackedRenderers[rend].shouldFade = true;
            }
        }

        foreach (var pair in trackedRenderers)
        {
            if (pair.Key != null)
            {
                if (!visibleObstacles.Contains(pair.Key))
                    pair.Value.shouldFade = false;

                UpdateTransparency(pair.Key, pair.Value);
            }
        }

        List<Renderer> toRemove = new List<Renderer>();

        foreach (var pair in trackedRenderers)
        {
            if (pair.Key == null)
            {
                toRemove.Add(pair.Key);
                continue;
            }

            if (!pair.Value.shouldFade &&
                IsFullyRestored(pair.Value))
            {
                toRemove.Add(pair.Key);
            }
        }

        foreach (Renderer rend in toRemove)
            trackedRenderers.Remove(rend);
    }

    void RegisterRenderer(Renderer rend)
    {
        RendererData data = new RendererData();

        data.materials = rend.materials;
        data.originalColors = new Color[data.materials.Length][];

        for (int i = 0; i < data.materials.Length; i++)
        {
            Material mat = data.materials[i];

            data.originalColors[i] = new Color[1];

            if (mat.HasProperty("_BaseColor"))
                data.originalColors[i][0] = mat.GetColor("_BaseColor");
            else if (mat.HasProperty("_Color"))
                data.originalColors[i][0] = mat.GetColor("_Color");
            else
                data.originalColors[i][0] = Color.white;
        }

        data.shouldFade = true;
        trackedRenderers.Add(rend, data);
    }

    void UpdateTransparency(Renderer rend, RendererData data)
    {
        for (int i = 0; i < data.materials.Length; i++)
        {
            Material mat = data.materials[i];

            string colorProperty = mat.HasProperty("_BaseColor")
                ? "_BaseColor"
                : "_Color";

            if (!mat.HasProperty(colorProperty))
                continue;

            Color original = data.originalColors[i][0];
            Color current = mat.GetColor(colorProperty);

            float targetAlpha = data.shouldFade
                ? original.a * transparentAlpha
                : original.a;

            current.a = Mathf.MoveTowards(
                current.a,
                targetAlpha,
                fadeSpeed * Time.unscaledDeltaTime
            );

            mat.SetColor(colorProperty, current);
        }
    }

    bool IsFullyRestored(RendererData data)
    {
        for (int i = 0; i < data.materials.Length; i++)
        {
            Material mat = data.materials[i];

            string property = mat.HasProperty("_BaseColor")
                ? "_BaseColor"
                : "_Color";

            if (mat.HasProperty(property))
            {
                float currentAlpha = mat.GetColor(property).a;
                float originalAlpha = data.originalColors[i][0].a;

                if (Mathf.Abs(currentAlpha - originalAlpha) > 0.01f)
                    return false;
            }
        }

        return true;
    }

    void OnDestroy()
    {
        foreach (var pair in trackedRenderers)
        {
            if (pair.Key == null) continue;

            RendererData data = pair.Value;

            for (int i = 0; i < data.materials.Length; i++)
            {
                Material mat = data.materials[i];

                if (mat == null) continue;

                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", data.originalColors[i][0]);
                else if (mat.HasProperty("_Color"))
                    mat.SetColor("_Color", data.originalColors[i][0]);
            }
        }
    }
}
