using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class VignetteControllerSlowdown : MonoBehaviour
{
    [SerializeField] Volume volume;
    [SerializeField] PlayerController player;
    [SerializeField] float targetIntensity;
    [SerializeField] float slowdownTime;
    bool _isLerping = false;

    Vignette slowdownVignette;

    void Awake()
    {
        if (volume == null)
        {
            Debug.LogError("Assign a Volume to the VignetteController.", this);
            enabled = false;
            return;
        }

        if (!volume.profile.TryGet(out slowdownVignette))
        {
            Debug.LogError("The Volume profile does not contain a Vignette override.", this);
            enabled = false;
            return;
        }
        volume.priority = 1;
        player.ContiniousSlowdown.AddListener(StartSlowdownVignette);
        player.OnEndSlowdown.AddListener(FadeOutSlowdownVignette);
    }

    void StartSlowdownVignette()
    {
        _isLerping = false;
        slowdownVignette.intensity.value = targetIntensity;
        volume.priority = 2;
    }

    void FadeOutSlowdownVignette()
    {
        _isLerping = true;
        volume.priority = 1;
    }

    void FixedUpdate()
    {
        if (_isLerping)
        {
            slowdownVignette.intensity.value = Mathf.MoveTowards(
                slowdownVignette.intensity.value,
                0f,
                slowdownTime * Time.fixedDeltaTime);

            if (slowdownVignette.intensity.value <= 0)
            {
                _isLerping = false;
            }
        }

    }
}