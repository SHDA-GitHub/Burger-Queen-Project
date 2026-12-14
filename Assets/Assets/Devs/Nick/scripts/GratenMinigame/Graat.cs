using UnityEngine;

public class Graat : MonoBehaviour
{
    public bool IsPicked;
    void Start()
    {
        IsPicked = false;   
    }

    
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("TrashCan"))
        {
            Destroy(gameObject);
        }
    }
}
