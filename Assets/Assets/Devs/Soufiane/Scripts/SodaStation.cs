using UnityEngine;
using System.Collections.Generic;

public class SodaStation : MonoBehaviour
{
    [Header("Available Ingredients")]
    public List<IngredientData> ingredientData = new List<IngredientData>();

    [Header("Player")]
    public Player player;
    public PlayerIngredients playerIngredients;

    [Header("UI References")]
    public GameObject ingredientPanel;
    public Transform ingredientContainer;
    public GameObject ingredientUIPrefab;

    public bool isActive = false;

    public void OpenDrinkUI()
    {
        if (ingredientPanel == null ||
            ingredientContainer == null ||
            ingredientUIPrefab == null)
            return;

        isActive = true;
        foreach (Transform child in ingredientContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (IngredientData ingredient in ingredientData)
        {
            if (ingredient == null)
                continue;

            GameObject ingredientUI = Instantiate(
                ingredientUIPrefab,
                ingredientContainer
            );

            IngredientUI ui = ingredientUI.GetComponent<IngredientUI>();

            if (ui != null)
                ui.SodaSetup(ingredient, this);
        }
    }

    public void SelectDrink(IngredientData ingredient)
    {
        if (playerIngredients == null)
        {
            return;
        }

        playerIngredients.CollectIngredients(ingredient);

        if (player != null)
        {
            player.CurrentItem = ingredient;

            player.UpdateCurrentDrink();
        }

        Debug.Log("collected " + ingredient.name);

        CloseDrinkUI();
    }

    public void CloseDrinkUI()
    {
        foreach (Transform child in ingredientContainer)
        {
            Destroy(child.gameObject);
        }

        isActive = false;
    }
}
