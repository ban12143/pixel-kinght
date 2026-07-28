using System.Collections;
using UnityEngine;

public class LevelGate : MonoBehaviour
{
    [Header("Scene Transition Settings")]
    [SerializeField] private int nextSceneIndex = 1;

    [Header("Hold Settings")]
    [SerializeField] private float holdDuration = 1.5f;

    [Header("Teleport Trigger (Inside the Gate)")]
    [SerializeField] private Collider2D teleportTrigger; // Коллайдер прохода внутри ворот

    private bool _isPlayerNear = false;
    private bool _isOpen = false;
    private float _holdTimer = 0f;
    private Animator _animator;
    private LevelLoader _levelLoader;

    private static readonly int OpenTrigger = Animator.StringToHash("OpenGate");

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _levelLoader = FindFirstObjectByType<LevelLoader>();

        // На старте проход закрыт, зайти нельзя
        if (teleportTrigger != null) teleportTrigger.enabled = false;
    }

    private void Start()
    {
        if (InGameMenuUI.Instance != null)
        {
            InGameMenuUI.Instance.HideInteractionPrompt();
        }
    }

    private void Update()
    {
        if (!_isPlayerNear || _isOpen) return;

        // Если игрок зажал кнопку взаимодействия E
        if (Input.GetKey(KeyCode.E))
        {
            if (Player.Instance != null && Player.Instance.GetKeysCount() > 0)
            {
                _holdTimer += Time.deltaTime;

                if (InGameMenuUI.Instance != null)
                {
                    InGameMenuUI.Instance.UpdateInteractionProgress(_holdTimer / holdDuration);
                }

                if (_holdTimer >= holdDuration)
                {
                    if (Player.Instance.TryUseKey())
                    {
                        OpenGate();
                    }
                }
            }
            else
            {
                ResetHold();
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

    private void OpenGate()
    {
        _isOpen = true;
        ResetHold();

        if (InGameMenuUI.Instance != null)
        {
            InGameMenuUI.Instance.HideInteractionPrompt();
        }

        if (_animator != null)
        {
            _animator.SetTrigger(OpenTrigger);
        }

        Debug.Log("Gate opening triggered...");
    }

    // --- ANIMATION EVENT METHOD ---
    // Поставь этот ивент примерно на 50-70% анимации поднятия ворот!
    public void EnableTeleport()
    {
        if (teleportTrigger != null)
        {
            teleportTrigger.enabled = true;
            Debug.Log("Gate is open! Passage enabled.");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player))
        {
            // Если ворота уже открыты и игрок касается коллайдера телепорта
            if (_isOpen && teleportTrigger != null && teleportTrigger.enabled)
            {
                if (_levelLoader != null)
                {
                    _levelLoader.LoadLevelAsync(nextSceneIndex);
                }
                return;
            }

            // Если закрыты — показываем подсказку на английском
            if (!_isOpen)
            {
                _isPlayerNear = true;
                if (InGameMenuUI.Instance != null)
                {
                    string promptText = player.GetKeysCount() > 0
                        ? "Hold [E] to use the Key"
                        : "Requires a Key to open";
                    InGameMenuUI.Instance.ShowInteractionPrompt(promptText);
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player))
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