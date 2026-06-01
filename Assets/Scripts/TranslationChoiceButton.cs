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

   
    private void Awake()
    {
        if (label != null)
            originalColor = label.color;
    }

    public void Setup(TranslationScreenUI mgr, string text, bool correct)
    {
        manager = mgr;
        isCorrect = correct;

        if (label != null)
        {
            
            label.color = originalColor;
            label.text = text;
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
            if (!isCorrect)
            {
                label.color = Color.red;
                var shake = GetComponent<ButtonShakeEffect>();
                if (shake != null) shake.Shake();
            }
           
        }

        if (manager != null)
            manager.OnChoiceSelected(label?.text ?? "", isCorrect);
    }
}