
using UnityEngine;

public class ReceiptUI : MonoBehaviour
{
    Player PlayerScript;
    
    public Receipt CurrentReceipt;
    public GameObject receiptobject;
    public Transform Canvas;
    public Transform Spawn;
    public Vector3 ReceiptSpawnPoint;
    public Quaternion ReceiptSpawnRotation;
    int SpawnedReceiptsAmount;
    public ReceiptData LastCreatedReceipt;

    private void Start()
    {
        PlayerScript = FindAnyObjectByType<Player>();
        ReceiptSpawnRotation = Quaternion.Euler(-40,1,1);
    }

    public void MakeReceipt()
    {
        CurrentReceipt.Drink = PlayerScript.ChosenDrink;
        CurrentReceipt.Food  = PlayerScript.ChosenFood;
        CurrentReceipt.OrderNumber++;
        Receipt copy = CurrentReceipt.CreateCopy();

        Spawn = PlayerScript.CurrentCustomer.gameObject.GetComponentInChildren<RectTransform>();
        
        ReceiptSpawnPoint  = new Vector3(Spawn.position.x,Spawn.position.y,Spawn.position.z);
        GameObject Spawned = Instantiate(receiptobject,ReceiptSpawnPoint,ReceiptSpawnRotation);
        Spawned.transform.SetParent(Spawn);
        Spawned.transform.localScale = new Vector3(10f,10f,1);
        SpawnedReceiptsAmount++;

        if (Spawned.TryGetComponent<ReceiptData>(out var Display))
        {
            Display.Setup(copy);

            LastCreatedReceipt = Display;
        }
    }


}
