using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TotalScoreRataRata : MonoBehaviour
{
    public Text rataRataScoreText;

    void Start()
    {
        int totalScorePecahan = 0;
        int totalScoreBangun = 0;

        // Hitung total score pecahan
        for (int i = 1; i <= 5; i++)
        {
            string keyPecahan = "score_pecahan" + i;
            totalScorePecahan += PlayerPrefs.GetInt(keyPecahan, 0);
        }

        // Hitung total score bangun ruang
        for (int i = 1; i <= 3; i++)
        {
            string keyBangun = "score_bangun" + i;
            totalScoreBangun += PlayerPrefs.GetInt(keyBangun, 0);
        }

        // Hitung rata-rata total score dari kedua kategori
        int totalGame = 2;
        float rataRata = (totalScorePecahan + totalScoreBangun) / (float)totalGame;

        // Tampilkan hasil rata-rata dengan 2 desimal
        rataRataScoreText.text = rataRata.ToString("F2");
    }
}
