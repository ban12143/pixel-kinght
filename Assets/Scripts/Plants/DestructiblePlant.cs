using System;
using UnityEngine;

public class DestructiblePlant : MonoBehaviour
{
    public event EventHandler OnDestructibleTakeDamage;

    private void OnTriggerStay2D(Collider2D collision)
    {
        // Пытаемся получить компонент Player у того, кто коснулся куста
        if (collision.TryGetComponent(out Player player))
        {
            // Проверяем, машет ли игрок мечом прямо сейчас
            if (player.IsAttackActive())
            {
                OnDestructibleTakeDamage?.Invoke(this, EventArgs.Empty);
                Destroy(gameObject);

                // Перезапекаем сетку для скелетов
                if (NavMeshSurfaceManagement.Instance != null)
                {
                    NavMeshSurfaceManagement.Instance.RebakeNavmeshSurface();
                }
            }
        }
    }
}