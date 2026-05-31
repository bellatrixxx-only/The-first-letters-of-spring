using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [Header("Settings")]
    public string tooltipText = "ֽאזלטעו E";
    public Transform tooltipPoint;

    [Header("Events")]
    public UnityEvent onInteract;

    private void OnValidate()
    {
        if (tooltipPoint == null)
            tooltipPoint = this.transform;
    }
}