using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLoopManager : MonoBehaviour
{
    [Header("Links")]
    public ColorRecipeDatabase recipeDatabase;
    public FlaskMixer flaskMixer;
    public TargetBall ballPrefab;
    public Transform spawnPoint;
    public Transform dangerLine;
    public GameUIManager uiManager;

    [Header("Balance")]
    public float spawnInterval = 2.5f;
    public float ballSpeed = 1.2f;
    public float speedIncreasePerHit = 0.03f;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip shootHitClip;

    public bool IsPaused { get; private set; }
    public bool IsGameOver { get; private set; }

    private readonly List<TargetBall> _activeBalls = new List<TargetBall>();
    private float _spawnTimer;
    private int _score;

    private void Start()
    {
        Time.timeScale = 1f;
        IsPaused = false;
        IsGameOver = false;

        flaskMixer.OnFlaskChanged += CheckMatchWithFrontBall;
        SpawnBall();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        if (flaskMixer != null)
            flaskMixer.OnFlaskChanged -= CheckMatchWithFrontBall;
    }

    private void Update()
    {
        if (IsGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
                RestartScene();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }

        if (IsPaused) return;

        _spawnTimer += Time.deltaTime;
        if (_spawnTimer >= spawnInterval)
        {
            _spawnTimer = 0f;
            SpawnBall();
        }

        if (_activeBalls.Count > 0)
        {
            TargetBall frontBall = _activeBalls[0];
            if (frontBall != null && frontBall.transform.position.y <= dangerLine.position.y)
            {
                TriggerGameOver();
            }
        }
    }

    public void TogglePause()
    {
        if (IsGameOver) return;

        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;

        if (uiManager != null)
            uiManager.SetPausePanel(IsPaused);
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SpawnBall()
    {
        ColorRecipe recipe = recipeDatabase.GetRandomRecipe();
        if (recipe == null || (recipe.redDrops == 0 && recipe.yellowDrops == 0 && recipe.blueDrops == 0))
            return;

        TargetBall newBall = Instantiate(ballPrefab, spawnPoint.position, Quaternion.identity);
        newBall.Init(recipe, ballSpeed);
        _activeBalls.Add(newBall);
    }


    private void CheckMatchWithFrontBall()
    {
        if (IsGameOver || _activeBalls.Count == 0) return;

        TargetBall frontBall = _activeBalls[0];
        if (frontBall.Recipe.Matches(flaskMixer.RedCount, flaskMixer.YellowCount, flaskMixer.BlueCount))
        {
            _score += 10;
            ballSpeed += speedIncreasePerHit;

            if (uiManager != null)
                uiManager.UpdateScore(_score);

            _activeBalls.RemoveAt(0);
            Destroy(frontBall.gameObject);
            flaskMixer.ClearFlask();

            if (audioSource != null && shootHitClip != null)
            {
                audioSource.pitch = Random.Range(0.95f, 1.08f);
                audioSource.PlayOneShot(shootHitClip);
            }

            if (_activeBalls.Count == 0)
            {
                _spawnTimer = 0f;
                SpawnBall();
            }
        }
    }


    private void TriggerGameOver()
    {
        IsGameOver = true;
        Time.timeScale = 0f;

        if (uiManager != null)
            uiManager.ShowGameOver(_score);
    }
}
