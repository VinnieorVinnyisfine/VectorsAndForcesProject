using TMPro;
using UnityEngine;

public class UIStatus : MonoBehaviour
{
    public TMP_Text statusText;

    private void Awake()
    {
        SetMessage("Press R to restart");
    }

    public void SetMessage(string msg)
    {
        if (statusText != null) statusText.text = msg;
    }
}