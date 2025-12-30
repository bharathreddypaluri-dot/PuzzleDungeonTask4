using UnityEngine;

public class PuzzleCompleted : MonoBehaviour
{
    public RedFinalBlock Red;
    public BlueFinalBlock Blue;
    public GreenFinalBlock Green;

    public GameObject Chest;
    AudioSource audioManager;

    void Start()
    {
        Chest.SetActive(false);
        audioManager = GetComponent<AudioSource>();
    }

    public void CheckPuzzle()
    {
        Debug.Log("CheckingPuzzle...");
        if (!(Red.isOccupied && Blue.isOccupied && Green.isOccupied))
            return;

        if (Red.isCorrect && Blue.isCorrect && Green.isCorrect)
        {
            Chest.SetActive(true);
            audioManager.Play();
        }
        else
        {
            ResetAllBlocks();
        }
    }

    void ResetAllBlocks()
    {
        Red.ResetBlock();
        Blue.ResetBlock();
        Green.ResetBlock();
    }
}
