using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class InputName : MonoBehaviour
{
    public InputField InputFieldName;
    public static string namePlayer;
    public Button buttonLanjut;

    public void InputPlayerName()
    {
        if (InputFieldName.text.Length > 0) //0 belum diisi nama, setelah diisi nama btn aktif
        {
            buttonLanjut.interactable = true;
        }
        else
        {
            buttonLanjut.interactable = false;
        }
    }

    public void ButtonLanjut(){
        namePlayer = InputFieldName.text;
        // Simpan ke PlayerPrefs supaya bisa dipanggil di scene lain
        PlayerPrefs.SetString("NamaPemain", namePlayer);
        SceneManager.LoadScene("Main Menu"); //loadscene ke game
    }
}
