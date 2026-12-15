using System;
using UnityEngine;

public class FlaskMixer : MonoBehaviour
{
    [Header("Flask settings")]
    public int maxDrops = 2;
    public SpriteRenderer liquidRenderer;
    public ColorRecipeDatabase recipeDatabase;
    public GameUIManager uiManager;

    public int RedCount { get; private set; }
    public int YellowCount { get; private set; }
    public int BlueCount { get; private set; }
    public int TotalDrops => RedCount + YellowCount + BlueCount;

    public event Action OnFlaskChanged;

    private void Start()
    {
        liquidRenderer = GetComponent<SpriteRenderer>();

        ClearFlask();
    }

    public void AddPigment(PigmentType type)
    {
        if (TotalDrops >= maxDrops)
            return;

        switch (type)
        {
            case PigmentType.Red: RedCount++; break;
            case PigmentType.Yellow: YellowCount++; break;
            case PigmentType.Blue: BlueCount++; break;
        }

        if (uiManager != null)
            uiManager.RegisterDropAdded(type);

        UpdateVisual();
        OnFlaskChanged?.Invoke();
    }

    public void ClearFlask()
    {
        RedCount = 0;
        YellowCount = 0;
        BlueCount = 0;

        if (uiManager != null)
            uiManager.ClearDropIndicators();

        UpdateVisual();
    }

    private void UpdateVisual()
    {
        liquidRenderer.color = recipeDatabase.GetMixedColor(RedCount, YellowCount, BlueCount);
    }
}
