using UnityEngine;

public class LeverB : MonoBehaviour,IInteractable
{
    public Puzzle4Manager puzzle4Manager;
    private SpriteRenderer spriteRenderer;

    public Sprite PulledLever;
    public GameObject LeverC;
    public bool IsTriggered;

AudioSource audioManager;
void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
       audioManager = GetComponent<AudioSource>();
    }
void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }
 public void Interact()
    {
        if(!CanInteract())
        {
            return;
        }
        else
        {
            PullLever();
        }
    }

    public bool CanInteract()
    {
        if(puzzle4Manager.StateLocked)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    void PullLever()
    {
      spriteRenderer.GetComponent<SpriteRenderer>().sprite = PulledLever;
      audioManager.Play();  
       LeverC.GetComponent<BoxCollider2D>().enabled = true;
       gameObject.GetComponent<BoxCollider2D>().enabled = false;      
    }

}
