using UnityEngine;

public class DayController : MonoBehaviour
{
    [System.Serializable]
    public class DayStep
    {
        public string itemName;
        [TextArea] public string translationOriginal;
        [TextArea] public string translationCorrect;
        [TextArea] public string wrongOption1;
        [TextArea] public string wrongOption2;
        [TextArea] public string hintThought;
        [TextArea] public string thoughtAfterFind;
        public Interactable itemInteractable;
    }

    [Header("Configuration")]
    public DayStep[] steps;
    public Interactable deskInteractable;
    public Interactable doorInteractable;

    [Header("References")]
    [SerializeField] private TranslationScreenUI translationPanelRef;

    [Header("Texts")]
    [TextArea] public string startThought = "Опять мне снилась жена... Пора просыпаться.";
    [TextArea] public string finalThought = "Я открываю дверь... и вижу свет.";

    private int currentStepIndex = -1;
    private bool isWaitingForItemFind = false;

    private void Start()
    {
        UpdateInteractables();
        UIManager.Instance.ShowThought(startThought);
    }

    public void OnDeskInteract()
    {
        Debug.Log($"[DayController] OnDeskInteract вызван для шага {currentStepIndex}");

        if (currentStepIndex >= 0 && currentStepIndex < steps.Length)
        {
            if (translationPanelRef == null)
            {
                Debug.LogError("[DayController] translationPanelRef не назначен в Инспекторе!");
                return;
            }

            translationPanelRef.SetupStep(steps[currentStepIndex]);
            UIManager.Instance.ShowTranslation();
        }
        else
        {
            Debug.LogWarning($"[DayController] Индекс вне диапазона: {currentStepIndex}");
        }
    }

    public void OnTranslationComplete()
    {
        if (currentStepIndex >= 0 && currentStepIndex < steps.Length)
        {
            SetInteractableState(deskInteractable, false);
            SetInteractableState(steps[currentStepIndex].itemInteractable, true);

            isWaitingForItemFind = true;

            if (!string.IsNullOrEmpty(steps[currentStepIndex].hintThought))
            {
                UIManager.Instance.ShowThought(steps[currentStepIndex].hintThought);
            }
            else
            {
                isWaitingForItemFind = false;
                UIManager.Instance.HideAllPanels();
            }
        }
    }

    public void OnItemFound()
    {
        if (currentStepIndex >= 0 && currentStepIndex < steps.Length)
        {
            isWaitingForItemFind = false;
            UIManager.Instance.ShowThought(steps[currentStepIndex].thoughtAfterFind);
        }
    }

    public void OnThoughtClosed()
    {
        Debug.Log($"[DayController] OnThoughtClosed. Index: {currentStepIndex}, WaitingForItem: {isWaitingForItemFind}");

        var player = FindObjectOfType<PlayerController2D>();
        if (player != null)
        {
            player.SetCanMove(true);
        }

        if (currentStepIndex == -1)
        {
            currentStepIndex = 0;
            UpdateInteractables();
        }
        else if (isWaitingForItemFind)
        {
            isWaitingForItemFind = false;
        }
        else
        {
            currentStepIndex++;
            UpdateInteractables();

            if (currentStepIndex > steps.Length)
            {
                UIManager.Instance.FadeToWhite();
            }
        }

        UIManager.Instance.HideAllPanels();
    }

    public void OnDoorInteract()
    {
        UIManager.Instance.ShowThought(finalThought);
    }

    private void UpdateInteractables()
    {
        SetInteractableState(deskInteractable, false);
        SetInteractableState(doorInteractable, false);
        foreach (var step in steps) SetInteractableState(step.itemInteractable, false);

        if (currentStepIndex == -1) return;

        if (currentStepIndex < steps.Length)
            SetInteractableState(deskInteractable, true);
        else
            SetInteractableState(doorInteractable, true);
    }

    private void SetInteractableState(Interactable obj, bool active)
    {
        if (obj == null) return;
        obj.enabled = active;
        var col = obj.GetComponent<Collider2D>();
        if (col != null) col.enabled = active;
    }
}