using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ResetScore : MonoBehaviour
{
    private string[] pecahanKeys = { "score_pecahan1", "score_pecahan2", "score_pecahan3", "score_pecahan4", "score_pecahan5" };
    private string[] bangunRuangKeys = { "score_bangun1", "score_bangun2", "score_bangun3" };

    public Button resetButton;  

    void Start()
    {
        //tambahkan listener
        if (resetButton != null)
        {
            resetButton.onClick.AddListener(ResetAllHighScores);
        }
        else
        {
            Debug.LogError("Button untuk reset high scores belum di-assign!");
        }
    }

    // Fungsi yang di-call saat button ditekan
    public void ResetAllHighScores()
    {
        // Hapus semua keys untuk game Pecahan
        foreach (string key in pecahanKeys)
        {
            if (PlayerPrefs.HasKey(key))  // Cek jika key ada
            {
                PlayerPrefs.DeleteKey(key);
                Debug.Log("Menghapus: " + key);
            }
        }

        // Hapus semua keys untuk game Bangun Ruang
        foreach (string key in bangunRuangKeys)
        {
            if (PlayerPrefs.HasKey(key))  // Cek jika key ada
            {
                PlayerPrefs.DeleteKey(key);
                Debug.Log("Menghapus: " + key);
            }
        }

        // Simpan perubahan
        PlayerPrefs.Save();

        // Reload scene
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}
