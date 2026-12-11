using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DataCarrying : MonoBehaviour
{
    public static DataCarrying Instance;

    [Header("References")]
    private Timer timer;
    private ScoreScript currency;

    [Header("Live Stats")]
    public float currentTime;
    public float score;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "PlayScene")
        {
            ResetRun();

            timer = FindAnyObjectByType<Timer>();
            currency = FindAnyObjectByType<ScoreScript>();
        }
    }

    private void Start()
    {
        timer = FindAnyObjectByType<Timer>();
        currency = FindAnyObjectByType<ScoreScript>();
    }

    private void Update()
    {
        if (timer != null)
            currentTime = timer.currentTime;

        if (currency != null)
            score = currency.score;
    }

    private void ResetRun()
    {
        score = 0;
    }
}