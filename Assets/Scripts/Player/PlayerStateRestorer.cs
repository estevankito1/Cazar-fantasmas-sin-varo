using UnityEngine;

public class PlayerStateRestorer : MonoBehaviour
{
    private void Start()
    {
        if (!GameState.HasSavedPosition) return;

        transform.SetPositionAndRotation(GameState.PlayerPosition, GameState.PlayerRotation);
        Physics.SyncTransforms();
        GameState.HasSavedPosition = false;
    }
}