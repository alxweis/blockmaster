using UnityEngine;

public static class GSound
{
    public static Sound Sound(string name)
    {
        return SoundList().sounds.Find(o => o.name == name);
    }
    public static SoundList SoundList()
    {
        return Resources.Load<SoundList>("Sound List");
    }
}
