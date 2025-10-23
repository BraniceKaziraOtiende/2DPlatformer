using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player Stats")]
    public int playerLives = 3;
    private int currentLives;

    [Header("UI References")]
    public Text livesText;
    public Text timerText;

    [Header("Respawn Settings")]
    public Transform defaultSpawnPoint;
    private Vector3 lastCheckpointPosition;

    [Header("Timer Settings")]
    public float gameTime = 180f; // 3 minutes
    private float currentTime;
    private bool isGameActive = true;

    private GameObject player;

    void Awake()
    {
        // Ensure only one instance of GameManager exists
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // persist across scenes
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        FindPlayerAndInitialize();
    }

    void Update()
    {
        if (isGameActive)
        {
            UpdateTimer();
        }
    }

    void FindPlayerAndInitialize()
    {
        player = GameObject.FindGameObjectWithTag("Player");

        // If no player is found, return early
        if (player == null)
        {
            Debug.LogWarning("Player not found in the scene!");
            return;
        }

        // Set spawn point to player’s start position if none provided
        if (defaultSpawnPoint == null)
        {
            GameObject spawnObj = new GameObject("DefaultSpawnPoint");
            spawnObj.transform.position = player.transform.position;
            defaultSpawnPoint = spawnObj.transform;
        }

        lastCheckpointPosition = defaultSpawnPoint.position;

        // Initialize lives and timer
        currentLives = playerLives;
        currentTime = gameTime;
        UpdateLivesUI();
    }

    void UpdateTimer()
    {
        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            currentTime = 0;
            GameOver();
        }

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    public void PlayerDied()
    {
        currentLives--;
        UpdateLivesUI();

        if (currentLives > 0)
        {
            StartCoroutine(RespawnPlayer());
        }
        else
        {
            GameOver();
        }
    }

    IEnumerator RespawnPlayer()
    {
        yield return new WaitForSeconds(0.5f);

        if (player != null)
        {
            player.transform.position = lastCheckpointPosition;

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }

            Debug.Log("Player respawned at checkpoint: " + lastCheckpointPosition);
        }
    }

    public void SetCheckpoint(Vector3 position)
    {
        lastCheckpointPosition = position;
        Debug.Log("Checkpoint saved at: " + position);
    }

    void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text = "x" + currentLives;
        }
    }

    void GameOver()
    {
        isGameActive = false;
        Time.timeScale = 1f; // keep normal speed
        Debug.Log("Game Over! Loading End Scene...");
        SceneManager.LoadScene("EndGameScene"); // load your end game scene
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene-ALU");
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
