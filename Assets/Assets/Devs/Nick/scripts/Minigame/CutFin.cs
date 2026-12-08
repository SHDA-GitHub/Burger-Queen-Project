using UnityEngine;

public class CutFin : MonoBehaviour
{
    Rigidbody rb;
    DeadFish Fish;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Fish = GetComponentInParent<DeadFish>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("CutKnife"))
        {
            Fish.HasFins = false;
            rb.useGravity = true;
        }
    }
}
