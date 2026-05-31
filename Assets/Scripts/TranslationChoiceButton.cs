using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TranslationChoiceButton : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text label;
    [SerializeField] private Button button;

    private TranslationScreenUI manager;
    private bool isCorrect;
    private Color originalColor;

    public void Setup(TranslationScreenUI mgr, string text, bool correct)
    {
        manager = mgr;
        isCorrect = correct;

        if (label != null)
        {
            label.text = text;
            originalColor = label.color; // Запоминаем исходный цвет
        }

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnButtonClick);
            button.interactable = true;
        }
    }

    private void OnButtonClick()
    {
        Debug.Log($"[ChoiceButton] Нажата: '{label?.text}', Правильно: {isCorrect}");

        if (label != null)
        {
            if (isCorrect)
            {
                label.color = Color.green;
            }
            else
            {
                label.color = Color.red;
                // Запускаем тряску текста (если есть)
                var shake = GetComponent<ButtonShakeEffect>();
                if (shake != null)
                    shake.Shake();
            }
        }

        if (manager != null)
            manager.OnChoiceSelected(label?.text ?? "", isCorrect);
    }
}