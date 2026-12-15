using UnityEngine;

public class canvas : MonoBehaviour
{
    Customer customer;
    bool GotTherotation;
    Transform LockedTrans;
    void Start()
    {
        customer = GetComponentInParent<Customer>();
    }


    void Update()
    {
        if (customer.CustomerHasSpot == true && GotTherotation == false)
        {
            LockedTrans = transform;
            GotTherotation = true;
        }
        if(LockedTrans != null)
        {
          transform.localRotation = LockedTrans.localRotation;
        }
    }
}
