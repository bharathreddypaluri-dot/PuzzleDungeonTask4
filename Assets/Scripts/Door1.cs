using System;
using TMPro;
using UnityEngine;

public class Door1 : MonoBehaviour,IInteractable
{
    public bool IsOpened {get ; private set;}
    AudioSource audioManager;

 PlayerInventory inventory;
 public UIManager uIManager;
void Start()
    {
        audioManager = GetComponent<AudioSource>();
    }
	public void Interact()
	{
        if(!CanInteract())
        {
            return;
        }
        else
        {
            OpenDoor();
        }
		
	}

	public bool CanInteract()
	{
		if(IsOpened)
        {
            return false;
        }
        else
        {
            return true;
        }
	}
    void OpenDoor()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
         PlayerInventory inventory = player.GetComponent<PlayerInventory>();

            if (inventory != null && inventory.HasKey)
            {
                inventory.UseKey();
                audioManager.Play();
                UnlockDoor();
            }
        else
        {
               uIManager.ShowDoorLocked();           
        }
}

void UnlockDoor()
    {
        IsOpened = true;
        Destroy(gameObject);
    }
}