using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] bgmPlaylist;
    [SerializeField] private AudioClip correctAnswerClip, wrongAnswerClip;
    [SerializeField] private AudioClip passedTestClip, failedTestClip;
    [SerializeField] private AudioClip clickSound;

    private int currentBGMIndex = 0;

    void Awake()
    {
        // Falls noch kein globaler AudioSource existiert -> erstellen
        if (audioSource == null)
        {
            GameObject go = new GameObject("UIAudioSource");
            DontDestroyOnLoad(go); // optional, wenn zwischen Szenen behalten werden soll
            audioSource = go.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        // Alle Buttons in der Szene suchen
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Button button in buttons)
        {
            button.onClick.AddListener(() => PlayUIClickSound());
        }
    }

    public void PlayUIClickSound()
    {
        if (clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }


    public void OnTestFinish(bool playerVictory)
    {
        if (playerVictory)
        {
            audioSource.clip = passedTestClip;
            audioSource.loop = false;
            audioSource.Play();
        }
        else
        {
            audioSource.clip = failedTestClip;
            audioSource.loop = false;
            audioSource.Play();
        }
    }

    public void NextBGMClip()
    {
        currentBGMIndex = (currentBGMIndex + 1) % bgmPlaylist.Length;
        PlayBGMClip(currentBGMIndex);
    }
    private void PlayBGMClip(int index)
    {
        if (index >= 0 && index < bgmPlaylist.Length)
        {
            audioSource.clip = bgmPlaylist[index];
            audioSource.loop = true;
            audioSource.Play();
        }
    }
}
