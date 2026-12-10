using UnityEngine;

public class PlayerAudioController : MonoBehaviour
{
   [SerializeField] AudioSource footStepAudioSource;
   [SerializeField] AudioSource DashAudioSource;
   [SerializeField] AudioSource JumpAudioSource;
   [SerializeField] AudioSource ThrowAudioSource;
   [SerializeField] AudioSource WallJumpAudioSource;
   [SerializeField] AudioSource WallSlideAudioSource;
    void Start()
    {
           }

    public void PlayFootstepSound()
    {
        footStepAudioSource.Play();
    }
    public void PlayDashSound()
    {
        DashAudioSource.Play();
    }
    public void PlayJumpSound()
    {
        JumpAudioSource.Play();
    }
    public void PlayThrowSound()
    {
        ThrowAudioSource.Play();
    }
    public void PlayWallJumpSound()
    {
        WallJumpAudioSource.Play();
    }
    public void PlayWallSlideSound()
    {
        WallSlideAudioSource.Play();
    }
}
