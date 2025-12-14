using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManagerPecahan : MonoBehaviour
{
    public static GameManagerPecahan instance;

    [Header("UI")]
    public Text timerText;
    public Text scoreText;
    public GameObject pausePanel;
    public GameObject gameOverPanel;

    [Header("Game Settings")]
    public float gameTime = 900f; // timer

    private float currentTime;
    private int score = 0;

    private bool isGamePaused = false;    // pause gameplay + timer

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    private void Start()
    {
        currentTime = gameTime;
        UpdateTimerUI();
        UpdateScoreUI();
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    private void Update()
    {
        if (isGamePaused)
        {
            // timer berhenti saat pause game
            return;
        }

        // timer tetap jalan walau quiz aktif
        currentTime -= Time.deltaTime;
        if(currentTime <= 0)
        {
            currentTime = 0;
            EndGame();
        }
        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void UpdateScoreUI()
    {
        scoreText.text = score.ToString();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    // Pause gameplay (mobil + fuel), timer tetap jalan
    public void PauseGameplay()
    {
        FuelController.instance.PauseFuel();
        Car.instance.PauseCar();
    }

    public void ResumeGameplay()
    {
        FuelController.instance.ResumeFuel();
        Car.instance.ResumeCar();
    }

    // Pause game (mobil + fuel + timer)
    public void PauseGame()
    {
        isGamePaused = true;
        pausePanel.SetActive(true);

        FuelController.instance.PauseFuel();
        Car.instance.PauseCar();
    }

    public void ResumeGame()
    {
        isGamePaused = false;
        pausePanel.SetActive(false);

        FuelController.instance.ResumeFuel();
        Car.instance.ResumeCar();
    }

    public void EndGame()
    {
        isGamePaused = true;
        gameOverPanel.SetActive(true);

        FuelController.instance.PauseFuel();
        Car.instance.PauseCar();

    }

    // Tombol pause UI, hapus sudah tidak perlu
    public void OnPauseButtonClicked()
    {
        if(isGamePaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    //restart game
    public void RestartGame()
    {
        // Memuat ulang scene
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public int CurrentScore
    {
        get { return score; }
    }

}
