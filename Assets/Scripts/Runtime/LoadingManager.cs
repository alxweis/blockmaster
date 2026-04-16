using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI loadingText;
    [SerializeField] Image progressFill;
    [SerializeField] TextMeshProUGUI progressText;

    void Start()
    {
        //GGenerics.DeleteAll();
        StartCoroutine(CLoadAsync());
    }

    IEnumerator CLoadAsync()
    {
        string nextScene = GTutorial.GetId() == 0 ? "Level" : SceneLoader.Instance.GetNextScene();
        AsyncOperation operation = SceneManager.LoadSceneAsync(nextScene);

        float t = 0f;
        while (!operation.isDone)
        {
            t += Time.deltaTime;
            string s = "";
            for (int i = 0; i < (int)(2.5f * t) % 4; i++) s += ".";
            loadingText.text = "Loading" + s;

            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            progressFill.fillAmount = progress;
            progressText.text = (progress * 100f).ToString("0") + "%";
            yield return null;
        }
    }
}
