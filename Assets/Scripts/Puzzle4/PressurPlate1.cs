using UnityEngine;

public class PressurPlate1 : MonoBehaviour
{


 public Sprite NormalButton;
 public Sprite PressedButton;

 private SpriteRenderer spriterenderer;

 public PressurePlate2 pressurePlate2;

void Start()
    {
        spriterenderer = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") || collision.CompareTag("Block"))
        {
            spriterenderer.GetComponent<SpriteRenderer>().sprite = PressedButton;
            pressurePlate2.gameObject.SetActive(true);
        }
    }

 void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") || collision.CompareTag("Block"))
        {
            spriterenderer.GetComponent<SpriteRenderer>().sprite = NormalButton;
              pressurePlate2.gameObject.SetActive(false);
        }
    }

}
