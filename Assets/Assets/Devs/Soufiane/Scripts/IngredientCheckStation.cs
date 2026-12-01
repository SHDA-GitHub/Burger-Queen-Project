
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

        Debug.Log("--- BROOD ---");
        foreach (Bread ingredient in data.breads)
            Debug.Log(ingredient);

        Debug.Log("--- VIS ---");
        foreach (Fish ingredient in data.fish)
            Debug.Log(ingredient);

        Debug.Log("--- SAUS ---");
        foreach (Sauce ingredient in data.sauces)
            Debug.Log(ingredient);

        Debug.Log("--- DRINKEN ---");
        foreach (Drinks ingredient in data.drinks)
            Debug.Log(ingredient);

        Debug.Log("--- EXTRA ---");
        foreach (Extra ingredient in data.extras)
            Debug.Log(ingredient);
    }
}
