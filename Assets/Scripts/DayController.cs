using UnityEngine;
using UnityEngine.Events;

public class DayController : MonoBehaviour
{
  
    public enum Phase { Translation, FindItem, SleepReady, Sleep, Done }
    public Phase CurrentPhase { get; private set; }

    [Header("Day Settings")]
    [SerializeField] private int dayNumber = 1;

    [Header("Interactables")]
    [SerializeField] private Interactable tableInteractable;
    [SerializeField] private Interactable itemInteractable;
    [SerializeField] private Interactable bedInteractable;

    [Header("Thoughts Texts")]
    [TextArea][SerializeField] private string thoughtAfterTranslation = "Нужно найти фото...";
    [TextArea][SerializeField] private string thoughtAfterItem = "Пора ложиться спать...";
    [TextArea][SerializeField] private string thoughtAtBed = "Спокойной ночи...";

    public UnityEvent onDayComplete;

 
    private bool thoughtFromItem = false;

    private void Start()
    {
        CurrentPhase = Phase.Translation;
        UpdateInteractables();
        Debug.Log($"[Day{dayNumber}] Started. Phase: {CurrentPhase}");
    }

    public void OnTranslationComplete()
    {
        if (CurrentPhase != Phase.Translation) return;

        CurrentPhase = Phase.FindItem;
        UpdateInteractables();
        Debug.Log($"[Day{dayNumber}] Translation done. Showing thought.");

        UIManager.Instance.ShowThought(thoughtAfterTranslation);
    }

    public void OnItemFound()
    {
        if (CurrentPhase != Phase.FindItem) return;

        thoughtFromItem = true;
        CurrentPhase = Phase.SleepReady; 
        UpdateInteractables();
        Debug.Log($"[Day{dayNumber}] Item found. Showing thought.");

        UIManager.Instance.ShowThought(thoughtAfterItem);
    }

    public void OnBedInteract()
    {
        if (CurrentPhase != Phase.SleepReady) return;

        CurrentPhase = Phase.Sleep;
        UpdateInteractables();
        Debug.Log($"[Day{dayNumber}] Bed interacted. Showing final thought.");

        UIManager.Instance.ShowThought(thoughtAtBed);
    }

    public void OnThoughtClosed()
    {
        Debug.Log($"[DayController] OnThoughtClosed. Фаза: {CurrentPhase}, thoughtFromItem: {thoughtFromItem}");

        if (CurrentPhase == Phase.Sleep)
        {
            CurrentPhase = Phase.Done;
            UpdateInteractables();
            Debug.Log("День завершён. Запуск затемнения...");
            UIManager.Instance?.FadeToBlack();
        }
        else if (CurrentPhase == Phase.SleepReady)
        {
            Debug.Log("[DayController] Мысли после находки закрыты.");
        }
        else
        {
            Debug.Log("[DayController] Мысли закрыты. Продолжаем...");
        }
    }

    private void UpdateInteractables()
    {
        SetState(tableInteractable, CurrentPhase == Phase.Translation);
        SetState(itemInteractable, CurrentPhase == Phase.FindItem);
        SetState(bedInteractable, CurrentPhase == Phase.SleepReady);
    }

    private void SetState(Interactable obj, bool active)
    {
        if (obj == null) return;
        obj.enabled = active;
        var col = obj.GetComponent<Collider2D>();
        if (col != null) col.enabled = active;
    }
}