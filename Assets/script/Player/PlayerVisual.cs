using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private PlayerEntity playerEntity;

    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private const string IS_RUNNING = "IsRunning";
    private const string IS_WALKING = "IsWalking";
    private const string IS_DIE = "IsDie";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (playerEntity != null)
        {
            playerEntity.OnPlayerDeath += PlayerEntity_OnPlayerDeath;
            playerEntity.OnFlashBlink += PlayerEntity_OnFlashBlink;
        }
    }

    private void PlayerEntity_OnPlayerDeath(object sender, System.EventArgs e)
    {
        _animator.SetBool(IS_DIE, true);
    }

    private void PlayerEntity_OnFlashBlink(object sender, System.EventArgs e)
    {
    }

    private void Update()
    {
        if (playerEntity != null && playerEntity.IsAlive())
        {
            _animator.SetBool(IS_RUNNING, Player.Instance.IsRunning());
            _animator.SetBool(IS_WALKING, Player.Instance.IsWalking());
            AdjustPlayerFacingDirection();
        }
    }

    private void AdjustPlayerFacingDirection()
    {
        Vector3 mousePos = GameInput.Instance.GetMousePosition();
        Vector3 playerPosition = Player.Instance.GetPlayerScreenPosition();
        _spriteRenderer.flipX = mousePos.x < playerPosition.x;
    }

    private void OnDestroy()
    {
        if (playerEntity != null)
        {
            playerEntity.OnPlayerDeath -= PlayerEntity_OnPlayerDeath;
            playerEntity.OnFlashBlink -= PlayerEntity_OnFlashBlink;
        }
    }
}