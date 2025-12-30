using UnityEngine;
using TMPro;

public class PuzzleHintManager : MonoBehaviour
{
    public static PuzzleHintManager Instance;

    public GameObject hintUI;
    public TMP_Text hintText;

    private string currentHint;
    private bool hintAlreadyShown = false;
    private bool puzzleSolved = false;

    void Awake()
    {
        Instance = this;
        hintUI.SetActive(false);
    }

    public void SetPuzzleHint(string hint)
    {
        currentHint = hint;
        hintAlreadyShown = false;
        puzzleSolved = false;
        hintUI.SetActive(false);
    }

    public void ShowHint()
    {
        if (puzzleSolved) return;
        if (hintAlreadyShown) return;

        hintAlreadyShown = true;
        hintUI.SetActive(true);
        hintText.text = currentHint;
    }

    public void PuzzleSolved()
    {
        puzzleSolved = true;
        hintUI.SetActive(false);
    }
    
}

