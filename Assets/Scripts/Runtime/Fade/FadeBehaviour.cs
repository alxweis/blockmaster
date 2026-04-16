public interface FadeBehaviour
{
    public void FadeIn();
    public void FadeOut();
}

public interface FadeBehaviourUI
{
    public void FadeIn();
    public void FadeOut(string defaultLayer, int defaultOrder);
}
