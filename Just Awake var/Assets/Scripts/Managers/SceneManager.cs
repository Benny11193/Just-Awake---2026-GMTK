using System.Collections;
using UnityEngine;

public class SceneManager : MonoBehaviour
{
    public static SceneManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadToScene(string nextSceneName)
    {
        StartCoroutine(LoadSceneRoutine(nextSceneName));
    }

    IEnumerator LoadSceneRoutine(string nextSceneName)
    {
        yield return new WaitForSeconds(1.0f);
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
    }
}
