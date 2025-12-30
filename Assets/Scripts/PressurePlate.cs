using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public Door door;   

    public Sprite PressedButton;

    public Sprite NormalButton;

    private SpriteRenderer spriterenderer;

    void Awake()
    {
        spriterenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Block"))
        {
            door.OpenDoor();
            spriterenderer.sprite = PressedButton;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Block"))
        {
            door.CloseDoor();
            spriterenderer.sprite = NormalButton;
        }
    }
}

