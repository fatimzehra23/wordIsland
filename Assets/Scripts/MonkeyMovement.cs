using UnityEngine;

public class MonkeyMovement : MonoBehaviour
{
    public float moveDistance = 2f;
    public float moveSpeed = 2f;

    private Vector3 startPos;
    private Vector3 targetPos;
    private bool goingRight = true;

    void Start()
    {
        startPos = transform.position;
        targetPos = startPos + Vector3.right * moveDistance;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.1f)
        {
            goingRight = !goingRight;
            targetPos = goingRight ? startPos + Vector3.right * moveDistance : startPos - Vector3.right * moveDistance;

            // Optionnel : Retourner le sprite ou modèle
            transform.localScale = new Vector3(goingRight ? 1 : -1, 1, 1);
        }
    }
}
