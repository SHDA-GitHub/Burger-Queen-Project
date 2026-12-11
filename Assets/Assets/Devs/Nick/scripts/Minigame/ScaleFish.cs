using UnityEngine;
using UnityEngine.InputSystem;
public class FishMinigame: MonoBehaviour
{

    public enum Knifes
    {
        ScaleKnife,
        CutKnife,
        Nothing
    }
   [SerializeField] Knifes KnifeState;
    Vector3 MousePos;

    ThirdPersonMovement Input;
    [SerializeField] private GameObject Scaleknife;
    [SerializeField] private GameObject CutKnife;
    Vector3 RaycastHit;
    [SerializeField] Transform KnifeSpawn;
    void Start()
    {
        Input = new ThirdPersonMovement();
        Input.Player.Enable();
        Input.Player.Slice.performed += GetSliceKnife;
        Input.Player.Scale.performed += GetScaleKnife;
        Input.Player.nothing.performed += GetNothing;

    }

    
    void FixedUpdate()
    {
        FineNiteStateMachine();
      
    }
    void FineNiteStateMachine()
    {
        switch (KnifeState)
        {
           case Knifes.ScaleKnife:
                ScaleFish();
                break;
           case Knifes.CutKnife:
                CutFish();
                break;
        }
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
            Scaleknife.transform.position = KnifePos;
        }
    }
    public void CutFish()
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
            CutKnife.transform.position = KnifePos;
        }
    }

    public void GetSliceKnife(InputAction.CallbackContext context)
    {
       Scaleknife.transform.position = KnifeSpawn.position;
       KnifeState = Knifes.CutKnife; return;
        
    }
    public void GetScaleKnife(InputAction.CallbackContext context)
    {
        CutKnife.transform.position = KnifeSpawn.position;
        KnifeState = Knifes.ScaleKnife; return;
    }
    public void GetNothing(InputAction.CallbackContext context)
    {
        Scaleknife.transform.position = KnifeSpawn.position;
        CutKnife.transform.position = KnifeSpawn.position;
        KnifeState = Knifes.Nothing; return;
    }
}
