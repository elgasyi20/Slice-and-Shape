using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TotalBangunRuang : MonoBehaviour
{
    public Text totalScoreBangun;

    void Start()
    {
        int totalScore = 0;
        for (int i = 1; i <= 3; i++)
        {
            string key = "score_bangun" + i;
            totalScore += PlayerPrefs.GetInt(key, 0);
        }

        totalScoreBangun.text = totalScore.ToString();
    }
}
