using UnityEngine;

public class PressurePlate2 : MonoBehaviour
{
 public Sprite NormalButton;
 public Sprite PressedButton;
public bool IsPressed = false;
 private SpriteRenderer spriterenderer;

void Start()
    {
        spriterenderer = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") || collision.CompareTag("Block"))
        {
            spriterenderer.GetComponent<SpriteRenderer>().sprite = PressedButton;
            IsPressed = true;
        }
    }

 void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") || collision.CompareTag("Block"))
        {
            spriterenderer.GetComponent<SpriteRenderer>().sprite = NormalButton;
            IsPressed = false;
        }
    }
}
