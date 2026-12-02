using System.Collections.Generic;
using UnityEngine;

public class IngredientComboList : MonoBehaviour
{
    [System.Serializable]
    public class IngredientCombos
    {
        [Header("Recipe Name")]
        public string dishName;

        [Header("Required Ingredients")]
        public List<Bread> breads;
        public List<Fish> fish;
        public List<Sauce> sauces;
        public List<Drinks> drinks;
        public List<Extra> extras;

        [Header("Cooking Requirements")]
        public bool checkBaked;
        public bool baked;

        public bool checkFried;
        public bool fried;
    }

    [SerializeField] private List<IngredientCombos> Combinations = new List<IngredientCombos>();

    public string GetMatchingDish(
        IngredientData currentIngredients,
        bool isBaked,
        bool isFried)
    {
        if (currentIngredients == null)
            return null;

        foreach (IngredientCombos combo in Combinations)
        {
            if (combo.checkBaked && combo.baked != isBaked)
                continue;

            if (combo.checkFried && combo.fried != isFried)
                continue;

            if (!ListsMatch(combo.breads, currentIngredients.breads))
                continue;

            if (!ListsMatch(combo.fish, currentIngredients.fish))
                continue;

            if (!ListsMatch(combo.sauces, currentIngredients.sauces))
                continue;

            if (!ListsMatch(combo.drinks, currentIngredients.drinks))
                continue;

            if (!ListsMatch(combo.extras, currentIngredients.extras))
                continue;

            return combo.dishName;
        }

        return null;
    }

    private bool ListsMatch<T>(List<T> required, List<T> current)
    {
        if (required == null)
            required = new List<T>();

        if (current == null)
            current = new List<T>();

        if (required.Count != current.Count)
            return false;

        foreach (T ingredient in required)
        {
            if (!current.Contains(ingredient))
                return false;
        }

        return true;
    }
}