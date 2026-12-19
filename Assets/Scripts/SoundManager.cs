using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Müzikleri, ses efektlerini ve buton seslerini çalan script.
// Sahne değişince silinmiyor, böylece müzik turlar arasında baştan başlamıyor.
public class SoundManager : MonoBehaviour
{
    static SoundManager instance;

    public AudioSource musicSource;
    public AudioSource effectSource;
    public AudioClip menuMusic;
    public AudioClip gameMusic;
    public AudioClip clickSound;

    // Her sahnede bir SoundManager var ama sadece ilki kalıyor, diğerleri kendini siliyor
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        // Sahne değişince silinmesin diye
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Bu obje silinirse sahne değişimini dinlemeyi bırakıyor
    void OnDestroy()
    {
        if (instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Yeni sahne açılınca doğru müziği seçiyor ve bütün butonlara tıklama sesi ekliyor
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusic(scene.name == "MainMenu" ? menuMusic : gameMusic);

        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include))
            button.onClick.AddListener(PlayClick);
    }

    // Aynı müzik zaten çalıyorsa baştan başlatmıyor
    void PlayMusic(AudioClip music)
    {
        if (musicSource.clip == music) return;
        musicSource.clip = music;
        musicSource.Play();
    }

    // Butona basma sesi
    void PlayClick()
    {
        Play(clickSound);
    }

    // Diğer scriptler ses efekti çalmak için bunu kullanıyor
    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (instance != null && clip != null) instance.effectSource.PlayOneShot(clip, volume);
    }
}
