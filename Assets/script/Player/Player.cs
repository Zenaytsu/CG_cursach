using UnityEngine;

[SelectionBase]
public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }
    [SerializeField] private float run_speed = 10f;
    [SerializeField] private float walk_speed = 5f;
    private Rigidbody2D rb;
    private KnockBack _knockBack;
    private float min_speed = 0.1f;
    private bool isRunning = false;
    private bool isWalking = false;
    private Vector2 inputVector;

    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        _knockBack = GetComponent<KnockBack>();
    }

    private void Start() => GameInput.Instance.OnPlayerAttack += GameInput_OnPlayerAttack;

    private void OnDestroy() => GameInput.Instance.OnPlayerAttack -= GameInput_OnPlayerAttack;

    private void GameInput_OnPlayerAttack(object sender, System.EventArgs e) =>
        ActiveWeapon.Instance?.GetActiveWeapon()?.Attack();

    private void Update() => inputVector = GameInput.Instance.GetMovementVector();

    private void FixedUpdate()
    {
        if (_knockBack != null && _knockBack.IsGettingKnockedBack)
            return;

        HandleMovement();
    }

    private void HandleMovement()
    {
        bool sprintPressed = GameInput.Instance.IsSprinting();
        if (inputVector.magnitude > min_speed)
        {
            inputVector = inputVector.normalized;
            float currentSpeed = sprintPressed ? run_speed : walk_speed;
            rb.MovePosition(rb.position + inputVector * (currentSpeed * Time.fixedDeltaTime));
            isWalking = !sprintPressed;
            isRunning = sprintPressed;
        }
        else
        {
            isWalking = false;
            isRunning = false;
        }
    }

    public bool IsRunning() => isRunning;
    public bool IsWalking() => isWalking;

    public void ApplyKnockBack(Transform damageSource)
    {
        if (_knockBack != null)
            _knockBack.GetKnockedBack(damageSource);
    }

    public Vector3 GetPlayerScreenPosition() =>
        Camera.main != null ? Camera.main.WorldToScreenPoint(transform.position) : Vector3.zero;
}