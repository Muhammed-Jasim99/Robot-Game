using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance {  get; private set; }
    [SerializeField] private int score = 0;
    [SerializeField] TextMeshProUGUI scoretext;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
    public void updateScore()
    {
        score++;
        scoretext.text = score.ToString();
    }
}
