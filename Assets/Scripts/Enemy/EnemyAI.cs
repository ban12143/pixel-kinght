using UnityEngine;
using UnityEngine.AI;
using System;

public class EnemyAI : MonoBehaviour
{
    private enum State
    {
        Idle,
        Roaming,
        Chasing,
        Attacking,
        Returning,
        Sleeping
    }

    [Header("Оптимизация")]
    [Tooltip("Радиус, в котором враг вообще просыпается и начинает что-то делать")]
    [SerializeField] private float activationDistance = 15f;

    [Header("Патрулирование (Roaming)")]
    [SerializeField] private float roamingDistanceMax = 7f;
    [SerializeField] private float roamingDistanceMin = 3f;
    [SerializeField] private float roamingTimerMax = 2f;

    [Header("Преследование (Chasing)")]
    [SerializeField] private float chasingDistance = 5f;
    [SerializeField] private float chasingSpeedMultiplier = 1.5f;
    [Tooltip("Если игрок убежит дальше этого расстояния, враг пойдет домой")]
    [SerializeField] private float loseTargetDistance = 10f;

    [Header("Атака (Attacking)")]
    [SerializeField] private float attackingDistance = 1.5f;
    [SerializeField] private float attackRate = 2f;

    private float _nextAttackTime = 0f;
    private NavMeshAgent _navMeshAgent;
    private Rigidbody2D _rb2d;
    private State _currentState;
    private float _roamingTimer;
    private Vector2 _roamingPosition;
    private Vector2 _startingPosition;
    private float _baseSpeed;

    public event EventHandler OnEnemyAttack;
    public bool IsRunning => _navMeshAgent.enabled && _navMeshAgent.remainingDistance > _navMeshAgent.stoppingDistance;

    private Vector3 _lastPosition;
    private float _nextCheckDirectionTime;
    private float _checkDirectionDuration = 0.1f;

    private void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _rb2d = GetComponent<Rigidbody2D>();

        _navMeshAgent.updateRotation = false;
        _navMeshAgent.updateUpAxis = false;
    }

    private void Start()
    {
        _startingPosition = transform.position;
        _baseSpeed = _navMeshAgent.speed;
        _currentState = State.Idle;
        _roamingPosition = GetRoamingPosition();
    }

    private void Update()
    {
        if (_currentState == State.Sleeping) return;

        if (!_navMeshAgent.enabled) return;

        float distanceToPlayer = Player.Instance != null ? Vector2.Distance(transform.position, Player.Instance.transform.position) : float.MaxValue;

        if (_currentState != State.Chasing && _currentState != State.Attacking && distanceToPlayer > activationDistance)
        {
            _currentState = State.Idle;
            _navMeshAgent.isStopped = true;
            return;
        }

        switch (_currentState)
        {
            case State.Idle:
                _navMeshAgent.isStopped = true;
                _roamingTimer -= Time.deltaTime;
                if (_roamingTimer <= 0f)
                {
                    _roamingPosition = GetRoamingPosition();
                    _currentState = State.Roaming;
                }
                if (distanceToPlayer <= chasingDistance)
                {
                    _currentState = State.Chasing;
                }
                break;

            case State.Roaming:
                _navMeshAgent.isStopped = false;
                ResetSpeed();


                if (_navMeshAgent.isOnNavMesh)
                {
                    _navMeshAgent.SetDestination(_roamingPosition);
                }

                if (Vector2.Distance(transform.position, _roamingPosition) < 1f || !_navMeshAgent.hasPath)
                {
                    _roamingTimer = UnityEngine.Random.Range(0.5f, roamingTimerMax);
                    _currentState = State.Idle;
                }
                if (distanceToPlayer <= chasingDistance)
                {
                    _currentState = State.Chasing;
                }
                break;

            case State.Chasing:
                _navMeshAgent.isStopped = false;
                ResetSpeed();
                _navMeshAgent.speed = _baseSpeed * chasingSpeedMultiplier;

                if (_navMeshAgent.isOnNavMesh)
                {
                    _navMeshAgent.SetDestination(Player.Instance.transform.position);
                }

                if (distanceToPlayer <= attackingDistance)
                {
                    _currentState = State.Attacking;
                }
                else if (distanceToPlayer > loseTargetDistance)
                {
                    _currentState = State.Returning;
                }
                break;

            case State.Attacking:
                _navMeshAgent.isStopped = true;
                if (Time.time >= _nextAttackTime)
                {
                    OnEnemyAttack?.Invoke(this, EventArgs.Empty);
                    _nextAttackTime = Time.time + attackRate;
                }

                if (distanceToPlayer > attackingDistance)
                {
                    _currentState = State.Chasing;
                }
                break;

            case State.Returning:
                _navMeshAgent.isStopped = false;
                ResetSpeed();

                if (_navMeshAgent.isOnNavMesh)
                {
                    _navMeshAgent.SetDestination(_startingPosition);
                }

                if (Vector2.Distance(transform.position, _startingPosition) < 1f)
                {
                    _currentState = State.Idle;
                }
                if (distanceToPlayer <= chasingDistance)
                {
                    _currentState = State.Chasing;
                }
                break;
        }

        HandleFacingDirection();
    }

    private void HandleFacingDirection()
    {
        if (Time.time >= _nextCheckDirectionTime)
        {
            if (_currentState != State.Attacking && _currentState != State.Chasing)
            {
                ChangeFacingDirection(_lastPosition, transform.position);
            }
            else if (Player.Instance != null)
            {
                ChangeFacingDirection(transform.position, Player.Instance.transform.position);
            }

            _lastPosition = transform.position;
            _nextCheckDirectionTime = Time.time + _checkDirectionDuration;
        }
    }

    private Vector2 GetRoamingPosition()
    {
        Vector2 randomDir = UnityEngine.Random.insideUnitCircle.normalized;
        return _startingPosition + randomDir * UnityEngine.Random.Range(roamingDistanceMin, roamingDistanceMax);
    }

    private void ChangeFacingDirection(Vector3 sourcePosition, Vector3 targetPosition)
    {
        if (sourcePosition.x > targetPosition.x)
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }

    private void ResetSpeed()
    {
        if (_navMeshAgent.enabled && _navMeshAgent.isOnNavMesh)
        {
            _navMeshAgent.speed = _baseSpeed;
        }
    }

    public float GetRoamingAnimationSpeed()
    {
        return _currentState == State.Chasing ? chasingSpeedMultiplier : 1f;
    }

    public void SetDeathState()
    {
        _currentState = State.Sleeping;
        if (_navMeshAgent.enabled && _navMeshAgent.isOnNavMesh)
        {
            _navMeshAgent.isStopped = true;
            _navMeshAgent.enabled = false;
        }
    }
}