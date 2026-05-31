using UnityEngine;
using TMPro;

public class InteractionTooltipUI : MonoBehaviour
{
    [SerializeField] private TMP_Text tooltipText;
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private Camera uiCamera;

    private Transform followTarget;

    private void LateUpdate()
    {
        if (!gameObject.activeSelf || rectTransform == null) return;

        if (followTarget != null)
        {
            if (uiCamera == null) uiCamera = Camera.main;

            if (uiCamera != null)
            {
                Vector3 screenPoint = uiCamera.WorldToScreenPoint(followTarget.position);
                rectTransform.position = new Vector3(screenPoint.x, screenPoint.y + 50f, screenPoint.z);
            }
        }
    }

    public void Show(Transform target)
    {
        if (target == null) return;

        followTarget = target;
        gameObject.SetActive(true);

        if (tooltipText != null)
        {
            var interactable = target.GetComponent<Interactable>();
            if (interactable != null)
                tooltipText.text = interactable.tooltipText;
        }
    }

    public void Hide()
    {
        followTarget = null;
        gameObject.SetActive(false);
    }
}