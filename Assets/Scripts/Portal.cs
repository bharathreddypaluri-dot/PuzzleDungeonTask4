using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class Portal : MonoBehaviour
{
    public Transform destination;
    public Collider2D targetBounds;

    private CinemachineConfiner2D confiner;
    private Collider2D portalCollider;

    void Awake()
    {
        var cam = FindAnyObjectByType<CinemachineCamera>();
        confiner = cam.GetComponent<CinemachineConfiner2D>();
        portalCollider = GetComponent<Collider2D>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        StartCoroutine(Teleport(collision));
    }

    IEnumerator Teleport(Collider2D player)
    {
        // Disable this portal so it can't retrigger
        portalCollider.enabled = false;

        // Teleport player
        player.transform.position = destination.position;

        // Update camera bounds
        confiner.BoundingShape2D = targetBounds;
        confiner.InvalidateBoundingShapeCache();

        // Small delay before re-enabling portal
        yield return new WaitForSeconds(0.2f);

        portalCollider.enabled = true;
    }
}
