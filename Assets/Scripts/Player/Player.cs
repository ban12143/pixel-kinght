using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    public event EventHandler OnKeysAmountChanged;
    public int GetKeysCount() => _keysCount;

    public event EventHandler OnPlayerDeath;
    public event EventHandler OnFlashBlink;
    public event EventHandler OnPlayerAttack;

    [Header("Movement (Перемещение)")]
    [SerializeField] private float movingSpeed = 10f;

    [Header("Health (Здоровье)")]
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private float damageRecoveryTime = 0.5f;

    [Header("Dash (Рывок)")]
    [SerializeField] private int dashSpeed = 4;
    [SerializeField] private float dashTime = 0.2f;
    [SerializeField] private float dashCoolDownTime = 0.25f;
    [SerializeField] private TrailRenderer trailRenderer;

    [Header("Stamina (Энергия)")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaRegenRate = 25f;
    [SerializeField] private float dashStaminaCost = 30f;

    [Header("Combat Settings (Полигон Коллайдер Атаки)")]
    [SerializeField] private PolygonCollider2D attackPolygonCollider;
    [SerializeField] private int damageAmount = 2;

    private int _currentHealth;
    private float _currentStamina;

    private Rigidbody2D _rb;
    private Vector2 _movementVector;
    private Camera _mainCamera;
    private KnockBack _knockBack;

    private bool _isAlive = true;
    private bool _isRunning;
    private bool _isAttackActive;
    private bool _canDash = true;
    private bool _canDamageRecovery = true;

    private int _keysCount = 0;

    // Список врагов, которые УЖЕ получили урон за текущий замах меча
    private List<EnemyEntity> _hitEnemiesThisAttack = new List<EnemyEntity>();

    private void Awake()
    {
        Instance = this;
        _rb = GetComponent<Rigidbody2D>();
        _knockBack = GetComponent<KnockBack>();
        _mainCamera = Camera.main;

        _currentHealth = maxHealth;
        _currentStamina = maxStamina;
    }

    private void Start()
    {
        GameInput.Instance.OnPlayerAttack += GameInput_OnPlayerAttack;
        GameInput.Instance.OnPlayerDash += GameInput_OnPlayerDash;

        // На старте отключаем атакующий коллайдер меча
        if (attackPolygonCollider != null) attackPolygonCollider.enabled = false;
    }

    private void Update()
    {
        if (!_isAlive) return;

        _movementVector = GameInput.Instance.GetMovementVector();
        _isRunning = _movementVector != Vector2.zero;

        // Регенерация стамины, когда не делаем рывок
        if (_currentStamina < maxStamina)
        {
            _currentStamina += staminaRegenRate * Time.deltaTime;
            _currentStamina = Mathf.Clamp(_currentStamina, 0f, maxStamina);
        }
    }

    private void FixedUpdate()
    {
        if (!_isAlive || _knockBack.IsGettingKnockedBack) return;
        _rb.linearVelocity = _movementVector * movingSpeed;
    }

    private void GameInput_OnPlayerAttack(object sender, EventArgs e)
    {
        if (!_isAlive) return;
        OnPlayerAttack?.Invoke(this, EventArgs.Empty);
    }

    private void GameInput_OnPlayerDash(object sender, EventArgs e)
    {
        if (!_isAlive || !_canDash || _currentStamina < dashStaminaCost) return;
        StartCoroutine(DashCoroutine());
    }

    private IEnumerator DashCoroutine()
    {
        _canDash = false;
        _currentStamina -= dashStaminaCost;

        float originalSpeed = movingSpeed;
        movingSpeed *= dashSpeed;
        if (trailRenderer != null) trailRenderer.emitting = true;

        yield return new WaitForSeconds(dashTime);

        movingSpeed = originalSpeed;
        if (trailRenderer != null) trailRenderer.emitting = false;

        yield return new WaitForSeconds(dashCoolDownTime);
        _canDash = true;
    }

    // --- ФИЗИЧЕСКОЕ НАНЕСЕНИЕ УРОНА ПРИ КАСАНИИ МЕЧА ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Если окно нанесения урона закрыто — ничего не делаем
        if (attackPolygonCollider == null || !attackPolygonCollider.enabled) return;

        // Если коснулись врага
        if (collision.TryGetComponent(out EnemyEntity enemy))
        {
            // Если этот враг еще НЕ получал урон за этот конкретный взмах меча
            if (!_hitEnemiesThisAttack.Contains(enemy))
            {
                enemy.TakeDamage(damageAmount); // Наносим ему урон
                _hitEnemiesThisAttack.Add(enemy); // Запоминаем его, чтобы больше не бить на этом взмахе
                Debug.Log($"Игрок нанес {damageAmount} урона врагу {enemy.name}!");
            }
        }
    }

    public void AddKey(int amount)
    {
        _keysCount += amount;
        OnKeysAmountChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool TryUseKey()
    {
        if (_keysCount > 0)
        {
            _keysCount--;
            OnKeysAmountChanged?.Invoke(this, EventArgs.Empty);
            return true;
        }
        return false;
    }

    public void Heal(int healAmount)
    {
        if (!_isAlive) return;

        _currentHealth += healAmount;
        _currentHealth = Mathf.Clamp(_currentHealth, 0, maxHealth);

        Debug.Log($"[HEAL] Player healed by {healAmount} HP. Current HP: {_currentHealth}/{maxHealth}");
    }

    public void TakeDamage(Transform damageSource, int damageAmount)
    {
        if (!_isAlive || !_canDamageRecovery) return;

        _currentHealth -= damageAmount;
        OnFlashBlink?.Invoke(this, EventArgs.Empty);

        if (_knockBack != null)
        {
            _knockBack.GetKnockedBack(damageSource);
        }

        StartCoroutine(DamageRecoveryCoroutine());

        if (_currentHealth <= 0)
        {
            _isAlive = false;
            _rb.linearVelocity = Vector2.zero;
            OnPlayerDeath?.Invoke(this, EventArgs.Empty);
        }


    }

    public void StartAttackDamage()
    {
        _hitEnemiesThisAttack.Clear();
        if (attackPolygonCollider != null)
        {
            attackPolygonCollider.enabled = true;
        }
    }
    public void StopAttackDamage()
    {
        if (attackPolygonCollider != null)
        {
            attackPolygonCollider.enabled = false;
        }
        _hitEnemiesThisAttack.Clear();
    }

    private IEnumerator DamageRecoveryCoroutine()
    {
        _canDamageRecovery = false;
        yield return new WaitForSeconds(damageRecoveryTime);
        _canDamageRecovery = true;
    }

    public void StartDamageWindow()
    {
        _hitEnemiesThisAttack.Clear();
        if (attackPolygonCollider != null)
        {
            attackPolygonCollider.enabled = true;
        }
    }

    public void EndDamageWindow()
    {
        if (attackPolygonCollider != null)
        {
            attackPolygonCollider.enabled = false; // Закрываем окно урона (выключаем коллайдер меча)
        }
        _hitEnemiesThisAttack.Clear(); // Чистим список
    }

    public bool IsAttackActive() => _isAttackActive;
    public bool IsAlive() => _isAlive;
    public bool IsRunning() => _isRunning;

    public float GetHealthNormalized() => (float)_currentHealth / maxHealth;
    public float GetStaminaNormalized() => _currentStamina / maxStamina;

    public Vector3 GetPlayerScreenPosition()
    {
        return _mainCamera.WorldToScreenPoint(transform.position);
    }

    private void OnDestroy()
    {
        if (GameInput.Instance != null)
        {
            GameInput.Instance.OnPlayerAttack -= GameInput_OnPlayerAttack;
            GameInput.Instance.OnPlayerDash -= GameInput_OnPlayerDash;
        }
    }
}