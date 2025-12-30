using UnityEngine;
using System.Collections;

public class LeverA : MonoBehaviour,IInteractable
{
  public bool IsActive = false;
  public float ActiveTime = 5f;

  public Sprite ActiveLever;
  public Sprite Lever;

  public bool isPulled = false;
  
  public PressurPlate1 pressureplate1;

  public Puzzle4Manager puzzle4Manager;
private SpriteRenderer spriteRenderer;
 AudioSource  audioManager;
void Start()
    {
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        audioManager = GetComponent<AudioSource>();
    }


  private Coroutine timerCoroutine;

  public void PullLever()
    {
        if(puzzle4Manager.StateLocked)
        {
              spriteRenderer.GetComponent<SpriteRenderer>().sprite = ActiveLever;
        pressureplate1.gameObject.SetActive(true);
            return;
        }
        if(IsActive)
        {
            return;
        }

        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
        }

        IsActive = true;
        spriteRenderer.GetComponent<SpriteRenderer>().sprite = ActiveLever;
        audioManager.Play();
        pressureplate1.gameObject.SetActive(true);
        Debug.Log("Lever Activated");

        timerCoroutine = StartCoroutine(DeactivateAfterTime());
    }

    IEnumerator DeactivateAfterTime()
    {
        yield return new WaitForSeconds(ActiveTime);

        IsActive = false;
         spriteRenderer.GetComponent<SpriteRenderer>().sprite = Lever;
         audioManager.Play();
         pressureplate1.gameObject.SetActive(false);
        Debug.Log("Lever Deactivated");

        timerCoroutine = null;
    }
    public bool CanInteract()
    {
        if(isPulled)
        {
            return false;
         }
        else
        {
            return true;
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
}
