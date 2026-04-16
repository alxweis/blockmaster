public class StartBoosterManager : Singleton<StartBoosterManager>
{
    public StartBooster bonbon, bomb, cookie;

    public void SetStartBooster()
    {
        GBooster.SetStartBooster(bonbon.IsOn(), bomb.IsOn(), cookie.IsOn());
    }

    public void DisableAllBoosters()
    {
        bonbon.SetToggle(false);
        bomb.SetToggle(false);
        cookie.SetToggle(false);
    }
}
