using UnityEngine;

public class Puzzle : MonoBehaviour
{
    [TextArea]
    public string hint;

    private bool isSolved = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isSolved)
        {
            PuzzleHintManager.Instance.SetPuzzleHint(hint);
        }
    }

    public void SolvePuzzle()
    {
        isSolved = true;
        PuzzleHintManager.Instance.PuzzleSolved();
    }
    
}
