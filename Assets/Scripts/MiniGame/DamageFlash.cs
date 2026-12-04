
using UnityEngine;
using System.Collections;

public class DamageFlash : MonoBehaviour
{
    [Header("Flash Settings")]
    public Color flashColor = Color.red;
    public float flashDuration = 0.1f;
    public int flashCount = 2;

    private Renderer[] renderers;
    private Material[][] materials;
    private Color[][] originalColors;

    private bool isFlashing = false;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();

        materials = new Material[renderers.Length][];
        originalColors = new Color[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            materials[i] = renderers[i].materials;
            originalColors[i] = new Color[materials[i].Length];

            for (int j = 0; j < materials[i].Length; j++)
            {
                originalColors[i][j] = materials[i][j].color;
            }
        }
    }

    public void Flash()
    {
        if (!isFlashing)
            StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        isFlashing = true;

        for (int k = 0; k < flashCount; k++)
        {
            SetColor(flashColor);
            yield return new WaitForSeconds(flashDuration);

            RestoreColor();
            yield return new WaitForSeconds(flashDuration);
        }

        isFlashing = false;
    }

    void SetColor(Color color)
    {
        foreach (Material[] materialGroup in materials)
        {
            foreach (Material material in materialGroup)
                material.color = color;
        }
    }

    void RestoreColor()
    {
        for (int i = 0; i < materials.Length; i++)
        {
            for (int j = 0; j < materials[i].Length; j++)
            {
                materials[i][j].color = originalColors[i][j];
            }
        }
    }

    public void FlashAndDestroy()
    {
        if (!isFlashing)
            StartCoroutine(FlashAndDestroyRoutine());
    }

    IEnumerator FlashAndDestroyRoutine()
    {
        isFlashing = true;

        for (int k = 0; k < flashCount; k++)
        {
            SetColor(flashColor);
            yield return new WaitForSeconds(flashDuration);

            RestoreColor();
            yield return new WaitForSeconds(flashDuration);
        }

        Destroy(gameObject);
    }
}
