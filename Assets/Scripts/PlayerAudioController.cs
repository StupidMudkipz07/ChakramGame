using UnityEngine;

public class PlayerAudioController : MonoBehaviour
{
   [SerializeField] AudioSource footStepAudioSource;
   [SerializeField] AudioSource DashAudioSource;
   [SerializeField] AudioSource JumpAudioSource;
   [SerializeField] AudioSource ThrowAudioSource;
   [SerializeField] AudioSource WallJumpAudioSource;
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
        Debug.Log("kf,jf,jljyf");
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
}
