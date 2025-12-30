using System.Collections;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI keyCollectedText;
    public TextMeshProUGUI healthPortionText;
    public TextMeshProUGUI healthPortionUsedText;
    public TextMeshProUGUI UnlockedDoorText;
    public TextMeshProUGUI DoorLockedText;
    public TextMeshProUGUI InstructionsText;
    public float displayTime = 2f;

    public void ShowKeyCollected()
    {
        StartCoroutine(ShowText());
    }
   
   public void ShowHealthPortionCollected()
    {
        StartCoroutine(showText());
    }

    public void ShowUnlockDoor()
    {
        StartCoroutine(showtext());
    }

    public void ShowHealthPortionUsed()
    {
        StartCoroutine(Showtext());
    }
    public void ShowDoorLocked()
    {
        StartCoroutine(_ShowText());
    }
    public void ShowInstructions()
    {
        StartCoroutine(Show_Text());
    }
    IEnumerator ShowText()
    {
        keyCollectedText.gameObject.SetActive(true);
        keyCollectedText.text = "Key Collected";

        yield return new WaitForSeconds(displayTime);

        keyCollectedText.gameObject.SetActive(false);
    }
    IEnumerator showText()
    {
        healthPortionText.gameObject.SetActive(true);
        healthPortionText.text = "Health Portion Collected";

        yield return new WaitForSeconds(displayTime);

        healthPortionText.gameObject.SetActive(false);
    }
    IEnumerator showtext()
    {
        UnlockedDoorText.gameObject.SetActive(true);
        UnlockedDoorText.text = "Door Unlocked";

        yield return new WaitForSeconds(displayTime);

        UnlockedDoorText.gameObject.SetActive(false);
    }
    IEnumerator Showtext()
    {
        healthPortionUsedText.gameObject.SetActive(true);
        healthPortionUsedText.text = "Heath Porition is Used";

        yield return new WaitForSeconds(displayTime);

        healthPortionUsedText.gameObject.SetActive(false);
    }
    IEnumerator _ShowText()
    {
      DoorLockedText.gameObject.SetActive(true);
      DoorLockedText.text = "Door Locked !! Find Key";

      yield return new WaitForSeconds(displayTime);

      DoorLockedText.gameObject.SetActive(false);        
    }
    IEnumerator Show_Text()
    {
        InstructionsText.gameObject.SetActive(true);
        InstructionsText.text = "Press 'E' to Pull a Block ";

        yield return new WaitForSeconds(displayTime);

        InstructionsText.gameObject.SetActive(false);

    }
}
