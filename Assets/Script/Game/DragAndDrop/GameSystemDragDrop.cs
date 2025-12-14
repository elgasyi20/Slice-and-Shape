using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameSystemDragDrop : MonoBehaviour
{
    public static GameSystemDragDrop instance;

    [Header("Data Permainan")]
    public bool GameAktif;
    public bool GameSelesai;
    public int Target, DataSaatIni;     
    
    [System.Serializable]
    public class LevelData
    {
        public GameObject panel;  // Panel untuk level ini
        public int target;        // Jumlah soal
    }

    [Header("Levels")]
    public LevelData[] levels;  // Array level

    [Header("Panels")]
    public GameObject PanelSkor;

    [Header("Komponen UI")]
    public Text Teks_Waktu;
    public Text Teks_Score;
    public RectTransform UI_Nyawa;

    [Header("Obj GUI")]
    public GameObject GUI_Pause;

    [Header("Timer Settings")] 
    public int initialTime = 480; 

    [System.Serializable]
    public class DataGame
    {
        public string Nama;
        public Sprite Gambar;
    }

    [Header("Settings")]
    public DataGame[] DataPermainan;

    [Space]
    public ParentDrop[] DropParent;
    public DragObject[] DragObj;

    private List<int> SoalSudahDitampilkan = new List<int>();

    // Data game instance
    public int DataLevel;
    private int DataWaktu;
    public int DataNyawa;
    public int DataScore;

    private void Awake()
    {
        instance = this;
    } 

    void Start()
    {
        if (levels == null || levels.Length == 0)
        {
            Debug.LogWarning("Levels array kosong! Isi di Inspector.");
            return;
        }

        ResetData();
        AcakSoal();
        SetTarget();

        // Aktifkan panel level pertama
        levels[0].panel.SetActive(true);

        GameAktif = true;
        GameSelesai = false;
        DataSaatIni = 0;
    }

    void SetTarget()
    {
        if (DataLevel >= 0 && DataLevel < levels.Length)
        {
            Target = levels[DataLevel].target;
        }
        else
        {
            Debug.LogWarning("DataLevel tidak valid: " + DataLevel);
            Target = 0;
        }
    }

    void ResetData()
    {
        DataWaktu = initialTime;
        DataScore = 0;
        DataLevel = 0;
        DataNyawa = 3;
        SoalSudahDitampilkan.Clear();
    }

    float s;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            AcakSoal();

        if (GameAktif && !GameSelesai)
        {
            if (DataWaktu > 0)
            {
                s += Time.deltaTime;
                if (s >= 1)
                {
                    DataWaktu--;
                    s = 0;
                }
            }
            if (DataWaktu <= 0)
            {
                GameAktif = false;
                GameSelesai = true;

                PindahKePanelSkor();
            }

            if (DataNyawa <= 0)
            {
                GameAktif = false;
                GameSelesai = true;
                PindahKePanelSkor();
            }

            if (DataSaatIni >= Target)
            {
                GameSelesai = true;
                GameAktif = false;                

               if (DataLevel < levels.Length - 1)  // Belum level terakhir
                {
                    // Deaktifkan panel level saat ini
                    levels[DataLevel].panel.SetActive(false);
                    
                    DataLevel++;
                    
                    // Aktifkan panel level baru
                    levels[DataLevel].panel.SetActive(true);
                    AcakSoal();
                    SetTarget();
                    GameAktif = true;
                    GameSelesai = false;
                    DataSaatIni = 0;
                    Debug.Log($"Naik ke Level {DataLevel}. DataSaatIni: {DataSaatIni}, Target: {Target}");
                }
                else  // Level terakhir selesai
                {
                    PindahKePanelSkor();
                }

            }
        }

        SetInfoUI();
    }

    private void PindahKePanelSkor()
    {
        GameSelesai = true;
        GameAktif = false;

        // Deaktifkan semua panel level
        foreach (var level in levels)
        {
            if (level.panel != null)
                level.panel.SetActive(false);
        }

        PanelSkor.SetActive(true);
        Debug.Log("Pindah ke panel selesai");
    }

    [HideInInspector] public List<int> _AcakSoal = new List<int>(); 
    [HideInInspector] public List<int> _AcakPos = new List<int>(); 

    public void AcakSoal()
    {
        _AcakSoal.Clear();
        _AcakPos.Clear();

        List<int> indexSoal = new List<int>();
        for (int i = 0; i < DataPermainan.Length; i++)
        {
            if (!SoalSudahDitampilkan.Contains(i))
            {
                indexSoal.Add(i);
            }
        }

        if (indexSoal.Count == 0)
        {
            Debug.Log("Semua soal sudah ditampilkan.");
            return; 
        }

        for (int i = 0; i < indexSoal.Count; i++)
        {
            int randIndex = Random.Range(i, indexSoal.Count);
            int temp = indexSoal[i];
            indexSoal[i] = indexSoal[randIndex];
            indexSoal[randIndex] = temp;
        }

        for (int i = 0; i < indexSoal.Count; i++)
        {
            _AcakSoal.Add(indexSoal[i]);
            SoalSudahDitampilkan.Add(indexSoal[i]); 
        }

        for (int i = 0; i < DragObj.Length; i++)
        {
            DragObj[i].ID = _AcakSoal[i];
            DragObj[i].Teks.text = DataPermainan[_AcakSoal[i]].Nama;
        }

        List<int> indexPos = new List<int>();
        for (int i = 0; i < DropParent.Length; i++)
            indexPos.Add(i);

        for (int i = 0; i < indexPos.Count; i++)
        {
            int randIndex = Random.Range(i, indexPos.Count);
            int temp = indexPos[i];
            indexPos[i] = indexPos[randIndex];
            indexPos[randIndex] = temp;
        }

        for (int i = 0; i < indexPos.Count; i++)
        {
            _AcakPos.Add(indexPos[i]);
        }

        for (int i = 0; i < DropParent.Length; i++)
        {
            DropParent[i].Drop.ID = DragObj[indexPos[i]].ID;
            DropParent[i].Gambar.sprite = DataPermainan[DropParent[i].Drop.ID].Gambar;
        }
    }

    public void SetInfoUI()
    {
        int Menit = Mathf.FloorToInt(DataWaktu / 60);
        int Detik = Mathf.FloorToInt(DataWaktu % 60);
        Teks_Waktu.text = string.Format("{0:00}:{1:00}", Menit, Detik); 
        Teks_Score.text = DataScore.ToString();

        UI_Nyawa.sizeDelta = new Vector2(96f * DataNyawa, 76f);
    }

    public void Btn_Pause(bool pause)
    {
        if(pause)
        {
            GameAktif = false;
            GUI_Pause.SetActive(true);
        }
        else
        {
            GameAktif = true;
            GUI_Pause.SetActive(false);
        }
    }

    public void RestartGameBangun()
    {
        // Reset data instance
        ResetData();

        // Reload scene
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}
