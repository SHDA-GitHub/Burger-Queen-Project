
using System.Collections.Generic;
using UnityEngine;

public class IngredientComboList : MonoBehaviour
{
    [System.Serializable]
    public class IngredientCombos
    {
        [Header("Recipe Name")]
        public string dishName;

        [Header("3D Model")]
        public GameObject dishPrefab;

        [Header("Required Ingredients")]
        public List<Bread> breads;
        public List<Fish> fish;
        public List<Sauce> sauces;
        public List<Drinks> drinks;
        public List<Extra> extras;

        [Header("Cooking Requirements")]
        public bool checkFried;
        public bool fried;
    }

    [Header("Combinations")]
    [SerializeField] private List<IngredientCombos> Combinations = new List<IngredientCombos>();

    [Header("3D Model Spawn Position")]
    [SerializeField] private Transform spawnPosition;

    public GameObject currentDishModel;

    public string GetMatchingDish(
        IngredientData currentIngredients,
        bool isFried)
    {
        if (currentIngredients == null)
            return null;

        foreach (IngredientCombos combo in Combinations)
        {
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

            SpawnDishModel(combo.dishPrefab);

            return combo.dishName;
        }

        return null;
    }

    private void SpawnDishModel(GameObject prefab)
    {
        if (currentDishModel != null)
        {
            Destroy(currentDishModel);
            currentDishModel = null;
        }
        if (prefab == null || spawnPosition == null)
            return;

        currentDishModel = Instantiate(
            prefab,
            spawnPosition.position,
            spawnPosition.rotation
        );

        currentDishModel.transform.SetParent(spawnPosition);
        currentDishModel.transform.localPosition = Vector3.zero;
        currentDishModel.transform.localRotation = Quaternion.identity;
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
