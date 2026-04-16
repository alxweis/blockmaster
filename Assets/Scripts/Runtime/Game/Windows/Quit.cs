public class Quit : Window
{
    public void OnQuitButton()
    {
        GameBoard.Instance.Loose(LevelExit.Quit);
    }
}
