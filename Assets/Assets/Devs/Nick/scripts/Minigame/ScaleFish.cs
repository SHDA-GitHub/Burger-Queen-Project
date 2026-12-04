using UnityEngine;
using UnityEngine.InputSystem;
public class FishMinigame: MonoBehaviour
{

    public enum Knifes
    {
        ScaleKnife,
        CutKnife
    }
    Vector3 MousePos;
    [SerializeField] private GameObject Knife;
    Vector3 RaycastHit;
    void Start()
    {
        
    }

    
    void FixedUpdate()
    {
      
     }
    void FineNiteStateMachine()
    {
       
    }

    public void ScaleFish()
    {
        if (Mouse.current != null)
        {
            MousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(MousePos);
            if (Physics.Raycast(ray, out RaycastHit Hit))
            {
                RaycastHit = Hit.point;
            }
            Vector3 KnifePos = new Vector3(RaycastHit.x, transform.position.y, RaycastHit.z);
            Knife.transform.position = KnifePos;
        }
    }
}
