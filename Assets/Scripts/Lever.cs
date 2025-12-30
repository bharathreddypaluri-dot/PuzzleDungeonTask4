
using UnityEngine;

public class Lever : MonoBehaviour,IInteractable
{
  public Sprite TriggeredLever;
  public GameObject Bridge;
  private SpriteRenderer spriterenderer;
   public bool IsTriggered { get; private set; }

    
    public Sprite UntriggerdLever;
    AudioSource audioManager;

  void Awake()
    {
        spriterenderer = gameObject.GetComponent<SpriteRenderer>();
        audioManager = GetComponent<AudioSource>();
    }
 
  public void Interact()
  {
    if(!CanInteract())
        {
            UnTriggerLever();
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
        Bridge.GetComponent<SpriteRenderer>().enabled = true;
    }

    void UnTriggerLever()
    {
        IsTriggered = false;
        spriterenderer.GetComponent<SpriteRenderer>().sprite = UntriggerdLever;
        Bridge.GetComponent<SpriteRenderer>().enabled = false;
    }

}
