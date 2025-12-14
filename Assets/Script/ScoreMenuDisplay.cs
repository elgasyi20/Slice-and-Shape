using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreMenuDisplay : MonoBehaviour
{
    public Text HighScoreText;  
    public string scoreKey = "score_pecahan1";

    void Start()
    {
        // Ambil high score dari PlayerPrefs
        int highScore = PlayerPrefs.GetInt(scoreKey, 0);  // Default 0 jika belum ada
        
        // Tampilkan high score
        HighScoreText.text = highScore.ToString();
    }
}
