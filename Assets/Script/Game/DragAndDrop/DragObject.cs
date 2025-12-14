using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DragObject : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Vector2 startPosition;
    public GameObject dropZone;
    public bool boxSize;
    public AudioSource AudioOpsi;
    public AudioSource AudioBenar;
    public AudioSource AudioSalah;

    private Transform parentBeforeDrag;
    public int ID;
    public Text Teks;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        AudioOpsi.Play();
        startPosition = rectTransform.anchoredPosition;
        parentBeforeDrag = transform.parent; 
        transform.SetParent(transform.root); // biar selalu di atas saat drag
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // cari drop zone terdekat yg di-raycast
        GameObject targetDrop = GetDropZoneAtPointer(eventData);

        if (targetDrop != null)
        {
            DropPlace drop = targetDrop.GetComponent<DropPlace>();
            
            // Cek Nama sama, bukan ID (index array), jika gambar beda tapi jawaban sama maka benar
            if (drop != null && !drop.isFilled)
            {
                // Ambil Nama dari drop target dan dragged object
                string dropNama = GameSystemDragDrop.instance.DataPermainan[drop.ID].Nama;
                string draggedNama = GameSystemDragDrop.instance.DataPermainan[ID].Nama;
                
                // Cek apakah Nama sama
                if (dropNama == draggedNama && !string.IsNullOrEmpty(dropNama))
                {
                    transform.SetParent(drop.transform);
                    rectTransform.anchoredPosition = Vector2.zero;
                    rectTransform.localScale = Vector3.one;     
                    boxSize = true;

                    drop.isFilled = true;

                    //sistem skor nilai
                    AudioBenar.Play();
                    GameSystemDragDrop.instance.DataScore += 4;

                    GameSystemDragDrop.instance.DataSaatIni++;
                    return;
                }
            }
            
            AudioSalah.Play();
            //kurangi nyawa
            GameSystemDragDrop.instance.DataNyawa--;
        }

        //kembali ke posisi awal
        transform.SetParent(parentBeforeDrag);
        rectTransform.anchoredPosition = startPosition;
        boxSize = false;
    }

    // helper buat raycast ke UI drop zone
    private GameObject GetDropZoneAtPointer(PointerEventData eventData)
    {
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var res in results)
        {
            if (res.gameObject.CompareTag("Drop"))
            {
                return res.gameObject;
            }
        }
        return null;
    }
}
