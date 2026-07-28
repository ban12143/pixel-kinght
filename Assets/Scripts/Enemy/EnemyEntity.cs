using System;
using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(EnemyAI))]
public class EnemyEntity : MonoBehaviour
{
    [Header("Настройки Врага")]
    [SerializeField] private EnemySO enemySO;

    public event EventHandler OnTakeHit;
    public event EventHandler OnDeath;

    private int _currentHealth;

    private PolygonCollider2D _polygonCollider2D;
    private BoxCollider2D _boxCollider2D;
    private EnemyAI _enemyAI;

    private void Awake()
    {
        _polygonCollider2D = GetComponent<PolygonCollider2D>();
        _boxCollider2D = GetComponent<BoxCollider2D>();
        _enemyAI = GetComponent<EnemyAI>();
    }

    private void Start()
    {
        if (enemySO != null)
        {
            _currentHealth = enemySO.enemyHealth;
        }
        else
        {
            Debug.LogError($"На объекте {gameObject.name} не назначен EnemySO в инспекторе!");
            _currentHealth = 10;
        }

        PolygonColliderTurnOff();
    }

    private void LateUpdate()
    {
        Vector3 currentRotation = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(0f, currentRotation.y, 0f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!_polygonCollider2D.enabled) return;

        if (collision.transform.TryGetComponent(out Player player))
        {
            if (collision.IsTouching(_polygonCollider2D))
            {
                if (enemySO != null)
                {
                    player.TakeDamage(transform, enemySO.enemyDamageAmount);
                }
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (_currentHealth <= 0) return;

        _currentHealth -= damage;
        OnTakeHit?.Invoke(this, EventArgs.Empty);

        DetectDeath();
    }

    //оставляем только по одной копии этих методов
    public void PolygonColliderTurnOff()
    {
        _polygonCollider2D.enabled = false;
    }

    public void PolygonColliderTurnOn()
    {
        _polygonCollider2D.enabled = true;
    }

    private void DetectDeath()
    {
        if (_currentHealth <= 0)
        {
            //отключаем физику и ИИ
            _boxCollider2D.enabled = false;
            _polygonCollider2D.enabled = false;

            _enemyAI.SetDeathState();

            OnDeath?.Invoke(this, EventArgs.Empty);

            Destroy(gameObject, 2f);
        }
    }
}