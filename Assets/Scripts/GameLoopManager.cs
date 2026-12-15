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

    private readonly List<TargetBall> _activeBalls = new List<TargetBall>();
    private float _spawnTimer;
    private int _score;
    private bool _isGameOver;

    private void Start()
    {
        flaskMixer.OnFlaskChanged += CheckMatchWithFrontBall;
        SpawnBall();
    }

    private void OnDestroy()
    {
        if (flaskMixer != null)
            flaskMixer.OnFlaskChanged -= CheckMatchWithFrontBall;
    }

    private void Update()
    {
        if (_isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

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

    private void SpawnBall()
    {
        ColorRecipe recipe = recipeDatabase.GetRandomRecipe();
        TargetBall newBall = Instantiate(ballPrefab, spawnPoint.position, Quaternion.identity);
        newBall.Init(recipe, ballSpeed);
        _activeBalls.Add(newBall);
    }

    private void CheckMatchWithFrontBall()
    {
        if (_isGameOver || _activeBalls.Count == 0) return;

        TargetBall frontBall = _activeBalls[0];
        if (frontBall.Recipe.Matches(flaskMixer.RedCount, flaskMixer.YellowCount, flaskMixer.BlueCount))
        {
            _score += 10;
            uiManager.UpdateScore(_score);
            ballSpeed += speedIncreasePerHit;

            _activeBalls.RemoveAt(0);
            Destroy(frontBall.gameObject);
            flaskMixer.ClearFlask();

            if (_activeBalls.Count == 0)
            {
                _spawnTimer = 0f;
                SpawnBall();
            }
        }
    }

    private void TriggerGameOver()
    {
        _isGameOver = true;
        Debug.Log($"GAME OVER! Итоговый счёт: {_score}");
        if (uiManager != null)
            uiManager.ShowGameOver(_score);
    }
}