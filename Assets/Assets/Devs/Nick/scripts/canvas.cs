using UnityEngine;

public class canvas : MonoBehaviour
{
    
    void Start()
    {
       
    }


    void Update()
    {
        transform.LookAt(transform.position + Camera.main.transform.forward, Camera.main.transform.up);
    }
}
