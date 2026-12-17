using UnityEngine;

public class AudioDistance : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] Transform player;
    [SerializeField] float maxDistance = 5f;


    void Update()
    {
        float distance = Vector3.Distance(player.position, transform.position);
        float volume = Mathf.Clamp01(1 - (distance / maxDistance));
        audioSource.volume = volume;
    }
}
