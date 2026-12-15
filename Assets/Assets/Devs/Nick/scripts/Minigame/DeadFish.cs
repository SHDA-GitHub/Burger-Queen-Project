using System.Security.Cryptography;
using UnityEngine;

public class DeadFish: MonoBehaviour
{
    [SerializeField] public int ScalesLeft;
    public bool HasHead;
    public bool HasFins;
    public bool MiniGameDone;

    void Start()
    {
        HasFins = true;
        HasHead = true;
        MiniGameDone = false;   
    }

   
    void Update()
    {
        if(HasHead == false && HasFins == false && ScalesLeft == 0)
        {
         MiniGameDone = true;
        }
        if(MiniGameDone == true)
        {
            Debug.Log("tadaa");
        }
    }
}
