using UnityEngine;

// Controls the movement of an individual cloud instance.
public class Cloud : MonoBehaviour
{
    // How high the cloud floats up and down.
    public float floatDistance = 0.5f;
    // Speed of horizontal movement.
    public float moveSpeed = 2.0f;

    private Vector3 startPosition;

    void Start()
    {
        // Store the initial position to calculate floating from.
        startPosition = transform.position;
    }

    void Update()
    {
        // Vertical floating motion using a sine wave for smooth movement.
        float newY = startPosition.y + Mathf.Sin(Time.time) * floatDistance;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        // Constant horizontal movement to the left.
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
    }
}