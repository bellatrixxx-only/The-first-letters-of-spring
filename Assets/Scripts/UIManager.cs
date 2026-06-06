using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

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

    [Header("Outro")]
    [SerializeField] private OutroSequence outroSequence;
    [TextArea] public string outroMessage = "Мой свет, моя тишина. Спасибо, что нашёл меня. Я всегда была рядом.";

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
    public GameObject GetIntroPanel()
    {
        return introPanel;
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
        Debug.Log("[UIManager] Инициирован возврат в главное меню.");
        HideAllPanels();

        
        if (whiteOverlay != null)
        {
            whiteOverlay.color = new Color(1f, 1f, 1f, 0f);
            
        }

        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
            Debug.Log("[UIManager] Главное меню активировано.");
        }
        else
        {
            Debug.LogError("[UIManager] mainMenuPanel не назначен в Инспекторе!");
        }
    }

    [Header("Overlays")]
    [SerializeField] private Image whiteOverlay;

    public void FadeToWhite()
    {
        Debug.Log("[UIManager] FadeToWhite вызван");

        if (whiteOverlay == null)
        {
            Debug.LogError("❌ whiteOverlay не назначен в UIManager!");
            return;
        }

        StartCoroutine(FadeRoutine());
    }

    private IEnumerator FadeRoutine()
    {
        float t = 0f;
        float duration = 3f; 

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            whiteOverlay.color = new Color(1f, 1f, 1f, t);
            yield return null;
        }

        whiteOverlay.color = Color.white;
        Debug.Log("[UIManager] Экран полностью белый. Запуск Outro.");

        if (outroSequence != null)
        {
            outroSequence.StartSequence(outroMessage);
        }
    }
}