using UnityEngine;
using UnityEngine.InputSystem;

public enum GroundingState
{
    Grounded,
    Ascending,
    Descending,
    AtApex,
}

public class PlayerControlStates : MonoBehaviour
{
    // References
    [SerializeField] private PlayerControlStats PlayerControlStats;

    // Player Inputs
    public Vector2 _horizontalMoveInput;

    public bool _jumpIsHeld;

    public float _jumpBufferTimer;

    public GroundingState GroundingState;

    public bool _isBouncing;

    private void Awake()
    {
        _horizontalMoveInput = Vector2.zero;
        _jumpBufferTimer = 0;
    }

    // Input Events
    public void RegisterHorizontalMoveInput(InputAction.CallbackContext ctx)
    {
        _horizontalMoveInput = ctx.ReadValue<Vector2>();
    }
    public void RegisterJumpInput(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            _jumpBufferTimer = PlayerControlStats.JumpBufferTime;
            _jumpIsHeld = true;
        } else if (ctx.canceled)
        {
            _jumpIsHeld = false;
        }
    }
}
