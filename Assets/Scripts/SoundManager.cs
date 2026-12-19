using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Plays the music, the sound effects and the button clicks.
// It survives scene loads, so the game music does not restart between rounds.
public class SoundManager : MonoBehaviour
{
    static SoundManager instance;

    public AudioSource musicSource;
    public AudioSource effectSource;
    public AudioClip menuMusic;
    public AudioClip gameMusic;
    public AudioClip clickSound;

    void Awake()
    {
        // Every scene has a SoundManager, only the first one stays.
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusic(scene.name == "MainMenu" ? menuMusic : gameMusic);

        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include))
            button.onClick.AddListener(PlayClick);
    }

    void PlayMusic(AudioClip music)
    {
        if (musicSource.clip == music) return;
        musicSource.clip = music;
        musicSource.Play();
    }

    void PlayClick()
    {
        Play(clickSound);
    }

    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (instance != null && clip != null) instance.effectSource.PlayOneShot(clip, volume);
    }
}
