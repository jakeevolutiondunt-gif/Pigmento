using System.Collections.Generic;
using UnityEngine;

public enum PigmentType
{
    Red,
    Yellow,
    Blue
}

[System.Serializable]
public class ColorRecipe
{
    public string colorName;
    public Color displayColor = Color.white;
    public int redDrops;
    public int yellowDrops;
    public int blueDrops;

    public bool Matches(int r, int y, int b)
    {
        return redDrops == r && yellowDrops == y && blueDrops == b;
    }
}

public class ColorRecipeDatabase : MonoBehaviour
{
    public Color emptyFlaskColor = new Color(0.25f, 0.25f, 0.28f, 1f);
    public List<ColorRecipe> recipes = new List<ColorRecipe>();

    private void Awake()
    {
        recipes.Add(new ColorRecipe { colorName = "Red", displayColor = new Color(0.95f, 0.22f, 0.25f), redDrops = 1 });
        recipes.Add(new ColorRecipe { colorName = "Yellow", displayColor = new Color(1f, 0.85f, 0.15f), yellowDrops = 1 });
        recipes.Add(new ColorRecipe { colorName = "Blue", displayColor = new Color(0.18f, 0.55f, 0.98f), blueDrops = 1 });
        recipes.Add(new ColorRecipe { colorName = "Orange", displayColor = new Color(1f, 0.5f, 0.1f), redDrops = 1, yellowDrops = 1 });
        recipes.Add(new ColorRecipe { colorName = "Green", displayColor = new Color(0.2f, 0.82f, 0.35f), yellowDrops = 1, blueDrops = 1 });
        recipes.Add(new ColorRecipe { colorName = "Purple", displayColor = new Color(0.68f, 0.25f, 0.92f), redDrops = 1, blueDrops = 1 });
    }

    public Color GetMixedColor(int r, int y, int b)
    {
        if (r == 0 && y == 0 && b == 0) return emptyFlaskColor;
        foreach (var recipe in recipes)
        {
            if (recipe.Matches(r, y, b)) return recipe.displayColor;
        }

        Color sum = (Color.red * r + Color.yellow * y + Color.blue * b) / (r + y + b);
        sum.a = 1f;
        return sum;
    }

    public ColorRecipe GetRandomRecipe()
    {
        return recipes[Random.Range(0, recipes.Count)];
    }
}
