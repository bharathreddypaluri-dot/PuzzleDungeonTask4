using UnityEngine;

public class gamefail : MonoBehaviour
{

 AudioSource audioSource;

 void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
public void Play()
     {
            audioSource.Play();
     }
}

