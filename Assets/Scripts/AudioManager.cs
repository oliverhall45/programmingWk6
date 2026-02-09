using UnityEngine;

public class AudioManager : Singleton<AudioManager>
{
    public void PlaySoundEffect(AudioSource source, AudioClip clip)
    {
        source.PlayOneShot(clip);
    }
}
