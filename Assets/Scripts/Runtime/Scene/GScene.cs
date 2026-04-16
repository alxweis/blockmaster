using UnityEngine.SceneManagement;

public static class GScene
{
    public static Scene CurScene()
    {
        if (SceneManager.GetActiveScene().name == "Home")
        {
            return Scene.Home;
        }
        return Scene.Level;
    }
}

public enum Scene
{
    None,
    Home,
    Level
}