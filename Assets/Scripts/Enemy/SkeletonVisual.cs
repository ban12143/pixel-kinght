using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class SkeletonVisual : MonoBehaviour
{
    // Хэши для оптимизации работы с Аниматором
    private static readonly int Die = Animator.StringToHash("IsDie");
    private static readonly int TakeHit = Animator.StringToHash("TakeHit");
    private static readonly int Running = Animator.StringToHash("IsRunning");
    private static readonly int SpeedMultiplier = Animator.StringToHash("ChasingSpeedMultiplier");
    private static readonly int Attack1 = Animator.StringToHash("Attack");

    [SerializeField] private EnemyAI enemyAI;
    [SerializeField] private EnemyEntity enemyEntity;
    [SerializeField] private GameObject enemyShadow;

    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        // Подписываемся на события нового ИИ и сущности врага
        if (enemyAI != null) enemyAI.OnEnemyAttack += _enemyAI_OnEnemyAttack;
        if (enemyEntity != null)
        {
            enemyEntity.OnTakeHit += _enemyEntity_OnTakeHit;
            enemyEntity.OnDeath += _enemyEntity_OnDeath;
        }
    }

    private void Update()
    {
        if (enemyAI == null || _animator == null) return;

        _animator.SetBool(Running, enemyAI.IsRunning);
        _animator.SetFloat(SpeedMultiplier, enemyAI.GetRoamingAnimationSpeed());
    }

    private void _enemyEntity_OnDeath(object sender, System.EventArgs e)
    {
        _animator.SetBool(Die, true);
        _spriteRenderer.sortingOrder = -1;
        if (enemyShadow != null) enemyShadow.SetActive(false);
    }

    private void _enemyEntity_OnTakeHit(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(TakeHit);
    }

    private void _enemyAI_OnEnemyAttack(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(Attack1);
    }

    public void TriggerAttackAnimationTurnOff()
    {
        if (enemyEntity != null) enemyEntity.PolygonColliderTurnOff();
    }

    public void TriggerAttackAnimationTurnOn()
    {
        if (enemyEntity != null) enemyEntity.PolygonColliderTurnOn();
    }

    private void OnDestroy()
    {
        // Отписываемся от событий
        if (enemyAI != null) enemyAI.OnEnemyAttack -= _enemyAI_OnEnemyAttack;
        if (enemyEntity != null)
        {
            enemyEntity.OnTakeHit -= _enemyEntity_OnTakeHit;
            enemyEntity.OnDeath -= _enemyEntity_OnDeath;
        }
    }
}