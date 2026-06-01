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
        Debug.Log("  ÕŒœ ¿ Õ¿∆¿“¿! START NEW GAME!");

        if (UIManager.Instance == null)
        {
            Debug.LogError("UIManager Õ≈ Õ¿…ƒ≈Õ!");
            return;
        }

        UIManager.Instance.HideAllPanels();
        StartDay1();
    }

    public void StartDay1()
    {
        Debug.Log("[GameManager] StartDay1 ‚˚Á‚‡Ì.");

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
    }

    public void OnDayComplete()
    {
        Debug.Log("[GameManager] Day Complete.");
    }
}