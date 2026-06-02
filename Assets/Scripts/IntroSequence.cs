using UnityEngine;
using TMPro;
using System.Collections;

public class IntroSequence : MonoBehaviour
{
    [Header("Content")]
    [SerializeField] private TMP_Text textField;
    [SerializeField] private string[] introTexts;

    [Header("Settings")]
    [SerializeField] private float typingSpeed = 0.05f;

    private int currentTextIndex = 0;
    private bool isTyping = false;

    private void OnEnable()
    {
        currentTextIndex = 0; 
        ShowNextText();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isTyping)
        {
            if (currentTextIndex < introTexts.Length - 1)
            {
                currentTextIndex++;
                ShowNextText();
            }
            else
            {
                StartGame();
            }
        }
    }

    private void ShowNextText()
    {
        if (currentTextIndex < introTexts.Length)
        {
            textField.text = "";
            StartCoroutine(TypeText(introTexts[currentTextIndex]));
        }
    }

    private IEnumerator TypeText(string text)
    {
        isTyping = true;
        foreach (char letter in text.ToCharArray())
        {
            textField.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        isTyping = false;
    }

    private void StartGame()
    {
        gameObject.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartDay1();
        }
    }
}