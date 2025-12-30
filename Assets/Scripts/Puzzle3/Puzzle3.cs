using UnityEngine;

public class Puzzle3 : MonoBehaviour
{
 public RedPressurePlate Red;
 public BluePressurePlate Blue;
 public GreenPressurePlate Green;

 public Block block;
 public Block1 block1;
 public Block2 block2;

 AudioSource audioManager;

 public int Number =0;
 bool check1;
 bool check2;

 public Door2 door;
    void Start()
    {
        audioManager = GetComponent<AudioSource>();
    }

    public void CheckPuzzle()
    {
        if(Number == 1)
        {
            if(Red.IsPressed && !Blue.IsPressed && !Green.IsPressed)
            {
                check1 = true;
            }
            else
            {
               check1 = false;
            }
        }
        if(Number == 2)
        {
            if(Red.IsPressed && Blue.IsPressed && !Green.IsPressed)
            {
                check2 = true;
            }
            else
            {
                check2 = false;
            }
        }
       if(Number==3){
        if(check1 && check2)
        {
            door.OpenDoor();
            audioManager.Play();
            
        }
        else
        {
            door.CloseDoor();
               ResetPuzzle();
        }
       }
    }

    void ResetPuzzle()
    {
        Number=0;
        block.Reset();
        block1.Reset();
        block2.Reset();
    }
}
