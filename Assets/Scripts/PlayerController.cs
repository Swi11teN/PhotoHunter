using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private int speed = 20;
    private float horizontal;
    private float vertical;
    private float mouseHorizontal;
    private float sensitivity = 10f;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
        mouseHorizontal = Input.GetAxis("Mouse X");

        transform.Translate(Vector3.forward * speed * vertical * Time.deltaTime);
        transform.Rotate(Vector3.up * speed * horizontal * Time.deltaTime);
        transform.Rotate(Vector3.up * mouseHorizontal * sensitivity * Time.deltaTime);
    }
}
