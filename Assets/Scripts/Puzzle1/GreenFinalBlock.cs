using NUnit.Framework;
using UnityEngine;

public class GreenFinalBlock : MonoBehaviour
{
    public Transform GreenBlockI;
    public bool isCorrect;
    public bool isOccupied;

    private Vector3 startPos;

    void Start()
    {
        startPos = GreenBlockI.position;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Green"))
        {
           // GreenBlockI.position = transform.position;
            isCorrect = true;
            isOccupied = true;
             FindFirstObjectByType<PuzzleCompleted>().CheckPuzzle();
        }
        else if (collision.CompareTag("Red") || collision.CompareTag("Blue"))
        {
            isOccupied = true;
            isCorrect = false;
             FindFirstObjectByType<PuzzleCompleted>().CheckPuzzle();
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Green"))
        {
            isCorrect = false;
            isOccupied = true;
        }
        else if (collision.CompareTag("Red") || collision.CompareTag("Blue"))
        {
            isOccupied = false;
        }
        
    }

    public void ResetBlock()
    {
        GreenBlockI.position = startPos;
        isCorrect = false;
        isOccupied = false;
    }
}
