public class Enjoy : Window
{
    public void OnYes()
    {
        IARManager.Instance.RequestReview();
        Deactivate();
    }

    public void OnNo()
    {
        WindowManager.Instance.Activate("Feedback");
        Deactivate();
    }
}
