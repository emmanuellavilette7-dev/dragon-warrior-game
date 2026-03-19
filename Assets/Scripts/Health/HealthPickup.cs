using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [Header("Health Pickup")]
    [SerializeField] private float healthValue = 1f;
    [SerializeField] private AudioClip pickupSound;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected) return;

        if (collision.CompareTag("Player"))
        {
            Health playerHealth = collision.GetComponent<Health>();

            if (playerHealth != null)
            {
                playerHealth.AddHealth(healthValue);

                if (pickupSound != null)
                    SoundManager.instance.PlaySound(pickupSound);

                collected = true;
                gameObject.SetActive(false);
            }
        }
    }
}