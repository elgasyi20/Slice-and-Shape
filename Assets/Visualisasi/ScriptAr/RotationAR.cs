using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotationAR : MonoBehaviour

{
    public float speed = 3;

    private string sumbu;
    private bool putar;
    private Quaternion defaultRotation;

    void Start()
    {
        // Simpan rotasi awal saat pertama kali objek aktif
        defaultRotation = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        if (putar)
        {
            Vector3 rightAxis = Camera.main.transform.right;  // kanan layar user
            Vector3 upAxis = Camera.main.transform.up;        // atas layar user

            if (sumbu.ToUpper().Equals("UP"))
            {
                transform.Rotate(Vector3.right * speed, Space.World);
            }

            if (sumbu.ToUpper().Equals("DOWN"))
            {
                transform.Rotate(Vector3.left * speed, Space.World);
            }

            if (sumbu.ToUpper().Equals("KANAN"))
            {
                transform.Rotate(Vector3.down * speed, Space.World);
            }

            if (sumbu.ToUpper().Equals("KIRI"))
            {
                transform.Rotate(Vector3.up * speed, Space.World);
            }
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
    }
}
