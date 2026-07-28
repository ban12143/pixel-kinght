using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireTrap : MonoBehaviour
{
    [Header("Настройки времени (в секундах)")]
    [SerializeField] private float minIdleTime = 2f;
    [SerializeField] private float maxIdleTime = 5f;

    [Header("Боевые параметры")]
    [SerializeField] private int trapDamage = 1;
    [SerializeField] private float burningDuration = 3f;
    [SerializeField] private int burningDamagePerSecond = 1;

    [Header("Ссылки на компоненты")]
    [SerializeField] private Collider2D damageCollider;

    private Animator _animator;
    private static readonly int FireTrigger = Animator.StringToHash("ActivateFire");

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        if (damageCollider != null) damageCollider.enabled = false;
    }

    private void Start()
    {
        StartCoroutine(TrapRoutine());
    }

    private IEnumerator TrapRoutine()
    {
        while (true)
        {
            float randomWait = Random.Range(minIdleTime, maxIdleTime);
            yield return new WaitForSeconds(randomWait);

            if (_animator != null)
            {
                _animator.SetTrigger(FireTrigger);
            }
        }
    }

    public void StartDamage()
    {
        if (damageCollider != null)
            damageCollider.enabled = true;
    }
    public void EndDamage()
    {
        if (damageCollider != null)
            damageCollider.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player))
        {
            player.TakeDamage(transform, trapDamage);

            if (player.gameObject.TryGetComponent(out PlayerBurningEffect burning))
            {
                burning.StartBurning(burningDuration, burningDamagePerSecond);
            }
            else
            {
                var newBurning = player.gameObject.AddComponent<PlayerBurningEffect>();
                newBurning.StartBurning(burningDuration, burningDamagePerSecond);
            }
        }
    }
}