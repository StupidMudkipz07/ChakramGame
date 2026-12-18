using UnityEngine;

public class Shooter : MonoBehaviour
{
    [SerializeField] RangeEnemyController rangeEnemy;


    public void Shoot()
    {
        rangeEnemy.SpawnBullet();
    }
}
