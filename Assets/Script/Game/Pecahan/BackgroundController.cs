using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    Transform cam;
    GameObject background; //ground plane

    void Start()
    {
        cam = Camera.main.transform;

        // Ground plane adalah child pertama
        background = transform.GetChild(0).gameObject;
    }

    private void LateUpdate()
    {
        transform.position = new Vector3(cam.position.x, transform.position.y, transform.position.z);
    }
}