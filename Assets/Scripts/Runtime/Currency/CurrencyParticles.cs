using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CurrencyParticles : MonoBehaviour
{
	/*[SerializeField] Currency currency;
	[SerializeField] TextMeshProUGUI amountText;
    [Range(0.1f, 10f)] [SerializeField] float destinationRadius = 1f;
    [Range(0f, 0.95f)] [SerializeField] float delayRate = 0f;
    [Range(0.001f, 100f)] [SerializeField] float maxSpeed = 1f;
    [SerializeField] Movement movement;
    
    const int MaxParticleAmount = 15;
    bool counterStarted;
    int amount;
    List<CurrencyDisplay> cds;
	Transform destination;
	ParticleSystem ps;
	static ParticleSystem.Particle[] particles = new ParticleSystem.Particle[MaxParticleAmount];

    enum Movement
    {
        Linear,
        Smooth,
        Sphere,
    }

    void Awake()
	{
		ps = GetComponent<ParticleSystem>();
        cds = new List<CurrencyDisplay>();
	}

	public void Emit(int amount)
	{
        InputManager.Instance.AddRunningAction();
		InputManager.Instance.Lock();
        
        this.amount = amount;
        amountText.text = "+" + amount.ToString() + GCurrency.IconTag(currency);
        cds = GCurrency.AllCurrencyDisplays(currency);
        if(cds != null && cds.Count > 0)
        {
            destination = cds[cds.Count - 1].attractor;
            var emission = ps.emission;
            emission.SetBurst(0, new ParticleSystem.Burst(0f, Mathf.Min(amount, MaxParticleAmount), 1, 0f));
            ps.Play();
        }
	}

	void Update()
	{
        Move();
	}

    void Move()
    {
        if (ps == null || ps.particleCount == 0) return;

        int count = ps.GetParticles(particles);
        var dstPos = GetDestinationPos();

        for (var i = 0; i < count; i++)
        {
            // Attracted
            var p = particles[i];
            if (0f < p.remainingLifetime && Vector2.Distance(p.position, dstPos) < destinationRadius)
            {
                p.remainingLifetime = 0f;
                particles[i] = p;

                if(!counterStarted)
                {
                    CountUp();
                }
                continue;
            }

            // Calc attracting time
            var delayTime = p.startLifetime * delayRate;
            var duration = p.startLifetime - delayTime;
            var time = Mathf.Max(0, p.startLifetime - p.remainingLifetime - delayTime);

            // Delay
            if (time <= 0) continue;

            // Attract
            p.position = GetMovePos(p.position, dstPos, duration, time);
            p.velocity *= 0.5f;
            particles[i] = p;
        }

        ps.SetParticles(particles, count);
    }

    void CountUp()
    {
        counterStarted = true;
        foreach (var i in cds)
        {
            i.CountUp(amount);
        }
    }

    Vector2 GetDestinationPos()
    {
        var dstPos = destination.position;
        if (ps.main.simulationSpace == ParticleSystemSimulationSpace.Local)
        {
            dstPos = ps.transform.InverseTransformPoint(dstPos);
        }
        return dstPos;
    }

    Vector2 GetMovePos(Vector2 current, Vector2 target, float duration, float time)
    {
        var speed = maxSpeed;
        switch (movement)
        {
            case Movement.Linear:
                speed /= duration;
                break;
            case Movement.Smooth:
                target = Vector2.Lerp(current, target, time / duration);
                break;
            case Movement.Sphere:
                target = Vector3.Slerp(current, target, time / duration);
                break;
        }

        return Vector2.MoveTowards(current, target, speed);
    }

    void OnDestroy()
	{
		InputManager.Instance.RemoveRunningAction();
		if (transform.parent.childCount == 1)
		{
			InputManager.Instance.Unlock();
		}
	}*/
}