using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Buttons of the main menu, the pause menu and the match over screen.
// The main menu scene has no pause panel, and the arenas have no main menu panels.
public class MenuManager : MonoBehaviour
{
    [Header("Main menu scene")]
    public GameObject mainPanel;
    public GameObject howToPlayPanel;
    public GameObject creditsPanel;
    public GameObject quitButton;

    [Header("Arena scenes")]
    public GameObject pausePanel;

    void Start()
    {
        // A browser game cannot close its own tab.
        if (quitButton != null && Application.platform == RuntimePlatform.WebGLPlayer)
            quitButton.SetActive(false);
    }

    void Update()
    {
        if (pausePanel == null || Keyboard.current == null) return;

        if (Keyboard.current.pKey.wasPressedThisFrame && !GameManager.Instance.IsRoundOver)
            SetPaused(!pausePanel.activeSelf);
    }

    void SetPaused(bool paused)
    {
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
    }

    public void Resume()
    {
        SetPaused(false);
    }

    // Used by "Başla" and "Yeniden Başlat".
    public void StartMatch()
    {
        GameManager.StartNewMatch();
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void ShowHowToPlay()
    {
        mainPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    public void HideHowToPlay()
    {
        howToPlayPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void ShowCredits()
    {
        mainPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void HideCredits()
    {
        creditsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
