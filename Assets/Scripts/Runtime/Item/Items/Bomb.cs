using System.Collections;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class Bomb : ItemBehaviour
{
    [SerializeField] TextMeshPro counterText;
    int counter;
    Sequence seq;
    ParticleSystem sparkles;
    bool placed;

    void Start()
    {
        int minCount = 12;
        int maxCount = 18;
        counter = Mathf.RoundToInt(minCount + (maxCount - minCount) * (1 - GameBoard.Instance.ChanceToFail()) + Random.Range(-1f, 1f));
        counterText.text = counter.ToString();
        sparkles = transform.GetChild(1).GetComponent<ParticleSystem>();
    }

    void Update()
    {

    }

    public override void PreHit(int amount = 1)
    {

    }

    public override void OnMove()
    {
        if (!placed)
        {
            sparkles.Play();
            AudioManager.Instance.PlaySound("bombfuse");
            placed = true;
        }
        else
        {
            counter--;
            counterText.text = counter.ToString();

            if (counter < 4)
            {
                if (seq == null)
                {
                    seq = GTile.PulseTextColor(counterText, 1f, Color.red);
                    var emission = sparkles.emission;
                    var burst = emission.GetBurst(0);
                    burst.count = 50;
                    emission.SetBurst(0, burst);
                }
            }

            if (counter < 1)
            {
                StartCoroutine(Explode());
            }
        }
    }

    IEnumerator Explode()
    {
        yield return new WaitUntil(() => GameBoard.Instance.NoActionsRun());
        GameBoard.Instance.Loose(LevelExit.BombExplodes);
    }

    protected override void Hit(int amount = 1)
    {

    }

    public override void Destroy()
    {
        LevelManager.Instance.RemoveBomb();
        Instantiate(Resources.Load<ParticleSystem>("Prefabs/Effects/ParticleSystems/Bomb/Destroy_Bomb"), transform.position, Quaternion.identity);
        if (seq != null)
        {
            seq.Kill();
        }
        DestroyImmediate(gameObject);
    }
}