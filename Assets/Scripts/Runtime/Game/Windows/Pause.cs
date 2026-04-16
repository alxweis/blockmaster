using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Pause : Window
{
    [SerializeField] Toggle musicToggle, soundToggle;
    [SerializeField] Image musicImage, soundImage;

    void Start()
    {
        musicToggle.isOn = GSettings.GetMusic();
        soundToggle.isOn = GSettings.GetSound();
        SetMusicImage();
        SetSoundImage();
    }

    public void OnQuitButton()
    {
        if(LevelManager.Instance.InGameplay())
        {
            WindowManager.Instance.Activate("Quit");
        }
        else
        {
            SceneLoader.Instance.LoadScene("Home");
        }
    }

    public void OnMusicToggle(bool value)
    {
        GSettings.SetMusic(value);
        SceneManagement.Instance.SetMusic(value);
        SetMusicImage();
    }
    public void OnSoundToggle(bool value)
    {
        GSettings.SetSound(value);
        SetSoundImage();
    }

    public void SetMusicImage()
    {
        string set = GSettings.GetMusic() ? "" : " Off";
        musicImage.sprite = Resources.Load<Sprite>("Art/Icons/Music" + set);
    }
    public void SetSoundImage()
    {
        string set = GSettings.GetSound() ? "" : " Off";
        soundImage.sprite = Resources.Load<Sprite>("Art/Icons/Sound" + set);
    }
}
