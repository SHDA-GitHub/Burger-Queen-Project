
using UnityEngine;
using System.Collections.Generic;

public class BakeStation : MonoBehaviour
{
    [Header("Available Ingredients")]
    public List<IngredientData> ingredientData = new List<IngredientData>();

    [Header("Player")]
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
                ui.Setup(ingredient, this);
        }
    }

    public void SelectIngredient(IngredientData ingredient)
    {
        if (playerIngredients == null)
        {
            Debug.LogWarning("PlayerIngredients reference is missing!");
            return;
        }

        playerIngredients.CollectIngredients(ingredient);

        Debug.Log("Collected: " + ingredient.name);

        CloseIngredientUI();
    }

    public void CloseIngredientUI()
    {
        ingredientPanel.SetActive(false);
    }
}
