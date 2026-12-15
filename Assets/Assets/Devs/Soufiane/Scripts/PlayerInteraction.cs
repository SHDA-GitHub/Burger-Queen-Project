
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    private ThirdPersonMovement PlayerActions;

    [Header("Player Ingredients")]
    public PlayerIngredients playerIngredients;

    private BakeStation currentBakeStation;
    private SodaStation currentSodaStation;
    private TrashCan currentTrashCan;
    private IngredientCheckStation currentIngredientChecker;

    [Header("Player Reference")]
    [SerializeField] private Player player;

    private void Start()
    {
        PlayerActions = new ThirdPersonMovement();
        PlayerActions.Player.Enable();

        PlayerActions.Player.Interact.performed += OnInteract;
    }

    private void OnDestroy()
    {
        if (PlayerActions != null)
        {
            PlayerActions.Player.Interact.performed -= OnInteract;
            PlayerActions.Player.Disable();
        }
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (currentBakeStation != null)
        {
            InteractWithBakeStation();
        }
        if (currentSodaStation != null)
        {
            InteractWithSodaStation();
        }
        else if (currentTrashCan != null)
        {
            InteractWithTrashCan();
        }
        else if (currentIngredientChecker != null)
        {
            InteractWithIngredientChecker();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BakeStation"))
        {
            currentBakeStation = other.GetComponent<BakeStation>();
        }

        if (other.CompareTag("SodaStation"))
        {
            currentSodaStation = other.GetComponent<SodaStation>();
        }

        if (other.CompareTag("TrashCan"))
        {
            currentTrashCan = other.GetComponent<TrashCan>();
        }

        if (other.CompareTag("IngredientChecker"))
        {
            currentIngredientChecker = other.GetComponent<IngredientCheckStation>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("BakeStation"))
        {
            currentBakeStation = null;
        }

        if (other.CompareTag("SodaStation"))
        {
            currentSodaStation = null;
        }

        if (other.CompareTag("TrashCan"))
        {
            currentTrashCan = null;
        }

        if (other.CompareTag("IngredientChecker"))
        {
            currentIngredientChecker = null;
        }
    }

    private void InteractWithBakeStation()
    {
        if (currentBakeStation == null)
            return;

        if (currentBakeStation.isActive)
        {
            currentBakeStation.CloseIngredientUI();
        }
        else
            currentBakeStation.OpenIngredientUI();
    }

    private void InteractWithSodaStation()
    {
        if (currentSodaStation == null)
            return;

        if (currentSodaStation.isActive)
        {
            currentSodaStation.CloseDrinkUI();   
        }
        else
        {
           
        }
            currentSodaStation.OpenDrinkUI();
    }

    private void InteractWithTrashCan()
    {
        if (playerIngredients == null ||
            playerIngredients.CurrentIngredients == null)
        {
            Debug.Log("no ingredients to trash");
            return;
        }

        playerIngredients.ClearIngredients();

        player.SetCookingState(false, false);

        player.CurrentItem = null;

        player.DestroyFoodModel();

        player.UpdateCurrentFood();

        player.UpdateCurrentDrink();

        Debug.Log("ingredients trashed");
    }

    private void InteractWithIngredientChecker()
    {
        if (currentIngredientChecker == null)
            return;

        currentIngredientChecker.CheckIngredients();
    }
}