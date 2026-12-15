using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BakeStation : MonoBehaviour
{
    [Header("Available Ingredients")]
    public List<IngredientData> ingredientData = new List<IngredientData>();

    [Header("Player")]
    public Player player;
    public PlayerIngredients playerIngredients;

    [Header("Scene")]
    [SerializeField] private string minigameScene = "ScaleMinigame";

    [Header("UI References")]
    public GameObject ingredientPanel;
    public Transform ingredientContainer;
    public GameObject ingredientUIPrefab;

    public bool isActive = false;


    public void OpenIngredientUI()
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

        Scene overworld = SceneManager.GetSceneByName("Main");
        SceneManager.LoadScene(minigameScene, LoadSceneMode.Additive);
        foreach (GameObject obj in overworld.GetRootGameObjects())
        {
            obj.SetActive(false);
        }
    }

    public void CloseIngredientUI()
    {
        foreach (Transform child in ingredientContainer)
        {
            Destroy(child.gameObject);
        }

        isActive = false;
    }
}
