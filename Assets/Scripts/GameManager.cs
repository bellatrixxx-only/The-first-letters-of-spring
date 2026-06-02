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
        Debug.Log("КНОПКА НАЖАТА! START NEW GAME!");

        if (UIManager.Instance == null)
        {
            Debug.LogError("UIManager НЕ НАЙДЕН!");
            return;
        }

        
        UIManager.Instance.HideAllPanels();

        GameObject introPanel = UIManager.Instance.GetIntroPanel();
        if (introPanel != null)
        {
            introPanel.SetActive(true);
            Debug.Log("[GameManager] IntroPanel активирован.");
        }
        else
        {
            Debug.LogWarning("[GameManager] IntroPanel не назначен в UIManager!");
        }
    }

    public void StartDay1()
    {
        Debug.Log("[GameManager] StartDay1 вызван.");

        var player = FindObjectOfType<PlayerController2D>();
        if (player != null)
        {
            player.SetCanMove(false);
        }

        if (dayController != null)
        {
            dayController.gameObject.SetActive(true);
            dayController.enabled = true;
        }

        AudioManager.Instance?.PlayBackgroundMusic();
    }

    public void OnDayComplete()
    {
        Debug.Log("[GameManager] Day Complete.");
    }
}