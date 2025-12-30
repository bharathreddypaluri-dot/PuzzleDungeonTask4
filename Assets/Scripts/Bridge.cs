using UnityEngine;

public class Bridge : MonoBehaviour
{
 public Door1 door1;
 AudioSource audioSource;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D Collision)
    {
        if(Collision.CompareTag("Player"))
        {
            if(!door1.IsOpened)
            {
                audioSource.Play();
                UI.instance.OpenEndScreen();
            }
            
        }
        if(!Collision.CompareTag("Player"))
        {
            return;
        }
    }

}
