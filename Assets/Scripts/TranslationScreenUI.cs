using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;

public class TranslationScreenUI : MonoBehaviour
{
    [Header("Content")]
    [SerializeField] private TMP_Text textOriginal;
    [SerializeField] private TMP_Text textResult;
    [SerializeField] private TranslationChoiceButton[] choiceButtons;

    public void Show()
    {
        gameObject.SetActive(true);
    }
    public void SetupStep(DayController.DayStep step)
    {
        if (textOriginal != null) textOriginal.text = step.translationOriginal;

        string hint = GenerateHint(step.translationCorrect);
        if (textResult != null)
        {
            textResult.text = hint;
           
        }

        var options = new List<(string text, bool isCorrect)>
        {
            (step.translationCorrect, true),
            (step.wrongOption1, false),
            (step.wrongOption2, false)
        };

        for (int i = options.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            var temp = options[i];
            options[i] = options[j];
            options[j] = temp;
        }

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (choiceButtons[i] != null && i < options.Count)
            {
                choiceButtons[i].Setup(this, options[i].text, options[i].isCorrect);
            }
        }
    }

    private string GenerateHint(string fullText)
    {
        if (string.IsNullOrEmpty(fullText)) return "";
        string[] words = fullText.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        List<string> hints = new List<string>();
        foreach (string word in words)
        {
            string clean = word.Trim();
            hints.Add(clean.Length >= 2 ? clean.Substring(0, 2) : clean);
        }
        return string.Join(" ", hints) + ".";
    }

    public void OnChoiceSelected(string chosenText, bool isCorrect)
    {
        if (isCorrect)
        {
            var dayCtrl = FindObjectOfType<DayController>();
            dayCtrl?.OnTranslationComplete();

            Hide();
        }
    }

    private void Hide() => gameObject.SetActive(false);
}