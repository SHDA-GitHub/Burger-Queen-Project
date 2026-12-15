using System.Transactions;
using UnityEngine;
using UnityEngine.InputSystem;

public class GraatManager : MonoBehaviour
{
    ThirdPersonMovement Input;
    Vector3 MousePos;
    Rigidbody rb;
    GameObject CurrentGraat;
    Graat CurrentGraatScript;
    bool GraatFollow;
    Vector3 RaycastHit;
    void Start()
    {
        Input = new ThirdPersonMovement();
        Input.Player.Enable();
        Input.Player.click.performed += GetGraat;
        Input.Player.click.canceled += LoseGraat;
        
    }

    
    void Update()
    {
        if (Mouse.current != null)
        {
            MousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(MousePos);
            if (Physics.Raycast(ray, out RaycastHit Hit))
            {
                RaycastHit = Hit.point;
                if (Hit.collider.CompareTag("Graat"))
                {
                    CurrentGraat = Hit.collider.gameObject;
                    rb = CurrentGraat.GetComponent<Rigidbody>();
                    CurrentGraatScript = CurrentGraat.GetComponent<Graat>();
                }
                
                if (GraatFollow == true)
                {
                    CurrentGraat.transform.position = RaycastHit;
                }
            }

        }
    }

    public void GetGraat(InputAction.CallbackContext context)
    {
        if(CurrentGraat != null && CurrentGraatScript.IsPicked == false)
        {
            CurrentGraat.transform.position = new Vector3(CurrentGraat.transform.position.x,CurrentGraat.transform.position.y + 0.7f, CurrentGraat.transform.position.z);
            rb.useGravity = true;
            rb.isKinematic = false;
            CurrentGraatScript.IsPicked = true;
            CurrentGraatScript = null;
            CurrentGraat = null;
            rb = null;
        }
        else if(CurrentGraat != null && CurrentGraatScript.IsPicked == true)
        {
            GraatFollow = true;
        }
    }
    public void LoseGraat(InputAction.CallbackContext context)
    {
        CurrentGraatScript = null;
        CurrentGraat = null;
        rb = null;
        GraatFollow = false;
    }
}

