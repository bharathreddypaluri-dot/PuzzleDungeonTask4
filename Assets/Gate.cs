using UnityEngine;
using UnityEngine.UIElements;

public class Gate : MonoBehaviour, IInteractable
{
    
    public Sprite OpenGateSprite;
    public bool IsOpened {get; private set;}

  void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }
  public bool CanInteract()
    {
        return !IsOpened;
    }

    public void Interact()
    {
        if (!CanInteract())
        {
            return;
        }

        OpenGate();
    }

    private void OpenGate()
    {
        IsOpened = true;
        GetComponent<SpriteRenderer>().sprite = OpenGateSprite;
        GetComponent<BoxCollider2D>().enabled = false;
    }

   
}
