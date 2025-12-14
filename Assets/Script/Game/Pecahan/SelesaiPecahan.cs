using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelesaiPecahan : MonoBehaviour
{
    public Text ScorePecahan;
    public Text ScoreTertinggiPecahan;

    [Tooltip("Key PlayerPrefs untuk menyimpan score highscore scene ini")]
    public string scoreKey = "score_pecahan1";

    void Start()
    {
        if (GameManagerPecahan.instance == null)
        {
            Debug.LogError("GameManagerPecahan instance belum siap!");
            return;
        }

        int currentScore = GameManagerPecahan.instance.CurrentScore; // akses score
        int highScore = PlayerPrefs.GetInt(scoreKey, 0);

        if (currentScore >= highScore)
        {
            PlayerPrefs.SetInt(scoreKey, currentScore);
            highScore = currentScore; 
            PlayerPrefs.Save();
        }

        ScorePecahan.text = currentScore.ToString();
        ScoreTertinggiPecahan.text = highScore.ToString();
    }
}
