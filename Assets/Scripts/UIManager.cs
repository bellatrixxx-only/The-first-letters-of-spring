using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject introPanel;
    [SerializeField] private GameObject thoughtPanel;
    [SerializeField] private GameObject translationPanel;
    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private Image darkOverlay;

    [Header("Thought Content")]
    [SerializeField] private TMP_Text thoughtText;
    [SerializeField] private GameObject continueHint;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        Debug.Log("[UIManager] Start вызван. Скрываю все панели.");
        HideAllPanels();
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
            Debug.Log("[UIManager] MainMenu активирован.");
        }
    }

    public void HideAllPanels()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (introPanel != null) introPanel.SetActive(false);
        if (thoughtPanel != null) thoughtPanel.SetActive(false);
        if (translationPanel != null) translationPanel.SetActive(false);
        if (tooltipPanel != null) tooltipPanel.SetActive(false);
    }

    public void ShowThought(string text)
    {
        Debug.Log($"[UIManager] ShowThought вызван с текстом: {text}");
        HideAllPanels();

        if (thoughtPanel != null)
        {
            thoughtPanel.SetActive(true);
            Debug.Log("[UIManager] ThoughtPanel активирован.");

            if (thoughtText != null)
            {
                thoughtText.text = text;
                Debug.Log("[UIManager] Текст установлен.");
            }

            if (continueHint != null)
            {
                continueHint.SetActive(true);
            }
        }
    }

    public void ShowTranslation()
    {
        HideAllPanels();
        if (translationPanel != null)
        {
            translationPanel.SetActive(true);

            var translationUI = translationPanel.GetComponent<TranslationScreenUI>();
            if (translationUI != null)
            {
                translationUI.Show();
            }
        }
    }

    public void FadeToBlack()
    {
        Debug.Log("[UIManager] FadeToBlack вызван");

        if (darkOverlay == null)
        {
            Debug.LogError("❌ darkOverlay не назначен в UIManager!");
            return;
        }

        darkOverlay.gameObject.SetActive(true);
        darkOverlay.color = Color.clear;

        StartCoroutine(FadeCoroutine());
    }

  
    private System.Collections.IEnumerator FadeCoroutine()
    {
        float duration = 1.5f;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            darkOverlay.color = new Color(0, 0, 0, t / duration);
            yield return null;
        }
        darkOverlay.color = Color.black;
        Debug.Log("[UIManager] Экран полностью затемнён.");
    }

    public void ShowMainMenu()
    {
        HideAllPanels();
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }
}