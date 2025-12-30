using UnityEngine;

public class PullableBlock : MonoBehaviour
{
    public float pullSpeed = 4f;

    private Rigidbody2D rb;
    private Transform player;
    private bool isPulling;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (!isPulling || player == null) return;

        Vector2 direction = ((Vector2)player.position - rb.position).normalized;
        rb.MovePosition(rb.position + direction * pullSpeed * Time.fixedDeltaTime);
    }

    public void StartPull(Transform playerTransform)
    {
        player = playerTransform;
        isPulling = true;
    }

    public void StopPull()
    {
        isPulling = false;
        player = null;
    }
}
