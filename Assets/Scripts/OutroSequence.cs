using UnityEngine;
using TMPro;
using System.Collections;

public class OutroSequence : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text outroMessageText;
    [SerializeField] private TMP_Text theEndText;

    [Header("Settings")]
    [SerializeField] private float typingSpeed = 0.08f;
    [SerializeField] private float pauseBeforeMenu = 4.0f; 

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void StartSequence(string message)
    {
        gameObject.SetActive(true);
        theEndText.gameObject.SetActive(false);
        outroMessageText.text = "";

        StartCoroutine(TypeOutro(message));
    }

    private IEnumerator TypeOutro(string message)
    {
        Debug.Log("[OutroSequence] Начало финальной последовательности.");

        foreach (char letter in message)
        {
            outroMessageText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        yield return new WaitForSeconds(1.5f);
        theEndText.gameObject.SetActive(true);
        Debug.Log("[OutroSequence] Надпись 'Конец' отображена.");

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
        }

        Time.timeScale = 0f;
        Debug.Log($"[OutroSequence] TimeScale = 0. Ожидание {pauseBeforeMenu} сек в реальном времени.");

        yield return new WaitForSecondsRealtime(pauseBeforeMenu);

        Time.timeScale = 1f;
        Debug.Log("[OutroSequence] TimeScale = 1. Скрытие OutroPanel.");
        gameObject.SetActive(false);

        if (UIManager.Instance != null)
        {
            Debug.Log("[OutroSequence] Вызов UIManager.Instance.ShowMainMenu()");
            UIManager.Instance.ShowMainMenu();
        }
        else
        {
            Debug.LogError("[OutroSequence] ОШИБКА: UIManager.Instance равен null. Возврат в меню невозможен.");
        }
    }
}