using UnityEngine;

public class ClockInteraction : MonoBehaviour
{
    public string GetInteractionText()
    {
        return "[E] 시계 조작하기";
    }

    public void Interact()
    {
        if (ClockUIManager.Instance != null)
        {
            ClockUIManager.Instance.OpenUI();
        }
    }
}