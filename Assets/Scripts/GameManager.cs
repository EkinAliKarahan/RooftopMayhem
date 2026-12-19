using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Shows the HUD, counts round wins and moves the match from round to round.
// Round 1 is played in Arena1, rounds 2 and 3 in Arena2.
public class GameManager : MonoBehaviour
{
    const int WinsNeeded = 2;

    public static GameManager Instance { get; private set; }

    // Static, so the score survives loading the next arena.
    static int player1Wins;
    static int player2Wins;

    public PlayerController player1;
    public PlayerController player2;

    [Header("UI")]
    public Text player1Text;
    public Text player2Text;
    public Text roundText;
    public GameObject roundOverPanel;
    public Text roundOverText;
    public GameObject nextRoundButton;
    public GameObject matchOverButtons;     // "Tekrar Oyna" and "Ana Menü"

    [Header("Sounds")]
    public AudioClip roundWinSound;
    public AudioClip matchWinSound;

    public bool IsRoundOver { get; private set; }

    static int Round { get { return player1Wins + player2Wins + 1; } }
    static string Score { get { return player1Wins + "-" + player2Wins; } }

    // Every press of Play in the editor starts a new match.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetScore()
    {
        player1Wins = 0;
        player2Wins = 0;
    }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        roundOverPanel.SetActive(false);
        roundText.text = Round + ". Tur\nSkor " + Score;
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
        if (IsRoundOver) return;
        IsRoundOver = true;

        int finishedRound = Round;
        PlayerController winner = loser == player1 ? player2 : player1;
        if (winner == player1) player1Wins++;
        else player2Wins++;

        bool matchOver = player1Wins == WinsNeeded || player2Wins == WinsNeeded;
        if (matchOver)
            roundOverText.text = "Şampiyon " + winner.playerName + "!\nSkor " + Score;
        else
            roundOverText.text = finishedRound + ". Turu " + winner.playerName + " kazandı\nSkor " + Score;

        SoundManager.Play(matchOver ? matchWinSound : roundWinSound);
        nextRoundButton.SetActive(!matchOver);
        matchOverButtons.SetActive(matchOver);
        roundOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Called by the "Sonraki Tur" button.
    public void NextRound()
    {
        SceneManager.LoadScene("Arena2");
    }

    // Called by the "Tekrar Oyna" button.
    public void PlayAgain()
    {
        StartNewMatch();
    }

    public static void StartNewMatch()
    {
        ResetScore();
        SceneManager.LoadScene("Arena1");
    }
}
