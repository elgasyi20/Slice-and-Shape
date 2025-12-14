using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public Transform target; // Kubus yang akan diorbit
    public float speed = 100f; // Kecepatan rotasi

    private string sumbu;
    private bool putar;
    private Quaternion defaultRotation;
    private Vector3 defaultPosition; // Menyimpan posisi default

    void Start()
    {
        // Simpan rotasi dan posisi awal saat pertama kali objek aktif
        defaultRotation = transform.rotation;
        defaultPosition = transform.position; 
    }

    // Update is called once per frame
    void Update()
    {
        if (putar)
        {
            Vector3 axisVector = Vector3.zero;
            switch (sumbu.ToUpper())
            {
                case "UP":
                    axisVector = transform.right; //atas
                    break;
                case "DOWN":
                    axisVector = -transform.right; //bawah
                    break;
                case "KIRI":
                    axisVector = transform.up; //kiri
                    break;
                case "KANAN":
                    axisVector = -transform.up; //kanan
                    break;
            }

            // Putar kamera di sekitar target
            transform.RotateAround(target.position, axisVector, speed * Time.deltaTime);
        }
    }

    public void RotateUp(string sumbu)
    {
        this.sumbu = sumbu;
        putar = true;
    }

    public void StopRotation()
    {
        putar = false;
    }

    public void ResetPosisi()
    {
        transform.rotation = defaultRotation;
        transform.position = defaultPosition;
    }
}