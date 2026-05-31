using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Day Controller Reference")]
    [SerializeField] private DayController dayController;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void StartNewGame()
    {
        Debug.Log(" КНОПКА НАЖАТА! START NEW GAME!"); 

        if (UIManager.Instance == null)
        {
            Debug.LogError("UIManager НЕ НАЙДЕН!");
            return;
        }

        Debug.Log(" [GameManager] UIManager найден. Скрываем меню...");
        UIManager.Instance.HideAllPanels();

        Debug.Log("[GameManager] Запуск Day 1...");
        StartDay1();
    }
    public void StartDay1()
    {
        Debug.Log(" [GameManager] StartDay1 вызван.");

       
        var player = FindFirstObjectByType<PlayerController2D>();
        if (player != null)
        {
            player.SetCanMove(false);
            Debug.Log("[GameManager] Игрок ЗАБЛОКИРОВАН.");
        }

        
        if (dayController != null)
        {
            dayController.gameObject.SetActive(true);  
            dayController.enabled = true;
            Debug.Log(" [GameManager] DayController включен.");
        }
        else
        {
            Debug.LogError(" [GameManager] DayController НЕ НАЗНАЧЕН!");
        }

        Debug.Log(" [GameManager] Показываю мысль...");
        UIManager.Instance.ShowThought("Опять мне снилась жена... Пора просыпаться.");
    }

    public void OnDayComplete()
    {
        Debug.Log("[GameManager] Day Complete. Loading next...");
     
    }
}