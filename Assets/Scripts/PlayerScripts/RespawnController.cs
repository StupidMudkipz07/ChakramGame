using UnityEngine;

public class RespawnController : MonoBehaviour
{
    [SerializeField] PlayerController player;

    public void SetRespawn()
    {
        player.respawn = transform;
    }
}