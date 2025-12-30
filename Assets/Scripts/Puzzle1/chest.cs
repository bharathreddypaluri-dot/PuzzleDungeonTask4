using UnityEngine;

public class chest : MonoBehaviour , IInteractable
{
    public Sprite Openchest;
    public GameObject itemPrefab;

public bool IsOpened{get ; private set ;}



 public bool CanInteract()
    {
        return (!IsOpened);
    }

    public void Interact()
    {
        if(!CanInteract())
        {
            return;
        }
        else
        {
            OpenChest();
            if(itemPrefab)
            {
            GameObject droppeditem = Instantiate(itemPrefab,transform.position +Vector3.right*2f, Quaternion.identity);
            }
        }
    }

    void OpenChest()
    {
        IsOpened =true;
        GetComponent<SpriteRenderer>().sprite = Openchest;

    }
}
