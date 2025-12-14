using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameBangunSelesai : MonoBehaviour
{
    public Text Teks_Score;
    public Text Teks_ScoreTertinggi;

    [Tooltip("Key PlayerPrefs untuk menyimpan score highscore scene ini")]
    public string scoreKey = "score_bangun1";

    void Start()
    {
        int currentScore = GameSystemDragDrop.instance.DataScore;
        int highScore = PlayerPrefs.GetInt(scoreKey, 0);

        if(currentScore >= highScore)
        {
            PlayerPrefs.SetInt(scoreKey, currentScore);
            highScore = currentScore;
            PlayerPrefs.Save();
        }

        Teks_Score.text = currentScore.ToString();
        Teks_ScoreTertinggi.text = highScore.ToString();
    }

}
