using UnityEngine;

public class CutHead : MonoBehaviour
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
            Destroy(gameObject);
        }
        if (other.gameObject.CompareTag("CutKnife"))
        {
            gameObject.transform.parent = null;
            Fish.HasHead = false;
            rb.useGravity = true;
        }
    }
}
