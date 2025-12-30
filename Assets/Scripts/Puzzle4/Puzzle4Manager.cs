using UnityEngine;

public class Puzzle4Manager : MonoBehaviour
{
  public PressurePlate2 pressurePlate2;
  public LeverA leverA;
  
  public GameObject Tile;

public GameObject LeverB;
 AudioSource audioSource;

void Start()
  {
    audioSource = GetComponent<AudioSource>();
  }
  public bool StateLocked = false;

  void Update()
    {
        if(StateLocked)
        {
            return;
        }
        if(pressurePlate2.IsPressed)
        {
            LockState();
            audioSource.Play();
        }
    }
    void LockState()
    {
        StateLocked = true;
       leverA.PullLever();
       Tile.SetActive(false);
       LeverB.SetActive(true);
    }
}
