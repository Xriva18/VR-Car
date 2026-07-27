using UnityEngine;
using TMPro;
using System.Collections;

public class CarHUD : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI engineStatusText;
    public TextMeshProUGUI gearText;
    public TextMeshProUGUI alertText;

    private void Start()
    {
        if (alertText != null) alertText.text = "";
    }

    public void UpdateEngineStatus(string status)
    {
        if (engineStatusText != null) engineStatusText.text = "ESTADO: " + status;
    }

    public void UpdateGear(string gear)
    {
        if (gearText != null) gearText.text = "MARCHA: " + gear;
    }

    public void ShowAlert(string message, float duration = 3f)
    {
        if (alertText != null)
        {
            StopAllCoroutines();
            StartCoroutine(AlertCoroutine(message, duration));
        }
    }

    private IEnumerator AlertCoroutine(string message, float duration)
    {
        alertText.text = message;
        yield return new WaitForSeconds(duration);
        alertText.text = "";
    }
}
