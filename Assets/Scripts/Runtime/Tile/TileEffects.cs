using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileEffects : MonoBehaviour
{
    public LaserBeam laserBeam;
    public Ring ring;
    [SerializeField] ParticleSystem lights, sparkles, bigSparkles, newItemStars;

    public void PlayLights()
    {
        Instantiate(lights, transform, false);
    }
    public void PlaySparkles()
    {
        Instantiate(sparkles, transform, false);
    }
    public void PlayBigSparkles()
    {
        Instantiate(bigSparkles, transform, false);
    }
    public void PlayNewItemStars()
    {
        Instantiate(newItemStars, transform, false);
    }
}
