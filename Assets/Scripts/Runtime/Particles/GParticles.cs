using UnityEngine;

public static class GParticles
{
    public static ParticleSystem WinParticles()
    {
        return Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/Win");
    }

    public static ParticleSystem Particles()
    {
        return Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/Particles");
    }

    public static ParticleSystem HammerParticles()
    {
        return Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/Hammer");
    }

    public static ParticleSystem NewItemParticles()
    {
        return Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/NewItem");
    }

    public static ParticleSystem ReachedStarParticles()
    {
        return Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/StarReached");
    }
}
