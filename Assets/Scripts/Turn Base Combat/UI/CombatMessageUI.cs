using UnityEngine;
using TMPro;

public class CombatMessageUI : MonoBehaviour
{
    public TMP_Text messageText;

    public void ShowMessage(string message)
    {
        messageText.text = message;
    }
}