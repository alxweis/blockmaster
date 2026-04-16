using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : Singleton<ScoreManager>
{

    [SerializeField] Image bar;
    [SerializeField] GameObject star1, star2, star3;

    int score, maxScore, specialMult, normalMult;
    float progress, rs1, rs2, rs3;

    float pos1 = 1f / 3; // Position of Star 1 on progressbar
    float pos2 = 2f / 3; // Position of Star 2 on progressbar

    void Awake()
    {
        normalMult = GConfig.Config().normalMult;
        specialMult = GConfig.Config().specialMult;

        maxScore = specialMult * GoalManager.Instance.TotalGoalAmount();

        rs1 = RelS(0f);
        rs2 = RelS(GConfig.Config().star2SpecialPercentage);
        rs3 = RelS(GConfig.Config().star3SpecialPercentage);
    }

    public int AddScore(int amount, ScoreType pt)
    {
        if (pt == ScoreType.Normal)
        {
            amount *= normalMult;
        }
        else if(pt == ScoreType.Special)
        {
            amount *= specialMult;
        }

        score += amount;
        return amount;
    }

    public void UpdateProgressBar(float dur)
    {
        float fixedProgress = Progress();
        DOTween.To(() => progress, x => progress = x, fixedProgress, dur).OnUpdate(() => { bar.fillAmount = progress; }).OnComplete(() =>
        {
            if (!star1.activeSelf && fixedProgress >= pos1)
            {
                ActivateStar(star1);
            }
            
            if (!star2.activeSelf && fixedProgress >= pos2)
            {
                ActivateStar(star2);
            }
            
            if (!star3.activeSelf && fixedProgress == 1f)
            {
                ActivateStar(star3);
            }
        });
    }
    
    int AbsS(float specialPercentage)
    {
        return (int)(specialMult * specialPercentage + normalMult * (1f - specialPercentage));
    }
    float RelS(float specialPercentage)
    {
        return Mathf.Clamp01((float)AbsS(specialPercentage) / specialMult);
    }

    public int Score()
    {
        return score;
    }
    float RelScore()
    {
        return Mathf.Clamp01((float)score / maxScore);
    }

    public float Progress()
    {
        float p = 0f;
        float x = RelScore();
        if(x <= rs1)
        {
            // Star 0-1
            p = (pos1 / rs1) * x;
        }
        else if(x <= rs2)
        {
            // Star 1-2
            p = ((pos2 - pos1) * (x - rs1) / (rs2 - rs1)) + pos1;
        }
        else if(x <= rs3)
        {
            // Star 2-3
            p = ((1f - pos2) * (x - rs2) / (rs3 - rs2)) + pos2;
        }
        else if (x > rs3)
        {
            // Star 3
            p = 1f;
        }
        return Mathf.Clamp01(p);
    }

    void ActivateStar(GameObject star)
    {
        Sequence seq = DOTween.Sequence();
        seq
            .OnStart(() =>
            {
                star.SetActive(true);
            })
            .Append(star.transform.DOPunchScale(Vector2.one * 2f, 0.4f, 0, 0f))
            .OnComplete(() =>
            {
                ParticleManager.Instance.EmitParticles(GParticles.ReachedStarParticles(), star.transform.position);
                star.transform.localScale = Vector2.one;
            });
        seq.Play();
    }

    public float Star1ProgressBarPosition()
    {
        return pos1;
    }
    public float Star2ProgressBarPosition()
    {
        return pos2;
    }
}

public enum ScoreType
{
    Normal,
    Special
};