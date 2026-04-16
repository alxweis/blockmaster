using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class Win : Window
{
    [SerializeField] TextMeshProUGUI scoreText, levelText;
    [SerializeField] Transform goals;
    [SerializeField] Transform goalsContainer;
    [SerializeField] Transform reward;
    [SerializeField] Transform rewardContainer;
    [SerializeField] Transform star1, star2, star3;
    Sequence seqStar1, seqStar2, seqStar3, seqScore, seqReward;
    bool animRunning, skip;

    void Start()
    {
        levelText.text = "Level " + GLevel.LevelIndex().ToString();

        GameObject goalDisplay = GGoalDisplay.GoalDisplay();
        ItemGroupDict goalDict = LevelManager.Instance.Level().groupDict;

        #region Set goals
        foreach (string name in goalDict.Keys)
        {
            if (!GItemGroup.Group(name).isGoal) continue;
            GoalDisplay clone = Instantiate(goalDisplay, goalsContainer, false).GetComponent<GoalDisplay>();
            clone.SetIcon(GItemGroup.Group(name).icon);
            clone.SetAmountByTotal(Mathf.Min(goalDict[name] - GoalManager.Instance.GoalDis(name).GetGoalAmount(), goalDict[name]), goalDict[name]);
        }
        #endregion

        #region Payout Reward
        reward.GetComponent<CanvasGroup>().alpha = 0f;

        #region Star Reward
        float progress = ScoreManager.Instance.Progress();
        int starReward = 1;
        if (progress > ScoreManager.Instance.Star2ProgressBarPosition())
        {
            starReward = 2;
        }
        if (progress == 1f)
        {
            starReward = 3;
        }
        GReward.SetStarReward(starReward);
        #endregion

        int min = 7, max = 10;
        int coinAmount = GTutorial.IsActive() ? max : Random.Range(min, max);

        RewardVisual coinRewardVisual = Instantiate(GReward.Visual(), rewardContainer, false);
        coinRewardVisual.icon.sprite = GCurrency.MultyIcon(Currency.Coins);
        coinRewardVisual.text.text = "+" + coinAmount + "<sprite=1>";
        GReward.SetCoinReward(coinAmount);

        if (!GTutorial.IsActive())
        {
            List<Chest> selection = new List<Chest>();
            foreach (Chest c in GChest.ChestConfig().chests)
            {
                if (c.ShouldPayout()) selection.Add(c);
            }
            if (selection.Count > 0)
            {
                Chest chest = selection.OrderByDescending(o => (int)o.type).First();
                RewardVisual chestRewardVisual = Instantiate(GReward.Visual(), rewardContainer, false);
                chestRewardVisual.icon.sprite = chest.iconClosed;
                chestRewardVisual.text.text = chest.Name();
                GReward.SetChestReward(chest.type);
            }
        }

        GReward.SetIsLevelReward(true);
        #endregion

        GLevel.LevelUp();

        if (GTutorial.IsActive())
        {
            GTutorial.IncreaseId();
        }

        StartCoroutine(AnimateStats());
    }

    IEnumerator AnimateStats()
    {
        animRunning = true;

        float progress = ScoreManager.Instance.Progress();

        yield return new WaitForSeconds(0.4f);
        seqStar1 = StarSequence(star1);

        if (progress > ScoreManager.Instance.Star2ProgressBarPosition())
        {
            yield return new WaitForSeconds(0.2f);
            seqStar2 = StarSequence(star2);
        }
        if (progress == 1f)
        {
            yield return new WaitForSeconds(0.2f);
            seqStar3 = StarSequence(star3);
        }

        yield return new WaitForSeconds(0.2f);
        seqScore = ScoreSequence();

        yield return seqScore.WaitForCompletion();

        seqReward = StatSequence(reward);
        yield return seqReward.WaitForCompletion();

        animRunning = false;
    }

    public void OnHomeButton()
    {
        OnNextButton();
    }

    public void OnNextButton()
    {
        InputManager.Instance.Lock();
        StopAllCoroutines();
        StartCoroutine(IOnNextButton());
    }

    IEnumerator IOnNextButton()
    {
        if (animRunning)
        {
            skip = true;

            #region Complete Animations
            float progress = ScoreManager.Instance.Progress();

            if (seqStar1 == null)
            {
                StarSequence(star1);
            }

            if (seqStar2 == null && progress > (2f / 3))
            {
                StarSequence(star2);
            }

            if (seqStar3 == null && progress == 1f)
            {
                StarSequence(star3);
            }

            if (seqScore == null)
            {
                ScoreSequence();
            }

            if(seqReward == null)
            {
                StatSequence(reward);
            }
            #endregion

            yield return new WaitForSeconds(0.4f);
        }
        SceneLoader.Instance.LoadScene("Home");
    }

    Sequence StarSequence(Transform star)
    {
        Sequence seq = DOTween.Sequence();
        seq
            .OnStart(() =>
            {
                star.gameObject.SetActive(true);
                star.localPosition = new Vector2(0f, 900f);
                star.localScale = Vector2.one * 1.5f;
            })
            .Append(star.DOLocalMove(Vector2.zero, 0.15f))
            .Join(star.DOScale(Vector2.one, 0.15f))
            .OnUpdate(() =>
            {
                if (skip)
                {
                    seq.Complete();
                }
            })
            .OnComplete(() =>
            {
                ParticleManager.Instance.EmitParticles(GParticles.WinParticles(), star.position);
            });

        seq.Play();
        return seq;
    }
    Sequence ScoreSequence()
    {
        int i = 0;

        Sequence highlight = DOTween.Sequence();
        highlight
            .Append(scoreText.transform.DOScale(new Vector2(1.1f, 1f), 0.05f))
            .SetLoops(-1, LoopType.Yoyo)
            .OnKill(() => { scoreText.transform.localScale = Vector2.one; });
        highlight.Play();

        Sequence seq = DOTween.Sequence();
        seq
            .Append(DOTween.To(() => i, x => i = x, ScoreManager.Instance.Score(), 0.5f))
            .OnUpdate(() =>
            {
                scoreText.text = "Score: " + i.ToNString();
                if (skip)
                {
                    seq.Complete();
                }
            })
            .OnComplete(() =>
            {
                highlight.Kill();
            });

        seq.Play();
        return seq;
    }
    Sequence StatSequence(Transform parent)
    {
        float dur = 0.2f;
        Sequence seq = DOTween.Sequence();
        seq
            .OnStart(() =>
            {
                parent.GetComponent<CanvasGroup>().alpha = 0f;
            })
            .Append(parent.GetComponent<CanvasGroup>().DOFade(1f, dur))
            .Join(parent.DOPunchScale(Vector2.one * 0.02f, dur))
            .OnUpdate(() =>
            {
                if (skip)
                {
                    seq.Complete();
                }
            });

        seq.Play();
        return seq;
    }

    void OnApplicationQuit()
    {
        GReward.PayoutPendingLevelReward();
    }
}