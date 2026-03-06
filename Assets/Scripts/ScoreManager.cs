using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance {  get; private set; }
    [SerializeField] private int score = 0;
    [SerializeField] private int playerHealth = 100;

    [SerializeField] TextMeshProUGUI scoretext;
    [SerializeField] TextMeshProUGUI healthtext;
    [SerializeField] TextMeshProUGUI gameovertext;
    private bool isPaused = false;
    [SerializeField] GameObject pauseMenu;
    [SerializeField] GameObject gameoverMenu;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
           // DontDestroyOnLoad(this.gameObject);
        }
        pauseMenu.SetActive(false);
        gameovertext.gameObject.SetActive(false);
        gameoverMenu.SetActive(false);
    }
    public void updateScore()
    {
        score++;
        scoretext.text = score.ToString();
        if(score == 20)
        {
            GameOver();
        }
    }
    public void updatePlayerHealth(int damage)
    {
        playerHealth -= damage;
        if (playerHealth <= 0)
        {
            GameOver();
        }
        healthtext.text = playerHealth.ToString();
    }
    private void GameOver()
    {
        gameovertext.gameObject.SetActive(true);
        if (score == 20)
        {
            gameovertext.text = "YOU WON";
        }
        Time.timeScale = 0f;
        gameoverMenu.SetActive(true);
        
    }

   public void PauseMenu()
    {
        if(isPaused)
        {
            pauseMenu.SetActive(false);
            Time.timeScale = 1f;
            isPaused = false;
        }
        else
        {
            pauseMenu.SetActive(true);
            Time.timeScale = 0f;
            isPaused = true;
        }
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
