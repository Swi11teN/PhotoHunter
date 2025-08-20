using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraController : MonoBehaviour
{
    public GameObject light;
    public GameObject viewfinder;
    public RawImage screenshotImage;
    public GameObject screenshot;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Animals"))
                {
                    Debug.Log("Animals");
                    light.SetActive(true);
                    viewfinder.SetActive(false);
                    Invoke("LightOff", 0.5f);
                    string filename = "Screenshot.png";

                    ScreenCapture.CaptureScreenshot(filename);
                    StartCoroutine(UpdateScreenshot(filename));
                    Invoke("PhotoOff", 1.5f);
                }
            }
        }
    }

    private void LightOff()
    {
        light.SetActive(false);
        viewfinder.SetActive(true);
        screenshot.SetActive(true);
    }

    private void PhotoOff()
    {
        screenshot.SetActive(false);
    }

    IEnumerator UpdateScreenshot(string filename)
    {
        yield return new WaitForSeconds(0.1f);

        Texture2D photo = new Texture2D(1, 1);
        photo.LoadImage(System.IO.File.ReadAllBytes(filename));
        screenshotImage.texture = photo;
    }
}
