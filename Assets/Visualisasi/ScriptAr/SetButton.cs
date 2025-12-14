using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetButton : MonoBehaviour
{
    public GameObject bangunRuang;
    public GameObject rusuk;
    public GameObject jaring;
    public GameObject contoh;

    public Text textDeskripsi;
    public Text textNama;

    [Header("Nama Bangun Ruang")]
    public string namaBangunRuang;

    [TextArea]
    public string deskripsiBangun;
    [TextArea]
    public string deskripsiRusuk;
    [TextArea]
    public string deskripsiJaring;
    [TextArea]
    public string deskripsiContoh;

    void Start()
    {
        TampilkanBangun(); // default tampil bangun saat marker muncul
    }

    void SetAktif(bool b, bool r, bool j, bool c)
    {
        bangunRuang.SetActive(b);
        rusuk.SetActive(r);
        jaring.SetActive(j);
        contoh.SetActive(c);
    }

    public void TampilkanBangun()
    {
        SetAktif(true, false, false, false);
        textNama.text = namaBangunRuang;
        textDeskripsi.text = deskripsiBangun;
    }

    public void TampilkanRusuk()
    {
        SetAktif(false, true, false, false);
        textNama.text = namaBangunRuang;
        textDeskripsi.text = deskripsiRusuk;
    }

    public void TampilkanJaring()
    {
        SetAktif(false, false, true, false);
        textNama.text = namaBangunRuang;
        textDeskripsi.text = deskripsiJaring;
    }

    public void TampilkanContoh()
    {
        SetAktif(false, false, false, true);
        textNama.text = namaBangunRuang;
        textDeskripsi.text = deskripsiContoh;
    }
}
