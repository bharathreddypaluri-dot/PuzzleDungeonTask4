using UnityEngine;

public class BlueFinalBlock : MonoBehaviour
{
    public Transform BlueBlockI;
    public bool isCorrect;
    public bool isOccupied;

    private Vector3 startPos;

    void Start()
    {
        startPos = BlueBlockI.position;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Blue"))
        {
          //  BlueBlockI.position = transform.position;
            isCorrect = true;
            isOccupied = true;
             FindFirstObjectByType<PuzzleCompleted>().CheckPuzzle();
        }
        else if (collision.CompareTag("Red") || collision.CompareTag("Green"))
        {
            isOccupied = true;
            isCorrect = false;
             FindFirstObjectByType<PuzzleCompleted>().CheckPuzzle();
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Blue"))
        {
          //  BlueBlockI.position = transform.position;
            isCorrect = false;
            isOccupied = false;
             FindFirstObjectByType<PuzzleCompleted>().CheckPuzzle();
        }
        else if (collision.CompareTag("Red") || collision.CompareTag("Green"))
        {
            isOccupied = false;
             FindFirstObjectByType<PuzzleCompleted>().CheckPuzzle();
        }
    }

    public void ResetBlock()
    {
        BlueBlockI.position = startPos;
        isCorrect = false;
        isOccupied = false;
    }
}

