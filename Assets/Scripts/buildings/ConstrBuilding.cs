using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConstrBuilding : MonoBehaviour
{
    private Vector3 mousePosRay;
    public float distance = 5f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void WebRaycast()
    {
        RaycastHit hit;
        mousePosRay = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Ray ray = new Ray(new Vector3(mousePosRay.x, mousePosRay.y, 0), transform.forward);

        Debug.DrawRay(new Vector3(mousePosRay.x, mousePosRay.y, 0), ray.direction * distance);

        if (Physics.Raycast(ray, out hit, distance))
        {
            Debug.Log("frgegerg");
        }
        else
        {
            Debug.Log("Not work");
        }
    }

    // Update is called once per frame
    void Update()
    {
        WebRaycast();
    }
}
