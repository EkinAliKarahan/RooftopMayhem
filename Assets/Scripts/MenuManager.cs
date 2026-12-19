using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Ana menü, duraklatma menüsü ve maç sonu ekranındaki butonlar burada.
// Ana menüde duraklatma paneli, arenalarda da ana menü panelleri yok.
public class MenuManager : MonoBehaviour
{
    [Header("Main menu scene")]
    public GameObject mainPanel;
    public GameObject howToPlayPanel;
    public GameObject creditsPanel;
    public GameObject quitButton;

    [Header("Arena scenes")]
    public GameObject pausePanel;

    // Tarayıcıdaki oyun kendini kapatamadığı için orada "Çıkış" butonunu gizliyor
    void Start()
    {
        if (quitButton != null && Application.platform == RuntimePlatform.WebGLPlayer)
            quitButton.SetActive(false);
    }

    // P tuşuna basılınca oyunu duraklatıyor ya da devam ettiriyor.
    // Tur bittiyse P çalışmıyor
    void Update()
    {
        if (pausePanel == null || Keyboard.current == null) return;

        if (Keyboard.current.pKey.wasPressedThisFrame && !GameManager.Instance.IsRoundOver)
            SetPaused(!pausePanel.activeSelf);
    }

    // Duraklatma menüsünü açıp kapatıyor. timeScale 0 olunca oyundaki zaman duruyor
    void SetPaused(bool paused)
    {
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
    }

    // "Devam" butonu
    public void Resume()
    {
        SetPaused(false);
    }

    // "Başla" ve "Yeniden Başlat" butonları
    public void StartMatch()
    {
        GameManager.StartNewMatch();
    }

    // "Ana Menü" butonu. Zamanı tekrar başlatıp ana menüyü açıyor
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // "Nasıl Oynanır" ekranını açıyor
    public void ShowHowToPlay()
    {
        mainPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    // "Nasıl Oynanır" ekranını kapatıp ana menüye dönüyor
    public void HideHowToPlay()
    {
        howToPlayPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    // "Krediler" ekranını açıyor
    public void ShowCredits()
    {
        mainPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    // "Krediler" ekranını kapatıp ana menüye dönüyor
    public void HideCredits()
    {
        creditsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    // "Çıkış" butonu, oyunu kapatıyor
    public void Quit()
    {
        Application.Quit();
    }
}
