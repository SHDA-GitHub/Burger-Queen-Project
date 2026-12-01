using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IngredientComboList : MonoBehaviour
{
    [System.Serializable]
    public class IngredientCombos
    {
        public List<IngredientData>Ingredients;
        public string dishName;
        public bool baked = false;
        public bool fried = false;
    }

    [SerializeField] private List<IngredientCombos> Combinations;
}
