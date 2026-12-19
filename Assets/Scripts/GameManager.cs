using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Shows the HUD and ends the round when a player has no lives left.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController player1;
    public PlayerController player2;

    [Header("UI")]
    public Text player1Text;
    public Text player2Text;
    public GameObject roundOverPanel;
    public Text roundOverText;

    bool roundOver;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        roundOverPanel.SetActive(false);
    }

    void Update()
    {
        player1Text.text = GetStatus(player1);
        player2Text.text = GetStatus(player2);
    }

    string GetStatus(PlayerController player)
    {
        return player.playerName + "\nCan: " + player.Lives + "\nBomba: " + player.Bombs + "\nMermi: " + player.Ammo;
    }

    public void PlayerLost(PlayerController loser)
    {
        if (roundOver) return;
        roundOver = true;

        PlayerController winner = loser == player1 ? player2 : player1;
        roundOverText.text = "Turu " + winner.playerName + " kazandı!";
        roundOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Called by the button on the round over panel.
    public void RestartRound()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
