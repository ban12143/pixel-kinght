using UnityEngine;

public class PickableKey : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player))
        {
            player.AddKey(1);
            Debug.Log("Key collected!");
            Destroy(gameObject); // Ключ исчезает со сцены
        }
    }
}