
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    [SerializeField] private float walkingSpeed = 2.5f;
    [SerializeField] private float runningSpeed = 5f;

    private Rigidbody2D rb;
    private float minMovingSpeed = 0.1f;
    private bool isMoving;
    private bool isRunning;

    private Vector2 lastMoveDirection = Vector2.down;

    public Vector2 LastMoveDirection => lastMoveDirection;

    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector2 inputVector = GameInput.Instance.GetMovementVector();

        isMoving = inputVector.sqrMagnitude > minMovingSpeed * minMovingSpeed;
        isRunning = isMoving && GameInput.Instance.IsRunPressed();

        if (isMoving)
        {
            if (Mathf.Abs(inputVector.x) > Mathf.Abs(inputVector.y))
                lastMoveDirection = new Vector2(Mathf.Sign(inputVector.x), 0f);
            else
                lastMoveDirection = new Vector2(0f, Mathf.Sign(inputVector.y));
        }

        inputVector = Vector2.ClampMagnitude(inputVector, 1f);

        float currentSpeed = isRunning ? runningSpeed : walkingSpeed;

        rb.MovePosition(rb.position + inputVector * Time.fixedDeltaTime * currentSpeed);
    }

    public bool IsMoving()
    {
        return isMoving;
    }

    public bool IsRunning()
    {
        return isRunning;
    }
}
