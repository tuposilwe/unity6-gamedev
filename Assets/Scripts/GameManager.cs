using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Text timerText;
    public Text messageText;

    public bool IsGameOver { get; private set; }

    float survivalTime;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (!IsGameOver)
        {
            survivalTime += Time.deltaTime;
            if (timerText != null)
                timerText.text = $"Survived: {survivalTime:F1}s";
        }
        else if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void OnPlayerCaught()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        if (messageText != null)
            messageText.text = $"Caught! You survived {survivalTime:F1}s\nPress R to restart";
    }
}
