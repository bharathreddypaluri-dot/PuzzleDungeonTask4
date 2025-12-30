using UnityEngine;

public class Door : MonoBehaviour
{
    public Sprite openDoor;
    public Sprite closeDoor;

    AudioSource audioManager;

    private SpriteRenderer spriteRenderer;
    private PolygonCollider2D polygonCollider;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        polygonCollider = GetComponent<PolygonCollider2D>();
        audioManager = GetComponent<AudioSource>();
    }

    public void OpenDoor()
    {
        spriteRenderer.sprite = openDoor;
        polygonCollider.enabled = false;
        audioManager.Play();
    }

    public void CloseDoor()
    {
        spriteRenderer.sprite = closeDoor;
        polygonCollider.enabled = true;
        audioManager.Play();
    }
}
