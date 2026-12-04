using UnityEngine;

public class Scales : MonoBehaviour
{
    DeadFish Fish;
    void Start()
    {
        Fish = GetComponentInParent<DeadFish>();
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Knife"))
        {
            Fish.ScalesLeft--;
            Destroy(gameObject);
        }
    }
}
