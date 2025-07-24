using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public bool isGameOver = false;
    public int killCount = 0;
    public int score = 0;
    public float multiplier = 1f;
    private int comboKillCount = 0;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    public void AddKill()
    {
        killCount++;
        comboKillCount++;
        UpdateMultiplier();
         int pointsEarned = Mathf.RoundToInt(10 * multiplier); 
        score += pointsEarned;
      Debug.Log($"Kill: {killCount}, Combo: {comboKillCount}, Multiplier: x{multiplier}, Score: {score}");

    }
   void UpdateMultiplier()
    {
        if (comboKillCount >= 10)
            multiplier = 3f;
        else if (comboKillCount >= 5)
            multiplier = 2f;
        else if (comboKillCount >= 3)
            multiplier = 1.5f;
        else
            multiplier = 1f;
    }

    public void RestartGame()
    {   
        isGameOver = false;
        killCount = 0;
        score=0;
        Time.timeScale = 1f; // Khôi phục thời gian game
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
   public void ResetCombo()
    {
        comboKillCount = 0;
        multiplier = 1f; // Reset multiplier
    }

   
}
