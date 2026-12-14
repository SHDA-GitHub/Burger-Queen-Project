using UnityEngine;
using System.Collections.Generic;

public class BakeStation : MonoBehaviour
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


    public void OpenIngredientUI()
    {
        if (ingredientPanel == null ||
            ingredientContainer == null ||
            ingredientUIPrefab == null)
            return;

        ingredientPanel.SetActive(true);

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
                ui.FoodSetup(ingredient, this);
        }
    }

    public void SelectIngredient(IngredientData ingredient)
    {
        if (playerIngredients == null)
        {
            return;
        }

        playerIngredients.CollectIngredients(ingredient);

        if (player != null)
        {
            player.CurrentItem = ingredient;

            player.UpdateCurrentFood();
        }

        Debug.Log("collected " + ingredient.name);

        CloseIngredientUI();
    }

    public void CloseIngredientUI()
    {
        ingredientPanel.SetActive(false);
    }
}
