using UnityEngine;
using UnityEngine.InputSystem;

public class Bakje : MonoBehaviour
{
    ThirdPersonMovement Input;
    [SerializeField]  Transform PointUp;
    [SerializeField] Transform PointDown;
    Vector3 MousePos;
    bool OnHandle;
    bool OnPointOne;
    [SerializeField]float MoveSpeed;
    
    void Start()
    {
        OnHandle = false;
        Input = new ThirdPersonMovement();
        Input.Player.Enable();
        Input.Player.click.performed += Clicked;
        OnPointOne = true;
    }

   
    void Update()
    {
        if (Mouse.current != null)
        {
            MousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(MousePos);
            if (Physics.Raycast(ray, out RaycastHit Hit))
            {
                if (Hit.collider.CompareTag("Handle"))
                {
                   
                    OnHandle = true;
                }


            }
        }
    }
    public void Clicked(InputAction.CallbackContext context)
    {
        if(OnHandle == true)
        {
            if(OnPointOne == true)
            {
                transform.position = Vector3.MoveTowards(transform.position, PointDown.position, MoveSpeed * Time.deltaTime);
            }
        }
    }
}
