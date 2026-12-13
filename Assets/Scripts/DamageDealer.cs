using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    [SerializeField] float _dps; // damage per second

    void OnTriggerStay2D(Collider2D collision)
    {
        // hurt only the player
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        if (collision.gameObject.TryGetComponent(out EntityHealth entityHealth))
        {
            // small portion every physics tick = _dps per second in total
            entityHealth.LoseHealth(Time.fixedDeltaTime * _dps);
        }
    }
}