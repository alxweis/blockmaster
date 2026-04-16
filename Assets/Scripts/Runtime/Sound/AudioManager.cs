using UnityEngine;

public class AudioManager : Singleton<AudioManager>
{
    public void PlaySound(string name, bool loop = false, bool forceToPlay = false)
    {
        if (!GSettings.GetSound())
            return;

        Sound s = GSound.Sound(name);
        if (s != null)
        {
            AudioSource existingSource = ExistingSourceOfSound(s);
            if (existingSource == null || forceToPlay)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.clip = s.clip;
                source.volume = s.volume;
                source.pitch = s.pitch;
                if (loop) source.loop = true;
                source.Play();
                if (!loop) Destroy(source, s.clip.length);
            }
            else
            {
                existingSource.Play();
            }
        }
        else
        {
            GLog.LogError("Sound " + name + " not found!");
        }
    }

    public void StopSound(string name)
    {
        Sound s = GSound.Sound(name);
        if (s != null)
        {
            AudioSource existingSource = ExistingSourceOfSound(s);
            if (existingSource == null)
            {
                GLog.LogError("AudioSource with clip " + name + " not found!");
            }
            else
            {
                Destroy(existingSource);
            }
        }
        else
        {
            GLog.LogError("Sound " + name + " not found!");
        }
    }

    AudioSource ExistingSourceOfSound(Sound s)
    {
        foreach (AudioSource source in gameObject.GetComponents<AudioSource>())
        {
            if (source.clip == s.clip) return source;
        }
        return null;
    }
}
