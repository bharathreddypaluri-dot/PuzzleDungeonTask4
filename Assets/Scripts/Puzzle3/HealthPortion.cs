
using UnityEngine;

public class HealthPortion : MonoBehaviour
{
  private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            PlayerInventory inventory = collider.GetComponent<PlayerInventory>();
           if(inventory !=null)
            {
                inventory.CollectHealthPortion();
                Destroy(gameObject);
            }
        }
    }

}
