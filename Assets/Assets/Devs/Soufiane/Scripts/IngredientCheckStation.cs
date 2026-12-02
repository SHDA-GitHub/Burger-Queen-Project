
using UnityEngine;

public class IngredientCheckStation : MonoBehaviour
{
    [Header("Player")]
    public PlayerIngredients playerIngredients;

    public void CheckIngredients()
    {
        if (playerIngredients == null)
        {
            Debug.LogWarning("no playeringredients reference");
            return;
        }

        IngredientData data = playerIngredients.CurrentIngredients;

        if (data == null)
        {
            Debug.Log("no ingredients yet");
            return;
        }

        Debug.Log("========== INGREDIENTEN ==========");

        Debug.Log("--- Brood ---");
        foreach (Bread ingredient in data.breads)
            Debug.Log(ingredient);

        Debug.Log("--- Vis ---");
        foreach (Fish ingredient in data.fish)
            Debug.Log(ingredient);

        Debug.Log("--- Saus ---");
        foreach (Sauce ingredient in data.sauces)
            Debug.Log(ingredient);

        Debug.Log("--- Drinken ---");
        foreach (Drinks ingredient in data.drinks)
            Debug.Log(ingredient);

        Debug.Log("--- Extra ---");
        foreach (Extra ingredient in data.extras)
            Debug.Log(ingredient);
    }
}
