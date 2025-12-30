using UnityEngine;

public class Door2 : MonoBehaviour
{
    public Sprite openDoor;
    public Sprite closeDoor;

    public bool IsOpened =false;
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
        IsOpened = true;
        spriteRenderer.sprite = openDoor;
        polygonCollider.enabled = false;
        audioManager.Play();
    }

    public void CloseDoor()
    {
        IsOpened = false;
        spriteRenderer.sprite = closeDoor;
        polygonCollider.enabled = true;
    }
}

