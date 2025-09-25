using UnityEngine;

// Simulates random, fluttering movement for a UI element within a canvas.
public class ButterflyMovement : MonoBehaviour
{
    // Movement speed.
    public float speed = 100f;
    
    // How often to pick a new direction, in seconds.
    public float directionChangeInterval = 2f;

    private RectTransform rectTransform;
    private Vector2 direction;
    private float timer;
    private RectTransform canvasRect;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasRect = transform.root.GetComponent<Canvas>().GetComponent<RectTransform>();
        PickNewDirection();
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Move the object.
        rectTransform.anchoredPosition += direction * speed * Time.deltaTime;

        // Periodically change direction.
        if (timer >= directionChangeInterval)
        {
            PickNewDirection();
            timer = 0f;
        }

        // Bounce off canvas edges.
        Vector2 pos = rectTransform.anchoredPosition;
        Vector2 halfSize = canvasRect.sizeDelta / 2f;
        if (Mathf.Abs(pos.x) > halfSize.x || Mathf.Abs(pos.y) > halfSize.y)
        {
            direction = Vector2.Reflect(direction, GetWallNormal(pos, halfSize));
        }
    }

    // Picks a new random direction with a horizontal bias.
    void PickNewDirection()
    {
        float x = Random.Range(-1f, 1f);
        float y = Random.Range(-0.5f, 0.5f);
        direction = new Vector2(x, y).normalized;
    }

    // Gets the normal of the canvas edge for reflection.
    Vector2 GetWallNormal(Vector2 pos, Vector2 halfSize)
    {
        if (Mathf.Abs(pos.x) > halfSize.x)
            return new Vector2(-Mathf.Sign(pos.x), 0);
        if (Mathf.Abs(pos.y) > halfSize.y)
            return new Vector2(0, -Mathf.Sign(pos.y));
        return Vector2.zero;
    }
}