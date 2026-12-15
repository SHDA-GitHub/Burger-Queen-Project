
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public bool CustomerInRange;
    private ThirdPersonMovement PlayerActions;
    public Customer CurrentCustomer;
    ReceiptUI ReceiptUI;
    public string ChosenFood;
    public string ChosenDrink;
    public string CurrentFood;
    public string CurrentDrink;

    [Header("Ingredient Recognition")]
    [SerializeField] private PlayerIngredients playerIngredients;
    [SerializeField] private IngredientComboList ingredientComboList;

    public IngredientData CurrentItem;

    private ScoreScript currencyReference;

    public bool IsBaked;
    public bool IsFried;

    void Start()
    {
        ReceiptUI = FindAnyObjectByType<ReceiptUI>();
        currencyReference = FindAnyObjectByType<ScoreScript>();
        PlayerActions = new ThirdPersonMovement();
        CustomerInRange = false;
        PlayerActions.Player.Enable();
        PlayerActions.Player.r.performed += GetReceipt;
    }

    void Update()
    {

    }

    public void UpdateCurrentFood()
    {
        if (playerIngredients == null || ingredientComboList == null)
        {
            CurrentFood = null;
            return;
        }

        CurrentFood = ingredientComboList.GetMatchingDish(
            playerIngredients.CurrentIngredients,
            IsFried
        );

        Debug.Log("Current food: " + CurrentFood);
    }

    public void UpdateCurrentDrink()
    {
        if (playerIngredients == null || ingredientComboList == null)
        {
            CurrentDrink = null;
            return;
        }

        CurrentDrink = ingredientComboList.GetMatchingDish(
            playerIngredients.CurrentIngredients,
            IsFried
        );

        Debug.Log("Current food: " + CurrentFood);
    }

    public void SetCookingState(bool baked, bool fried)
    {
        IsBaked = baked;
        IsFried = fried;

        UpdateCurrentFood();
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

    public void DestroyFoodModel()
    {
        Destroy(ingredientComboList.currentDishModel);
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
                CurrentCustomer.CustomerReceipt = ReceiptUI.LastCreatedReceipt;
                ChosenFood = null;
                ChosenDrink = null;
                CurrentCustomer.GaveReceipt = true;

            }
        }
        else if (CustomerInRange == true && CurrentCustomer.GaveReceipt == true)
        {
            if (CurrentCustomer != null && !string.IsNullOrEmpty(CurrentFood))
            {
                if (CurrentCustomer.RemoveFood(CurrentFood))
                {
                    playerIngredients.ClearIngredients();
                    currencyReference.AddCurrency(1);
                    currencyReference.AddScore(2);
                    CurrentFood = null;
                    CurrentCustomer.Chosenfood = "Delivered!";
                    Debug.Log("Matching food delivered!");
                    Destroy(ingredientComboList.currentDishModel);
                }
            }
            if (CurrentCustomer != null && !string.IsNullOrEmpty(CurrentDrink))
            {
                if (CurrentCustomer.RemoveDrink(CurrentDrink))
                {
                    playerIngredients.ClearIngredients();
                    currencyReference.AddCurrency(1);
                    currencyReference.AddScore(2);
                    CurrentDrink = null;
                    CurrentCustomer.ChosenDrink = "Delivered!";
                    Debug.Log("Matching drink delivered!");
                    Destroy(ingredientComboList.currentDishModel);
                }
            }
        }
    }
}
