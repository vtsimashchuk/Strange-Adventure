
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private Animator animator;

    private const string IS_MOVING = "IsMoving";
    private const string IS_RUNNING = "IsRunning";
    private const string MOVE_X = "MoveX";
    private const string MOVE_Y = "MoveY";

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        animator.SetBool(IS_MOVING, Player.Instance.IsMoving());
        animator.SetBool(IS_RUNNING, Player.Instance.IsRunning());

        Vector2 direction = Player.Instance.LastMoveDirection;

        animator.SetFloat(MOVE_X, direction.x);
        animator.SetFloat(MOVE_Y, direction.y);
    }
}
