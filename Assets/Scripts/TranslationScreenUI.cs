using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;

public class TranslationScreenUI : MonoBehaviour
{
    [Header("Content")]
    [SerializeField] private TMP_Text textOriginal;
    [SerializeField] private TMP_Text textResult; // Поле для подсказки и результата
    [SerializeField] private TranslationChoiceButton[] choiceButtons;

    [Header("Day 1 Data")]
    [TextArea][SerializeField] private string originalText = "The first thaw comes quietly.";
    [TextArea][SerializeField] private string correctTranslation = "Первая оттепель приходит тихо."; // Правильный ответ
    [TextArea][SerializeField] private string thoughtOnSuccess = "Это фото... Наша последняя фотография вместе.";

    private void Awake()
    {
        Debug.Log("[TranslationUI] Awake вызван");
    }

    private void Start()
    {
        Debug.Log("[TranslationUI] Start вызван");
    }

    public void Show()
    {
        Debug.Log("[TranslationUI] Show() вызван");

        if (textOriginal != null)
            textOriginal.text = originalText;

        // 1. ГЕНЕРАЦИЯ ПОДСКАЗКИ (первые две буквы каждого слова)
        string hint = GenerateHint(correctTranslation);

        if (textResult != null)
        {
            textResult.text = hint;
            textResult.color = new Color(0.5f, 0.5f, 0.5f); // Серый цвет для подсказки
        }

        gameObject.SetActive(true);

        // 2. НАСТРОЙКА КНОПОК
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (choiceButtons[i] != null)
            {
                string text;
                bool isCorrect;

                if (i == 0)
                {
                    text = correctTranslation;
                    isCorrect = true;
                }
                else if (i == 1)
                {
                    text = "Вторая весна шумит громко.";
                    isCorrect = false;
                }
                else
                {
                    text = "Третий снег падает утром.";
                    isCorrect = false;
                }

                choiceButtons[i].Setup(this, text, isCorrect);
            }
        }
    }

    // Метод для генерации подсказки "Пе от пр ти."
    private string GenerateHint(string fullText)
    {
        if (string.IsNullOrEmpty(fullText)) return "";

        string[] words = fullText.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        List<string> hints = new List<string>();

        foreach (string word in words)
        {
            string cleanWord = word.Trim();
            if (cleanWord.Length >= 2)
                hints.Add(cleanWord.Substring(0, 2));
            else if (cleanWord.Length == 1)
                hints.Add(cleanWord);
        }

        return string.Join(" ", hints) + ".";
    }

    public void OnChoiceSelected(string chosenText, bool isCorrect)
    {
        Debug.Log($"[TranslationUI] Выбор: {chosenText}, Правильно: {isCorrect}");

        if (textResult != null)
        {
            if (isCorrect)
            {
                textResult.text = chosenText; // Показываем полный правильный ответ
                textResult.color = Color.green;
                Debug.Log("Правильный ответ!");

                var dayCtrl = FindFirstObjectByType<DayController>();
                if (dayCtrl != null)
                {
                    dayCtrl.OnTranslationComplete();
                }

                Invoke(nameof(Hide), 1.5f);
            }
            else
            {
             
                textResult.text = "Смысл ускользает...";
                textResult.color = Color.red;
                Debug.Log("Неправильный ответ");
            }
        }
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}