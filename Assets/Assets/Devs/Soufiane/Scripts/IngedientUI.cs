
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IngredientUI : MonoBehaviour
{
    private IngredientData ingredientData;
    private BakeStation bakeStation;
    private SodaStation sodaStation;

    public Image ingredientIcon;
    public TMP_Text ingredientName;

    private Button selectButton;

    public void FoodSetup(IngredientData ingredient, BakeStation bakestation)
    {
        ingredientData = ingredient;
        bakeStation = bakestation;

        Transform iconTransform = transform.Find("Image");
        Transform textTransform = transform.Find("Text");

        if (iconTransform != null)
            ingredientIcon = iconTransform.GetComponent<Image>();

        if (textTransform != null)
            ingredientName = textTransform.GetComponent<TMP_Text>();

        if (ingredientIcon != null)
            ingredientIcon.sprite = ingredient.ingredientIcon;

        if (ingredientName != null)
            ingredientName.text = ingredient.ingredientName;

        selectButton = GetComponent<Button>();

        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(SelectIngredient);
        }
    }

    public void SodaSetup(IngredientData ingredient, SodaStation sodastation)
    {
        ingredientData = ingredient;
        sodaStation = sodastation;

        Transform iconTransform = transform.Find("Image");
        Transform textTransform = transform.Find("Text");

        if (iconTransform != null)
            ingredientIcon = iconTransform.GetComponent<Image>();

        if (textTransform != null)
            ingredientName = textTransform.GetComponent<TMP_Text>();

        if (ingredientIcon != null)
            ingredientIcon.sprite = ingredient.ingredientIcon;

        if (ingredientName != null)
            ingredientName.text = ingredient.ingredientName;

        selectButton = GetComponent<Button>();

        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(SelectIngredient);
        }
    }

    private void SelectIngredient()
    {
        if (bakeStation != null && ingredientData != null)
        {
            bakeStation.SelectIngredient(ingredientData);
        }
        if (sodaStation != null && ingredientData != null)
        {
            sodaStation.SelectDrink(ingredientData);
        }
    }
}
