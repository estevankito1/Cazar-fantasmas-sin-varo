using System.Collections.Generic;
using UnityEngine;

public static class GameState
{
    public static int ItemCount;
    public static readonly HashSet<string> CollectedItemIds = new HashSet<string>();

    public static bool HasSavedPosition;
    public static Vector3 PlayerPosition;
    public static Quaternion PlayerRotation;
    public static string LastMinigameTriggerId;


    public static void SavePlayer(Vector3 position, Quaternion rotation)
    {
        PlayerPosition = position;
        PlayerRotation = rotation;
        HasSavedPosition = true;
    }

    // Llamar al empezar una partida nueva (por ejemplo, desde el menú principal)
    public static void ResetAll()
    {
        ItemCount = 0;
        CollectedItemIds.Clear();
        HasSavedPosition = false;
        LastMinigameTriggerId = null;
    }

    // Evita que los datos de una sesión de Play se arrastren a la siguiente en el Editor
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => ResetAll();

}