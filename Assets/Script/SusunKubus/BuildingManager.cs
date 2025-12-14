using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuildingManager : MonoBehaviour
{
    public GameObject cubePrefab; // prefab kubus
    public Material[] materials; // Array material
    public Button[] selectButtons; // button memilih material
    public Button resetButton; 
    public Button deleteButton; 

    private int selectedMaterialIndex = 0; // Index material yang dipilih
    private Dictionary<Vector3Int, GameObject> cubes = new Dictionary<Vector3Int, GameObject>(); // Tracking kubus berdasarkan posisi grid
    private GameObject centerCube; // Kubus pusat
    private Camera cam;
    private bool isDeleteMode = false;

    void Start()
    {
        cam = Camera.main;
        // Bersihkan dictionary jika ada sisa dari run sebelumnya
        cubes.Clear();

        // Instantiate kubus pusat
        centerCube = Instantiate(cubePrefab, Vector3.zero, Quaternion.identity);
        centerCube.GetComponent<MeshRenderer>().material = materials[0]; // Material default
        centerCube.GetComponent<Cube>().isCenter = true;
        cubes[new Vector3Int(0, 0, 0)] = centerCube;

        // Setup button pemilihan material
        for (int i = 0; i < selectButtons.Length; i++)
        {
            int index = i; // Capture untuk lambda
            selectButtons[i].onClick.AddListener(() => SelectMaterial(index));
        }

        // Setup button reset
        resetButton.onClick.AddListener(ResetCubes);

        // Setup button hapus
        deleteButton.onClick.AddListener(() => isDeleteMode = true);
    }

    void Update()
    {
        // Deteksi input
        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            Vector3 inputPos = Input.GetMouseButtonDown(0) ? Input.mousePosition : Input.GetTouch(0).position;
            Ray ray = cam.ScreenPointToRay(inputPos);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Cube hitCube = hit.collider.GetComponent<Cube>();
                if (hitCube != null)
                {
                    Vector3Int gridPos = Vector3Int.RoundToInt(hit.transform.position);

                    if (isDeleteMode)
                    {
                        // Hapus kubus jika bukan pusat
                        if (!hitCube.isCenter)
                        {
                            Destroy(cubes[gridPos]);
                            cubes.Remove(gridPos);
                        }
                    }
                    else
                    {
                        // Mode build, hitung posisi baru berdasarkan sisi
                        Vector3 normal = hit.normal; // Normal sisi yang dipilih
                        Vector3Int newPos = gridPos + Vector3Int.RoundToInt(normal);

                        // Jika posisi kosong, tempatkan kubus baru
                        if (!cubes.ContainsKey(newPos))
                        {
                            GameObject newCube = Instantiate(cubePrefab, newPos, Quaternion.identity);
                            newCube.GetComponent<MeshRenderer>().material = materials[selectedMaterialIndex];
                            cubes[newPos] = newCube;
                        }
                    }
                }
            }
        }
    }

    void SelectMaterial(int index)
    {
        selectedMaterialIndex = index;
        isDeleteMode = false; // Matikan mode hapus saat memilih material
        Debug.Log("Selected material index: " + index); // Debug log
    }

    void ResetCubes()
    {
        List<Vector3Int> keysToRemove = new List<Vector3Int>();
        foreach (var kvp in cubes)
        {
            if (!kvp.Value.GetComponent<Cube>().isCenter)
            {
                Destroy(kvp.Value);
                keysToRemove.Add(kvp.Key);
            }
        }
        foreach (var key in keysToRemove)
        {
            cubes.Remove(key);
        }
    }
}