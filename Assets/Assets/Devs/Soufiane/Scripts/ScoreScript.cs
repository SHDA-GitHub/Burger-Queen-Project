
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreScript : MonoBehaviour
{
    private DataCarrying data;

    [Header("Currency")]
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Score Bar")]
    [SerializeField] private Image scoreBarImage;
    [SerializeField] private float ImageFill = 0f;
    [SerializeField] private float fillPerPoint = 0.1f;

    public float currency;
    public float currencyIncrease;
    public float score = 0;

    void Start()
    {
        currency = 0;
        currencyIncrease = 1;
        score = 0;

        UpdateScoreBar();
    }

    public void AddCurrency(int currencyReward)
    {
        float gained = currencyReward * currencyIncrease;
        currency += gained;
    }

    public void AddScore(int scoreReward)
    {
        score += scoreReward;

        ImageFill += scoreReward * fillPerPoint;

        ImageFill = Mathf.Clamp01(ImageFill);

        UpdateScoreBar();
    }

    private void UpdateScoreBar()
    {
        if (scoreBarImage != null)
        {
            scoreBarImage.fillAmount = ImageFill;
        }
    }

    void Update()
    {
        currencyText.text = currency.ToString();
        scoreText.text = score.ToString();
    }
}
