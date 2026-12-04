
using UnityEngine;

public class Dulce : MonoBehaviour
{
    [Header("Recuperación de cordura")]
    public int corduraRecuperada = 2;

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            VisibilityController.RecuperarCorduraGlobal(
                corduraRecuperada
            );

            Destroy(gameObject);
        }
    }
}
