using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
  
  private IInteractable interactableinrange=null;
  public GameObject textdisplay;

    void Start()
    {
        textdisplay.SetActive(false);
    }

     public void OnInteract(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            interactableinrange?.Interact();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<IInteractable>(out IInteractable interactable) && interactable.CanInteract())
        {
            interactableinrange=interactable;
            textdisplay.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.TryGetComponent<IInteractable>(out IInteractable interactable) && interactableinrange == interactable)
        {
            interactableinrange=null;
            textdisplay.SetActive(false);
        }
    }

}