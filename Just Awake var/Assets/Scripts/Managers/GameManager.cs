using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    public bool Paused;
    public GameObject player;
    public Vector3 startPoint;
    public GameObject[] Islands;

    [Header("UI")]
    [SerializeField] GameUIController gameUIController;

    bool generating;
    int minHeightYouAchieved;
    int theHeight; // the height we generated the islands last time

    private List<GameObject> islandBag = new List<GameObject>();
    private InputManager playerInput;
    private PlayerController playerController;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        playerInput = InputManager.Instance;
        playerController = PlayerController.Instance;

        Paused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Time.timeScale = 1f;
        SceneManager.Instance.PlayTransitionAnimation(false);

        ResetIslandBag();

        for (int i = 1; i <= 4; i++)
        {
            Vector3 RandomXZ = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized;
            Vector3 spawnPos = startPoint + new Vector3(RandomXZ.x, -i, RandomXZ.z) * 35f;
            GenerateIslandAt(spawnPos);
        }

        player.transform.position = startPoint;
        minHeightYouAchieved = (int)player.transform.position.y;
        theHeight = (int)player.transform.position.y;
    }

    void Update()
    {
        if(playerController.Dead)
        {
            Paused = false;
            playerInput.cursorLocked = false;
            LockInput();
        }

        PauseGame();

        if (playerController.Dead) return;

        if (minHeightYouAchieved > (int)player.transform.position.y)
        {
            minHeightYouAchieved = (int)player.transform.position.y;

            int heightDiff = Mathf.Abs(minHeightYouAchieved - theHeight);

            if (heightDiff > 70)
            {
                generating = true;
            }
            else if (heightDiff > 14)
            {
                float theProbability = 1f - Mathf.Pow((float)heightDiff, -1f / 35f);
                generating = (Random.Range(0f, 1f) < theProbability);
            }
            else
            {
                generating = false;
            }

            if (generating)
            {
                int islandCount = 1;
                float f = -1f * Mathf.Log(Random.Range(0f, 1f));
                if (f >= 3f) islandCount = 3;
                else if (f >= 1f) islandCount = (int)f;

                Vector3 playerPosition = player.transform.position;

                for (int i = 1; i <= islandCount; i++)
                {
                    Vector3 RandomXZ = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized;
                    Vector3 islandPositionXZ = Random.Range((i - 1) * 35f, i * 35f) * RandomXZ;

                    float islandPositionX = playerPosition.x + islandPositionXZ.x;
                    float islandPositionY = playerPosition.y - (i - 1) * (14f / islandCount) - Random.Range(0f, 14f / islandCount) - 140f;
                    float islandPositionZ = playerPosition.z + islandPositionXZ.z;

                    Vector3 spawnPos = new Vector3(islandPositionX, islandPositionY, islandPositionZ);

                    // 生成島嶼
                    GenerateIslandAt(spawnPos);

                    theHeight = (int)islandPositionY + 140;
                }

                generating = false;
            }
        }
    }

    private GameObject GenerateIslandAt(Vector3 spawnPosition)
    {
        GameObject prefabToSpawn = DrawIslandFromBag();
        if (prefabToSpawn == null) return null;

        GameObject island = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity, transform);
        return island;
    }

    private GameObject DrawIslandFromBag()
    {
        if (Islands == null || Islands.Length == 0) return null;

        if (islandBag.Count == 0)
        {
            ResetIslandBag();
        }

        int randomIndex = Random.Range(0, islandBag.Count);
        GameObject selectedPrefab = islandBag[randomIndex];
        islandBag.RemoveAt(randomIndex);

        return selectedPrefab;
    }

    private void ResetIslandBag()
    {
        islandBag.Clear();
        if (Islands != null && Islands.Length > 0)
        {
            islandBag.AddRange(Islands);
        }
    }

    private void PauseGame()
    {
        if (Paused)
        {
            playerInput.cursorLocked = false;
            playerInput.cursorInputForLook = false;
            playerInput.look = Vector2.zero;
            playerInput.jump = false;
            playerInput.deploy = false;
        }
        else
        {
            playerInput.cursorInputForLook = true;
        }
    }

    private void LockInput()
    {
        playerInput.cursorInputForLook = false;
        playerInput.move = Vector2.zero;
        playerInput.look = Vector2.zero;
        playerInput.sprint = false;
        playerInput.jump = false;
        playerInput.deploy = false;
    }

    public void TogglePause()
    {
        // Toggle the pause state
        Paused = Paused ? false : true;
        Cursor.lockState = Paused ? CursorLockMode.None : CursorLockMode.Locked;
        Time.timeScale = Paused ? 0f : 1f;

        // Update the UI based on the pause state
        gameUIController.PausePanelActive(Paused);
        gameUIController.ResetHintPanelTransform();
        if (!Paused) gameUIController.HintPanelActive(Paused);
    }

    public void ResumeButton()
    {
        Paused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Time.timeScale = 1f;
        gameUIController.PausePanelActive(Paused);
    }

    public void RestartButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }

    public void ExitButton()
    {
        Paused = false;
        Time.timeScale = 1f;
        SceneManager.Instance.PlayTransitionAnimation(true);
        SceneManager.Instance.LoadToScene("MainMenu");
    }
}