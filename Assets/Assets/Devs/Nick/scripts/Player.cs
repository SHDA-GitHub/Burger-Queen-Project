
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public bool CustomerInRange;
    private ThirdPersonMovement PlayerActions;
    Customer CurrentCustomer;
    ReceiptUI ReceiptUI;
    public string ChosenFood;
    public string ChosenDrink;

    [Header("Ingredient Recognition")]
    [SerializeField] private PlayerIngredients playerIngredients;
    [SerializeField] private IngredientComboList ingredientComboList;

    public IngredientData CurrentItem;

    public bool IsBaked;
    public bool IsFried;

    void Start()
    {
        ReceiptUI = FindAnyObjectByType<ReceiptUI>();
        PlayerActions = new ThirdPersonMovement();
        CustomerInRange = false;
        PlayerActions.Player.Enable();
        PlayerActions.Player.r.performed += GetReceipt;
    }

    void Update()
    {

    }

    public void UpdateChosenFood()
    {
        if (playerIngredients == null || ingredientComboList == null)
        {
            ChosenFood = null;
            return;
        }

        ChosenFood = ingredientComboList.GetMatchingDish(
            playerIngredients.CurrentIngredients,
            IsBaked,
            IsFried
        );

        Debug.Log("Current food: " + ChosenFood);
    }

    public void SetCookingState(bool baked, bool fried)
    {
        IsBaked = baked;
        IsFried = fried;

        UpdateChosenFood();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Customer"))
        {
            CustomerInRange = true;
            CurrentCustomer = other.GetComponentInParent<Customer>();
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Customer"))
        {
            CustomerInRange = false;
            CurrentCustomer = null;
        }
    }

    public void GetReceipt(InputAction.CallbackContext context)
    {
        if (CustomerInRange == true && CurrentCustomer.GaveReceipt == false)
        {

            if (CurrentCustomer != null)
            {
                ChosenDrink = CurrentCustomer.ChosenDrink;
                ChosenFood = CurrentCustomer.Chosenfood;
                ReceiptUI.MakeReceipt();
                ChosenFood = null;
                ChosenDrink = null;
                CurrentCustomer.GaveReceipt = true;
                CurrentCustomer.DestroyCustomer();

            }
        }
    }
}
