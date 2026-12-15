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
        if (other.gameObject.CompareTag("TrashCan"))
        {
            Fish.HasFins = false;
            Destroy(gameObject);
            
        }
        if (other.gameObject.CompareTag("CutKnife"))
        {
            gameObject.transform.parent = null;
            
            rb.useGravity = true;
        }
    }
}
