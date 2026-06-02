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
      
        foreach (char letter in message)
        {
            outroMessageText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

       
        yield return new WaitForSeconds(1.5f);

       
        theEndText.gameObject.SetActive(true);

        
        Time.timeScale = 0f;
        Debug.Log("[OutroSequence] Игра остановлена.");

       
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
            Debug.Log("[OutroSequence] Music stopped.");
        }
    }
}