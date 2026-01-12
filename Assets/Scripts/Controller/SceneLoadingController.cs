using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoadingController : MonoBehaviour
{
    [SerializeField] private LoadingView loadingView;

    private LoadingModel model;

    void Awake()
    {
        model = new LoadingModel();
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadAsync(sceneName));
    }

    private IEnumerator LoadAsync(string sceneName)
    {
        loadingView.Show();

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            model.SetProgress(progress);
            loadingView.UpdateProgress(progress);

            if (progress >= 1f)
            {
                yield return new WaitForSeconds(0.3f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
