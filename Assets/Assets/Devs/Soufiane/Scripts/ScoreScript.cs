using TMPro;
using UnityEngine;

public class ScoreScript : MonoBehaviour
{
    private DataCarrying data;

    [Header("Currency")]
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private TextMeshProUGUI scoreText;
    public float currency;
    public float currencyIncrease;
    public float score = 0;

    void Start()
    {
        currency = 0;
        currencyIncrease = 1;
        score = 0;
    }

    public void AddCurrency(int currencyReward)
    {
        float gained = currencyReward * currencyIncrease;

        currency += gained;
    }

    public void AddScore(int scoreReward)
    {
        float gained = scoreReward;

        score += gained;
    }

    void Update()
    {
        currencyText.text = currency.ToString();
        scoreText.text = score.ToString();
    }
}
