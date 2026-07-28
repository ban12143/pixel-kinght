using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private static readonly int Die = Animator.StringToHash(IsDie);
    private static readonly int Running = Animator.StringToHash(IsRunning);
    private static readonly int Attack = Animator.StringToHash("Attack");

    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private FlashBlink _flashBlink;

    private const string IsRunning = "IsRunning";
    private const string IsDie = "IsDie";


    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _flashBlink = GetComponent<FlashBlink>();
    }

    private void Start()
    {
        Player.Instance.OnPlayerDeath += Player_OnPlayerDeath;
        Player.Instance.OnPlayerAttack += Player_OnPlayerAttack;
    }

    private void Player_OnPlayerDeath(object sender, System.EventArgs e)
    {
        _animator.SetBool(Die, true);
        _flashBlink.StopBlinking();
    }

    private void Player_OnPlayerAttack(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(Attack);
    }

    private void Update()
    {
        _animator.SetBool(Running, Player.Instance.IsRunning());

        if (Player.Instance.IsAlive())
            AdjustPlayerFacingDirection();
    }

    private void AdjustPlayerFacingDirection()
    {
        Vector3 mousePos = GameInput.Instance.GetMousePosition();
        Vector3 playerPosition = Player.Instance.GetPlayerScreenPosition();

        _spriteRenderer.flipX = mousePos.x < playerPosition.x;
    }

    private void OnDestroy()
    {
        if (Player.Instance != null)
        {
            Player.Instance.OnPlayerDeath -= Player_OnPlayerDeath;
            Player.Instance.OnPlayerAttack -= Player_OnPlayerAttack;
        }
    }

    public void TriggerStartAttack()
    {
        if (Player.Instance != null)
        {
            Player.Instance.StartDamageWindow();
        }
    }

    public void TriggerStopAttack()
    {
        if (Player.Instance != null)
        {
            Player.Instance.EndDamageWindow();
        }
    }
}