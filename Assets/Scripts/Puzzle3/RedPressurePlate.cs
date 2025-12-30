using UnityEngine;

public class RedPressurePlate : MonoBehaviour
{   
    public Sprite PressedButton;

    public Sprite NormalButton;

    public Puzzle3 puzzle;

    private SpriteRenderer spriterenderer;
    public bool IsPressed = false;

    void Awake()
    {
        spriterenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Block"))
        {
            IsPressed = true;
            spriterenderer.sprite = PressedButton;
            puzzle.Number++;
            puzzle.CheckPuzzle();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Block"))
        {
            IsPressed = false;
            spriterenderer.sprite = NormalButton;
            puzzle.Number--;
            puzzle.CheckPuzzle();
        }
    }
}

