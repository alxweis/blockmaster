using System.Collections;
using UnityEngine;

public class SceneManagement : Singleton<SceneManagement>
{
    [SerializeField] AudioSource musicSource;
    AudioLowPassFilter lowPassFilter;

    void Awake()
    {
        Application.targetFrameRate = (int)Screen.currentResolution.refreshRateRatio.value;
        Input.multiTouchEnabled = false;
        #if UNITY_ANDROID
        Input.backButtonLeavesApp = true;
        #endif
        lowPassFilter = GetComponent<AudioLowPassFilter>();
        StartCoroutine(SmoothMusicStart());
        SetMusic(GSettings.GetMusic());
    }

    IEnumerator SmoothMusicStart()
    {
        musicSource.time = Random.Range(0f, musicSource.clip.length * 0.8f);
        float endVol = musicSource.volume;
        float t = 0f;
        float fadeInDur = 0.3f;
        while (t < fadeInDur)
        {
            t += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(0f, endVol, t / fadeInDur);
            yield return null;
        }
    }

    public void SetMusic(bool value)
    {
        musicSource.mute = !value;
    }

    public void BlurMusic(bool value)
    {
        lowPassFilter.enabled = value;
    }
}
