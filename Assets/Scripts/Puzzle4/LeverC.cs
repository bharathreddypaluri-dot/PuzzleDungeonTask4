using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.Rendering.Universal;

public class LeverC : MonoBehaviour,IInteractable
{
  
  public Sprite TriggeredLever;
  public ExitGate exitGate;
  private SpriteRenderer spriterenderer;

   public bool IsTriggered { get; private set; }

  AudioSource audioManager;


  void Awake()
    {
        spriterenderer = GetComponent<SpriteRenderer>();
        audioManager = GetComponent<AudioSource>();
    }
 

  public void Interact()
  {
    if(!CanInteract())
        {
            return;
        }
      TriggerLever();
  }

  public bool CanInteract()
  {
    if(IsTriggered)
        {
            return false;
        }
        else
        {
            return true;
        }
  }

  void TriggerLever()
    {
        IsTriggered = true;
        spriterenderer.GetComponent<SpriteRenderer>().sprite = TriggeredLever;
        audioManager.Play();
            exitGate.OpenDoor();
    }


}
