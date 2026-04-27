using UnityEngine;

/// <summary>
/// Префаб труби має містити два дочірніх об'єкти:
/// - UpperPipe  (SpriteRenderer + Collider2D)
/// - LowerPipe  (SpriteRenderer + Collider2D)
/// І один тригер між ними (ScoreZone) для рахунку.
/// </summary>
public class Pipe : MonoBehaviour
{
    [SerializeField] private GameObject upperPipe;
    [SerializeField] private GameObject lowerPipe;

    private float speed;
    private float destroyX;

    public void Init(float speed, float destroyX, float gapSize, Sprite up, Sprite down)
    {
        this.speed = speed;
        this.destroyX = destroyX;

        float halfGap = gapSize * 0.5f;
        upperPipe.GetComponent<Transform>().localPosition = new Vector3(0f, halfGap + upperPipe.GetComponent<Transform>().localScale.y * 0.5f, 0f);
        lowerPipe.GetComponent<Transform>().localPosition = new Vector3(0f, -halfGap - lowerPipe.GetComponent<Transform>().localScale.y * 0.5f, 0f);
    
        lowerPipe.GetComponent<SpriteRenderer>().sprite = down;
        upperPipe.GetComponent<SpriteRenderer>().sprite = up;
    }

    public void Move()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < destroyX)
            Destroy(gameObject);
    }
}