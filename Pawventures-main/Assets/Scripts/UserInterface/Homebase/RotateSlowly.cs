using UnityEngine;

// Gently rotates an object back and forth, creating a rocking effect.
public class RotateSlowly : MonoBehaviour
{
    // The speed of the rotation.
    public float speed = 5f;
    
    // The maximum rotation angle in degrees from the center.
    public float maxAngle = 15f;
    
    private float currentAngle = 0f;
    private bool rotatingClockwise = true;

    void Update()
    {
        float rotationChange = speed * Time.deltaTime;

        // Determine direction and reverse if max angle is reached.
        if (rotatingClockwise)
        {
            if (currentAngle + rotationChange >= maxAngle)
            {
                rotationChange = maxAngle - currentAngle; // Prevent overshooting.
                rotatingClockwise = false;
            }
            transform.Rotate(Vector3.forward, rotationChange);
            currentAngle += rotationChange;
        }
        else
        {
            if (currentAngle - rotationChange <= -maxAngle)
            {
                rotationChange = currentAngle + maxAngle; // Prevent overshooting.
                rotatingClockwise = true;
            }
            transform.Rotate(Vector3.forward, -rotationChange);
            currentAngle -= rotationChange;
        }
    }
}