using UnityEngine;

public class LocalTeleport : MonoBehaviour
{
    [Header("Точка назначения")]
    [SerializeField] private Transform destinationPoint;
    [SerializeField] private float holdDuration = 1.0f;

    private bool _isPlayerNear = false;
    private float _holdTimer = 0f;

    private void Update()
    {
        if (!_isPlayerNear) return;

        if (Input.GetKey(KeyCode.E))
        {
            _holdTimer += Time.deltaTime;
            if (InGameMenuUI.Instance != null)
            {
                InGameMenuUI.Instance.UpdateInteractionProgress(_holdTimer / holdDuration);
            }

            if (_holdTimer >= holdDuration)
            {
                TeleportPlayer();
            }
        }
        else
        {
            ResetHold();
        }
    }

    private void ResetHold()
    {
        _holdTimer = 0f;
        if (InGameMenuUI.Instance != null)
        {
            InGameMenuUI.Instance.UpdateInteractionProgress(0f);
        }
    }

    private void TeleportPlayer()
    {
        if (Player.Instance != null && destinationPoint != null)
        {
            var rb = Player.Instance.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;

            Player.Instance.transform.position = destinationPoint.position;
            Debug.Log("Игрок переместился по лестнице.");
        }
        ResetHold();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _isPlayerNear = true;
            if (InGameMenuUI.Instance != null)
            {
                InGameMenuUI.Instance.ShowInteractionPrompt("Зажмите [E], чтобы спуститься/подняться");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _isPlayerNear = false;
            if (InGameMenuUI.Instance != null)
            {
                InGameMenuUI.Instance.HideInteractionPrompt();
            }
            ResetHold();
        }
    }
}