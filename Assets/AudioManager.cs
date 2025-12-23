using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
  public AudioSource SFXSource;

    public AudioClip baground;
    public AudioClip Zombiesound;

    public AudioClip ZombieDie;

 private void Start()
    {
        musicSource.clip = baground;
        musicSource.Play();
    }

  public void PlaySFX(AudioClip clip)
    {
        SFXSource.clip = clip;
         SFXSource.loop = true;
        SFXSource.Play();
    }

    public void StopSFX()
    {
        SFXSource.Stop();
    }

}

