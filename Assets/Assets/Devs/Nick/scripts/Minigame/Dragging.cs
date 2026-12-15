using UnityEngine;
using UnityEngine.InputSystem;

public class Dragging : MonoBehaviour
{
    ScaleFish ScaleFish;
    ThirdPersonMovement Input;
    Vector3 MousePos;
    Vector3 RaycastHit;
    GameObject CurrentPart;
    
    void Start()
    {
        Input = new ThirdPersonMovement();
        Input.Player.Enable();
        Input.Player.click.performed += GetFishPart;
        Input.Player.click.canceled += LoseFishPart;
        ScaleFish = FindAnyObjectByType<ScaleFish>();
    }

    
    void Update()
    {
        if (Mouse.current != null && CurrentPart != null && ScaleFish.CanPickUp == true)
        {
            MousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(MousePos);
            if (Physics.Raycast(ray, out RaycastHit Hit))
            {
                RaycastHit = Hit.point;
            }
            Vector3 FishPos = new Vector3(RaycastHit.x, CurrentPart.transform.position.y, RaycastHit.z);
            CurrentPart.transform.position = FishPos;

        }
    }
    public void GetFishPart(InputAction.CallbackContext context)
    {
        if (Mouse.current != null)
        {
            MousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(MousePos);
            if (Physics.Raycast(ray, out RaycastHit Hit))
            {
                if (Hit.collider.CompareTag("FishPart"))
                {
                    CurrentPart = Hit.collider.gameObject;
                    
                }

            }

        }
    }
    public void LoseFishPart(InputAction.CallbackContext context)
    {
        CurrentPart = null; 
    }
}
