using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
  public AudioSource SFXSource;

    public AudioClip baground;
    public AudioClip Zombiesound;

    public AudioClip ZombieDie;
    public AudioClip Door;

    public AudioClip FootSteps;

    public AudioClip PuzzleCompleted;
    public AudioClip lever;

 private void Start()
    {
        musicSource.clip = baground;
        musicSource.Play();
    }

  public void PlaySFX(AudioClip clip)
    {
      if(clip == Zombiesound)
      {
        SFXSource.clip = clip;
         SFXSource.loop = true;
        SFXSource.Play();
      }
      if(clip == ZombieDie)
    {
      SFXSource.clip = clip;
      SFXSource.loop = false;
      StartCoroutine(PlayForTime());
    }
    SFXSource.clip = clip;
         SFXSource.loop = false;
        SFXSource.Play();
    
    }

    IEnumerator PlayForTime()
  {
    SFXSource.Play();
    yield return new
    WaitForSeconds(2f);
    StopSFX();
  }

    public void StopSFX()
    {
        SFXSource.Stop();
    }

}

