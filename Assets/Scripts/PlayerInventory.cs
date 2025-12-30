using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
  public bool HasKey = false;

  public bool HasHealthPortion = false;

  public UIManager uIManager;

  public void CollectKey()
    {
        HasKey = true;
        Debug.Log("Key Collected");
    }

    public void UseKey()
    {
        HasKey = false;
      uIManager.ShowUnlockDoor();
        Debug.Log("Key Used");
    }

    public void CollectHealthPortion()
    {
        HasHealthPortion = true;
        uIManager.ShowHealthPortionCollected();
        Debug.Log("Healthportion collected");
    }
    public void UseHealthPortion()
    {
        HasHealthPortion = false;
        uIManager.ShowHealthPortionUsed();
        Debug.Log("Healthportion used");
    }

}
