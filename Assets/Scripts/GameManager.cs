using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Maçı yöneten script: skoru tutuyor, ekrandaki yazıları güncelliyor ve turlar arasında geçiş yapıyor.
// 1. tur Arena1'de, 2. ve 3. tur Arena2'de oynanıyor.
public class GameManager : MonoBehaviour
{
    // Şampiyon olmak için gereken tur sayısı
    const int WinsNeeded = 2;

    public static GameManager Instance { get; private set; }

    // Static olduğu için yeni arena yüklenince skor sıfırlanmıyor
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
    public GameObject matchOverButtons;   // "Tekrar Oyna" ve "Ana Menü" butonları

    [Header("Sounds")]
    public AudioClip roundWinSound;
    public AudioClip matchWinSound;

    public bool IsRoundOver { get; private set; }

    static int Round { get { return player1Wins + player2Wins + 1; } }
    static string Score { get { return player1Wins + "-" + player2Wins; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    // Skoru sıfırlıyor
    static void ResetScore()
    {
        player1Wins = 0;
        player2Wins = 0;
    }

    // Arena açılınca hazırlık yapıyor: tur sonu ekranını gizliyor, tur ve skoru yazıyor
    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        roundOverPanel.SetActive(false);
        roundText.text = Round + ". Tur\nSkor " + Score;
    }

    // İki oyuncunun can, bomba ve mermi bilgisini ekranda güncel tutuyor
    void Update()
    {
        player1Text.text = GetStatus(player1);
        player2Text.text = GetStatus(player2);
    }

    // Bir oyuncunun ekranda görünen yazısını hazırlıyor
    string GetStatus(PlayerController player)
    {
        return player.playerName + "\nCan: " + player.Lives + "\nBomba: " + player.Bombs + "\nMermi: " + player.Ammo;
    }

    // Bir oyuncunun bütün canları bitince çalışıyor ve turu bitiriyor
    public void PlayerLost(PlayerController loser)
    {
        // İkisi aynı anda düşerse tur iki kez bitmesin diye
        if (IsRoundOver) return;
        IsRoundOver = true;

        // Kazananı bulup skorunu bir artırıyor
        int finishedRound = Round;
        PlayerController winner = loser == player1 ? player2 : player1;
        if (winner == player1) player1Wins++;
        else player2Wins++;

        // 2 turu kazanan varsa şampiyon yazısını, yoksa turu kimin kazandığını gösteriyor
        bool matchOver = player1Wins == WinsNeeded || player2Wins == WinsNeeded;
        if (matchOver)
            roundOverText.text = "Şampiyon " + winner.playerName + "!\nSkor " + Score;
        else
            roundOverText.text = finishedRound + ". Turu " + winner.playerName + " kazandı\nSkor " + Score;

        // Kazanma sesini çalıyor, doğru butonları gösteriyor ve oyunu donduruyor
        SoundManager.Play(matchOver ? matchWinSound : roundWinSound);
        nextRoundButton.SetActive(!matchOver);
        matchOverButtons.SetActive(matchOver);
        roundOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // "Sonraki Tur" butonu bunu çağırıyor
    public void NextRound()
    {
        SceneManager.LoadScene("Arena2");
    }

    // "Tekrar Oyna" butonu bunu çağırıyor
    public void PlayAgain()
    {
        StartNewMatch();
    }

    // Skoru sıfırlayıp ilk arenadan yeni bir maç başlatıyor
    public static void StartNewMatch()
    {
        ResetScore();
        SceneManager.LoadScene("Arena1");
    }
}
