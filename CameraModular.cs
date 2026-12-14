using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraModular : MonoBehaviour
{
    public bool StartOn;
    public Camera cam;
    void Start()
    {
        cam = GetComponent<Camera>();
        if (!StartOn)
        {
            cam.enabled = false;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Anchor")
        {
            cam.enabled = true;
        }
    }
    void OnTriggerStay(Collider other)
    {
        if (other.tag == "Anchor")
        {
            cam.enabled = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Anchor")
        {
            cam.enabled = false;
        }
    }
}
