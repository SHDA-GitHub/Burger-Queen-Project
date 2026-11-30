
using UnityEngine;

public class IngredientCheckStation : MonoBehaviour
{
    [Header("Player")]
    public PlayerIngredients playerIngredients;

    public void CheckIngredients()
    {
        if (playerIngredients == null)
        {
            Debug.LogWarning("PlayerIngredients reference is missing!");
            return;
        }

        IngredientData data = playerIngredients.CurrentIngredients;

        if (data == null)
        {
            Debug.Log("The player has not collected any ingredients yet.");
            return;
        }

        Debug.Log("========== PLAYER INGREDIENTS ==========");

        Debug.Log("--- BREAD ---");
        foreach (Bread ingredient in data.breads)
            Debug.Log(ingredient);

        Debug.Log("--- FISH ---");
        foreach (Fish ingredient in data.fish)
            Debug.Log(ingredient);

        Debug.Log("--- SAUCES ---");
        foreach (Sauce ingredient in data.sauces)
            Debug.Log(ingredient);

        Debug.Log("--- DRINKS ---");
        foreach (Drinks ingredient in data.drinks)
            Debug.Log(ingredient);

        Debug.Log("--- EXTRAS ---");
        foreach (Extra ingredient in data.extras)
            Debug.Log(ingredient);
    }
}
