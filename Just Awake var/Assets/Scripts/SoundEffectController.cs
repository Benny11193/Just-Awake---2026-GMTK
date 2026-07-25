using UnityEngine;

public class SoundEffectController : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource JumpSoundEffect;
    public AudioSource ScorePlusSoundEffect;
    public AudioSource LargeScorePlusSoundEffect;
    public AudioSource DeploySoundEffect;
    public AudioSource HurtSoundEffect;

    public void PlayOneShotJumpSoundEffect()
    {
        JumpSoundEffect.PlayOneShot(JumpSoundEffect.clip);
    }

    public void PlayScorePlusSoundEffect()
    {
        ScorePlusSoundEffect.Play();
    }

    public void TrimmingScorePlusSoundEffect()
    {
        if (ScorePlusSoundEffect.time >= 1f) ScorePlusSoundEffect.time = 0f;
    }

    public void PlayOneShotLargeScorePlusSoundEffect()
    {
        LargeScorePlusSoundEffect.PlayOneShot(LargeScorePlusSoundEffect.clip);
    }

    public void PlayOneShotDeploySoundEffect()
    {
        DeploySoundEffect.PlayOneShot(DeploySoundEffect.clip);
    }

    public void PlayOneShotHurtSoundEffect()
    {
        HurtSoundEffect.PlayOneShot(HurtSoundEffect.clip);
    }
}
