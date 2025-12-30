using UnityEngine;

public class Key : MonoBehaviour
{

public UIManager uIManager;
   private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            PlayerInventory inventory = collider.GetComponent<PlayerInventory>();
           if(inventory !=null)
            {
                inventory.CollectKey();
                uIManager.ShowKeyCollected();
                Destroy(gameObject);
            }
        }
    }
}
