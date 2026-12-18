using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class VignetteController : MonoBehaviour
{
    [SerializeField] Volume volume;
    [SerializeField] PlayerController player;
    [SerializeField] float targetIntensity;
    [SerializeField] float slowdownTime;
    bool _isLerping;

    Vignette damageVignette;

    void Awake()
    {
        if (volume == null)
        {
            Debug.LogError("Assign a Volume to the VignetteController.", this);
            enabled = false;
            return;
        }

        if (!volume.profile.TryGet(out damageVignette))
        {
            Debug.LogError("The Volume profile does not contain a Vignette override.", this);
            enabled = false;
        }
        volume.priority = 1;
        player.OnStun.AddListener(() => { damageVignette.intensity.value = targetIntensity; _isLerping = false; volume.priority = 2; });
        player.OnEndStun.AddListener(() => { _isLerping = true; volume.priority = 1; });
    }

    void FixedUpdate()
    {
        if (_isLerping)
        {
            //damageVignette.intensity.value = Mathf.Lerp(damageVignette.intensity.value, 0, slowdownTime * Time.deltaTime);
            damageVignette.intensity.value = damageVignette.intensity.value - slowdownTime * Time.deltaTime;
            if (damageVignette.intensity.value <= 0)
            {
                _isLerping = false;
            }
        }

    }
}