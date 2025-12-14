using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TotalScorePecahan : MonoBehaviour
{
    public Text totalScorePecahan;

    void Start()
    {
        int totalScore = 0;
        for (int i = 1; i <= 5; i++)
        {
            string key = "score_pecahan" + i;
            totalScore += PlayerPrefs.GetInt(key, 0);
        }

        totalScorePecahan.text = totalScore.ToString();
    }
}
