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

    public void Setup(TranslationScreenUI mgr, string text, bool correct)
    {
        manager = mgr;
        isCorrect = correct;

        if (label != null)
        {
            label.color = Color.black;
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
        if (label != null && !isCorrect)
        {
            label.color = Color.red;
            var shake = GetComponent<ButtonShakeEffect>();
            if (shake != null) shake.Shake();
        }

        manager?.OnChoiceSelected(label?.text ?? "", isCorrect);
    }
}