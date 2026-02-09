using NodeCanvas.Framework;
using UnityEngine;

public class ToggleScoutingActionTask : ActionTask
{
    public BBParameter<bool> scoutingBBP;
    public AudioSource audioSource;
    public AudioClip whistleSFX;

    protected override void OnExecute()
    {
        scoutingBBP.value = !scoutingBBP.value;

        AudioManager.Instance.PlaySoundEffect(audioSource, whistleSFX);
        Debug.Log("Toggle scouting!");

        EndAction(true);
    }
}
