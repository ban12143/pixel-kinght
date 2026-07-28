using System.Collections;
using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [Header("Time Settings (Seconds)")]
    [SerializeField] private float minIdleTime = 1.5f;
    [SerializeField] private float maxIdleTime = 4f;

    [Header("Combat Settings")]
    [SerializeField] private int trapDamage = 2;

    [Header("Components")]
    [SerializeField] private Collider2D damageCollider;

    private Animator _animator;
    private static readonly int SpikeTrigger = Animator.StringToHash("ActivateSpikes");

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
                _animator.SetTrigger(SpikeTrigger);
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
            Debug.Log($"[TRAP] Player hit by spikes for {trapDamage} damage!");
        }
    }
}