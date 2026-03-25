using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public float damagePerSecond = 20f;

    void OnTriggerStay(Collider other)
    {
        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (stats != null)
        {
            stats.TakeDamage(damagePerSecond * Time.deltaTime);
        }
    }
}