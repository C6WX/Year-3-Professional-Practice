using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private int damage = 100;
    [SerializeField] private float lifetime = 5f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other != null)
        {
            ApplyDamage(other.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision != null)
        {
            ApplyDamage(collision.gameObject);
        }
    }

    private void ApplyDamage(GameObject hitObject)
    {
        if (hitObject == null)
        {
            return;
        }

        if (hitObject.CompareTag("Player") || hitObject.GetComponentInParent<Player>() != null)
        {
            return;
        }

        Health targetHealth = hitObject.GetComponent<Health>()
                              ?? hitObject.GetComponentInParent<Health>()
                              ?? hitObject.GetComponentInChildren<Health>();

        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}