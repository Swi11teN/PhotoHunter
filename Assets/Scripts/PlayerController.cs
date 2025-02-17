using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private int speed = 20;
    private float horizontal;
    private float vertical;

    // Start is called before the first frame update
    void Start()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * vertical * Time.deltaTime);
        transform.Rotate(Vector3.up * speed * horizontal * Time.deltaTime);
    }
}
