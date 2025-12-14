using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NamePlayer : MonoBehaviour
{
    public Text textNamePlayer;

    // Start is called before the first frame update
    void Start()
    {
        // Ambil nama dari PlayerPrefs
        string nama = PlayerPrefs.GetString("NamaPemain", "Player");

        // Tampilkan nama dan skor
        textNamePlayer.text = nama;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
