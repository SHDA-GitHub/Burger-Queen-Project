using System;
using UnityEngine;

public class ReceiptButton : MonoBehaviour
{
    bool IsInFirstPos;
     Vector3 Middle;
    Vector3 StartPos;
    
    public void Start()
    {
        IsInFirstPos = true;
       StartPos = gameObject.transform.position;
        Middle = new Vector3(800, -400, 0);
    }

   
    public void Clicked()
    {
        
        if (IsInFirstPos)
        {
            gameObject.transform.localPosition = Middle;
            IsInFirstPos=false;
            gameObject.transform.localScale = new Vector3(1.4f, 2.6f, 1);
        }
        else
        {
            gameObject.transform.position = StartPos;
            IsInFirstPos =true;
            gameObject.transform.localScale = new Vector3(0.7f, 0.7f, 1);

        }
    }
}
