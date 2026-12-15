using UnityEngine;

public class Rotate : MonoBehaviour
{
    Player player;
    float rotatespeed = 2;
    void Start()
    {
        player = FindAnyObjectByType<Player>();
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 Direction = player.gameObject.transform.localPosition - gameObject.transform.position;
        Quaternion Rotation = Quaternion.LookRotation(Direction);
        transform.rotation = Quaternion.Lerp(transform.rotation, Rotation, rotatespeed * Time.deltaTime);
       

    }
}
