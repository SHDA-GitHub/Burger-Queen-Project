
using UnityEngine;

public class PlayerIngredients : MonoBehaviour
{
    [Header("Starting Ingredient Data")]
    [SerializeField] private IngredientData startingIngredients;

    public IngredientData CurrentIngredients { get; private set; }

    private void Awake()
    {
        if (startingIngredients != null)
        {
            CurrentIngredients = Instantiate(startingIngredients);
        }
    }

    public void CollectIngredients(IngredientData newIngredients)
    {
        if (newIngredients == null)
            return;

        if (CurrentIngredients == null)
        {
            CurrentIngredients = Instantiate(newIngredients);

            Debug.Log("Created player's IngredientData.");
            return;
        }

        CurrentIngredients.AddIngredients(newIngredients);

        Debug.Log("Ingredients added to existing IngredientData.");
    }

    public void ClearIngredients()
    {
        if (CurrentIngredients == null)
            return;

        CurrentIngredients.breads.Clear();
        CurrentIngredients.fish.Clear();
        CurrentIngredients.sauces.Clear();
        CurrentIngredients.drinks.Clear();
        CurrentIngredients.extras.Clear();
    }
}
