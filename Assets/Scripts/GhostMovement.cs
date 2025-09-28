using UnityEngine;

public class GhostMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float floatStrength = 0.5f;
    public float changeDirectionTime = 2f;
    public float maxDistance = 3f;

    private Vector3 initialPosition;
    private float directionTimer = 0f;
    private Vector2 moveDirection;

    void Start()
    {
        initialPosition = transform.position;
        ChooseNewDirection();
    }

    void Update()
    {
        // Floating effect
        float floatOffset = Mathf.Sin(Time.time * 2f) * floatStrength;
        Vector3 verticalOffset = new Vector3(0f, floatOffset * Time.deltaTime, 0f);

        // Attempt to move
        Vector3 horizontalMovement = (Vector3)(moveDirection * moveSpeed * Time.deltaTime);
        Vector3 proposedPosition = transform.position + horizontalMovement + verticalOffset;

        // Check if staying within maxDistance from initial position
        if (Vector3.Distance(initialPosition, proposedPosition) <= maxDistance)
        {
            transform.position = proposedPosition;
        }
        else
        {
            // Stay in place, just apply floating
            transform.position += verticalOffset;
            ChooseNewDirection();
        }

        // Change direction at fixed interval
        directionTimer += Time.deltaTime;
        if (directionTimer >= changeDirectionTime)
        {
            ChooseNewDirection();
            directionTimer = 0f;
        }
    }

    void ChooseNewDirection()
    {
        // Slightly favor staying closer to initial position
        Vector2 randomDir = Random.insideUnitCircle.normalized;
        moveDirection = randomDir;
    }
}
