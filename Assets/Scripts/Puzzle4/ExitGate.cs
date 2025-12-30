using UnityEngine;

public class ExitGate : MonoBehaviour
{
    private Animator anim;
    
    private bool isOpened = false;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void OpenDoor()
    {
        if(isOpened)
        {
            return;
        }
        isOpened = true;
        anim.SetTrigger("Open");
        gameObject.GetComponent<PolygonCollider2D>().enabled = false;
    }
 public void DisableAnimator(GameObject gate)
{
    GetComponent<Animator>().enabled = false;
}

}
