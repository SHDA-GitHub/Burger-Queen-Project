
using UnityEngine;
using System.Collections.Generic;

public class BakeStation : MonoBehaviour
{
    [Header("Available Ingredient Data")]
    public List<IngredientData> ingredientData = new List<IngredientData>();

    [Header("Player")]
    public PlayerIngredients playerIngredients;

    private int currentIngredientIndex = 0;

    public IngredientData GetNextIngredient()
    {
        if (ingredientData == null || ingredientData.Count == 0)
            return null;

        IngredientData selectedIngredient = ingredientData[currentIngredientIndex];

        currentIngredientIndex++;

        if (currentIngredientIndex >= ingredientData.Count)
        {
            currentIngredientIndex = 0;
        }

        return selectedIngredient;
    }

    public void CollectNextIngredient()
    {
        IngredientData selectedIngredient = GetNextIngredient();

        if (selectedIngredient == null)
            return;

        if (playerIngredients == null)
        {
            Debug.LogWarning("PlayerIngredients reference is missing!");
            return;
        }

        playerIngredients.CollectIngredients(selectedIngredient);
    }
}
