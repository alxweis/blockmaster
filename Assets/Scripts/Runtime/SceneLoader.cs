using UnityEngine.SceneManagement;

public class SceneLoader : Singleton<SceneLoader>
{
    string nextScene = "";

    public void LoadScene(string name)
    {
        nextScene = name;
        SceneManager.LoadScene("Loading");
    }

    public string GetNextScene()
    {
        return nextScene == null || nextScene == "" ? "Home" : nextScene;
    }
    /*Dictionary<string, AsyncOperation> preloadedScenes;

    void Awake()
    {
        preloadedScenes = new Dictionary<string, AsyncOperation>();
    }

    public void LoadScene(string name)
    {
        PreloadScene(name);
        ActivateScene(name);
    }

    public void ActivateScene(string name)
    {
        if (!preloadedScenes.ContainsKey(name))
        {
            GLog.LogError("Scene " + name + " is not preloaded!");
        }
        Resources.UnloadUnusedAssets();
        preloadedScenes[name].allowSceneActivation = true;
        preloadedScenes.Remove(name);
    }

    public void PreloadScene(string name)
    {
        if (preloadedScenes.ContainsKey(name)) return;
        var operation = SceneManager.LoadSceneAsync(name);
        operation.allowSceneActivation = false;
        preloadedScenes.Add(name, operation);
    }

    public KeyValuePair<string, AsyncOperation> GetNextScene()
    {
        var kvp = preloadedScenes.ToList().LastOrDefault();
        if(GTutorial.GetId() == 0)
        {
            return new KeyValuePair<string, AsyncOperation>("Level", null);
        }
        else if(kvp.Equals(new KeyValuePair<string, AsyncOperation>()))
        {
            return new KeyValuePair<string, AsyncOperation>("Home", null);
        }
        else
        {
            return kvp;
        }
    }*/
}
