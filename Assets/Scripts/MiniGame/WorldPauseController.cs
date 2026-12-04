

using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class WorldPauseController : MonoBehaviour
{
    private static WorldPauseController instance;

    private class RootState
    {
        public GameObject obj;
        public bool wasActive;
    }

    private List<RootState> savedObjects = new List<RootState>();

    public static WorldPauseController Instance => instance;

    private void Awake()
    {
        instance = this;
    }

    public void PauseWorld()
    {
        Scene world = SceneManager.GetSceneByName("World");

        if (!world.IsValid() || !world.isLoaded)
        {
            Debug.LogError("No se encontró World.");
            return;
        }

        savedObjects.Clear();

        foreach (GameObject obj in world.GetRootGameObjects())
        {
            savedObjects.Add(new RootState
            {
                obj = obj,
                wasActive = obj.activeSelf
            });

            if (obj.activeSelf)
                obj.SetActive(false);
        }

        Debug.Log("World pausado y estado conservado.");
    }

    public void ResumeWorld()
    {
        Scene world = SceneManager.GetSceneByName("World");

        if (!world.IsValid() || !world.isLoaded)
            return;

        SceneManager.SetActiveScene(world);

        foreach (RootState state in savedObjects)
        {
            if (state.obj != null)
                state.obj.SetActive(state.wasActive);
        }

        savedObjects.Clear();

        // Permitir volver a utilizar el portal.
        Portal[] portals = FindObjectsByType<Portal>(
            FindObjectsSortMode.None
        );

        foreach (Portal portal in portals)
        {
            portal.ResetPortal();
        }

        Debug.Log("World restaurado correctamente.");
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }
}
