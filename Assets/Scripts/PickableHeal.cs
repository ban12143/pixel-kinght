using UnityEngine;

public class PickableHeal : MonoBehaviour
{
    [Header("Heal Settings")]
    [SerializeField] private int healAmount = 3;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player))
        {
            player.Heal(healAmount);

            Debug.Log("Health potion collected!");

            Destroy(gameObject);
        }
    }
}