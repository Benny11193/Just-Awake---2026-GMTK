using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class SceneManager : MonoBehaviour
{
    public static SceneManager Instance { get; private set; }
    private Animator animator;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        animator = GetComponent<Animator>();
    }

    public void PlayTransitionAnimation(bool isFadeIn)
    {
        if (isFadeIn)
        {
            animator.Play("BlackBoardFadeIn");
        }
        else
        {
            animator.Play("BlackBoardFadeOut");
        }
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
