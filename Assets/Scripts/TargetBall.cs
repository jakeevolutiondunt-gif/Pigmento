using UnityEngine;

public class TargetBall : MonoBehaviour
{
    public ColorRecipe Recipe { get; private set; }
    private float _speed;
    private SpriteRenderer _spriteRenderer;

    public void Init(ColorRecipe recipe, float speed)
    {
        Recipe = recipe;
        _speed = speed;
        _spriteRenderer = GetComponent<SpriteRenderer>();

        _spriteRenderer.color = recipe.displayColor;
    }

    private void Update()
    {
        transform.Translate(Vector3.down * _speed * Time.deltaTime);
    }
}
