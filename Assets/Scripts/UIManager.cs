using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text scoreText;

    private void OnEnable()
    {
        if (timerText == null || scoreText == null)
        {
            Debug.LogError("UIManager: Timer or Score text reference is missing!");
            return;
        }

        EventHandler.UpdateTimer += UpdateTimer;
        EventHandler.UpdateScore += UpdateScore;
    }
    
    private void OnDisable()
    {
        EventHandler.UpdateTimer -= UpdateTimer;
        EventHandler.UpdateScore -= UpdateScore;
    }

    private void UpdateTimer(float timer)
    {
        timerText.text = $"Timer: {timer:F2}";
    }

    private void UpdateScore(long score)
    {
        scoreText.text = $"Score: {score}";
    }
}
