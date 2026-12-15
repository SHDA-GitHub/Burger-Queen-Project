
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum Bread
{
    Wit,
    Bruin,
    GlutenVrij
}

public enum Fish
{
    Haring,
    Zalm,
    Paling,
    Makreel,
    Inktvisringen,
    Mosselen,
    Garnalen,
    Witvis,
    Kabeljauw,
    Schol,
    Dorade,
    Zeebaars,
    Visfriet,
    Kibbeling
}

public enum Sauce
{
    Ravigotte,
    Remoulade,
    KnoflookSaus,
    CocktailSaus
}

public enum Drinks
{
    Cola,
    Fanta,
    Sprite,
    IceTea,
    Cassis,
    SpaRood
}

public enum Extra
{
    uitjes,
    augurk,
    gekruid,
    gepeperd
}

[CreateAssetMenu(fileName = "New Ingredient Data", menuName = "Game/Ingredient Data")]
public class IngredientData : ScriptableObject
{
    [Header("Scene")]
    [SerializeField] private string minigameScene = "ScaleMinigame";

    [Header("UI")]
    public string ingredientName;
    public Sprite ingredientIcon;

    public List<Bread> breads = new List<Bread>();
    public List<Fish> fish = new List<Fish>();
    public List<Sauce> sauces = new List<Sauce>();
    public List<Drinks> drinks = new List<Drinks>();
    public List<Extra> extras = new List<Extra>();

    public void AddIngredients(IngredientData newIngredients)
    {
        if (newIngredients == null)
            return;

        Scene overworld = SceneManager.GetSceneByName("Overworld");
        SceneManager.LoadScene(minigameScene, LoadSceneMode.Additive);
        foreach (GameObject obj in overworld.GetRootGameObjects())
        {
            obj.SetActive(false);
        }


        foreach (Bread ingredient in newIngredients.breads)
            if (!breads.Contains(ingredient))
                breads.Add(ingredient);

        foreach (Fish ingredient in newIngredients.fish)
            if (!fish.Contains(ingredient))
                fish.Add(ingredient);

        foreach (Sauce ingredient in newIngredients.sauces)
            if (!sauces.Contains(ingredient))
                sauces.Add(ingredient);

        foreach (Drinks ingredient in newIngredients.drinks)
            if (!drinks.Contains(ingredient))
                drinks.Add(ingredient);

        foreach (Extra ingredient in newIngredients.extras)
            if (!extras.Contains(ingredient))
                extras.Add(ingredient);
    }
}
