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
     
    }

    public void SetupStep(DayController.DayStep step)
    {
        if (textOriginal != null) textOriginal.text = step.translationOriginal;

        string hint = GenerateHint(step.translationCorrect);
        if (textResult != null)
        {
            textResult.text = hint;
            textResult.color = new Color(0.5f, 0.5f, 0.5f);
        }

      
        var options = new System.Collections.Generic.List<(string text, bool isCorrect)>();
        options.Add((step.translationCorrect, true));
        options.Add((step.wrongOption1, false));
        options.Add((step.wrongOption2, false));

        
        for (int i = 0; i < options.Count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, options.Count);
            var temp = options[i];
            options[i] = options[randomIndex];
            options[randomIndex] = temp;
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
        if (textResult != null)
        {
            if (isCorrect)
            {
                var dayCtrl = FindObjectOfType<DayController>();
                if (dayCtrl != null)
                    dayCtrl.OnTranslationComplete();

                Invoke(nameof(Hide), 1f);
            }
            else
            {
                textResult.text = "Смысл ускользает...";
                textResult.color = Color.red;
            }
        }
    }

    private void Hide() => gameObject.SetActive(false);
}