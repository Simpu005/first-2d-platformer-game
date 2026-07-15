using System.Diagnostics;
using UnityEngine;
using static UnityEngine.UI.Image;
using Debug = UnityEngine.Debug;

public class PlayerControls : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerControlStates PlayerControlStates;
    [SerializeField] private PlayerControlStats PlayerControlStats;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer PlayerSpriteRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        UpdateGroundingState();
        HorizontalMove();
        HandleJump();
        ApplyGravity();
    }

    #region Horizontal Movement
    private void HorizontalMove()
    {
        float moveInputX = PlayerControlStates._horizontalMoveInput.x;
        float linearVelocityX = rb.linearVelocityX;

        float acc = GetHorizontalAcceleration();
        float dec = GetHorizontalDeceleration();
        float max_speed = PlayerControlStats.MaxHorizontalSpeed;

        if (moveInputX != 0)
        {
            // flip player sprite
            SetPlayerSpriteDirection();

            // if player is turning, move faster
            if (Mathf.Abs(linearVelocityX) > 0.1f && Mathf.Sign(linearVelocityX) != Mathf.Sign(moveInputX)) acc *= PlayerControlStats.HorizontalTurnMultiplier;

            // Accelerate till max speed
            float targetVelX = moveInputX * max_speed;
            rb.linearVelocityX = Mathf.MoveTowards(linearVelocityX, targetVelX, acc * Time.fixedDeltaTime);
        }
        else
        {
            // if player is stopped, don't deccelerate
            if (Mathf.Abs(linearVelocityX) < 0.01f)
            {
                rb.linearVelocityX = 0; // snap residual velocity to zero
                return;
            }

            // Deccelerate
            rb.linearVelocityX = Mathf.MoveTowards(linearVelocityX, 0, dec * Time.fixedDeltaTime);
        }
    }
    private void SetPlayerSpriteDirection()
    {
        PlayerSpriteRenderer.flipX = PlayerControlStates._horizontalMoveInput.x < 0;
    }
    #endregion

    #region Vertical Movement
    private void HandleJump()
    {
        // clamp value to 0 to avoid -ve values
        PlayerControlStates._jumpBufferTimer = Mathf.Max(PlayerControlStates._jumpBufferTimer - Time.fixedDeltaTime, 0);

        if (PlayerControlStates.GroundingState == GroundingState.Grounded && PlayerControlStates._jumpBufferTimer > 0)
        {
            PerformJump(PlayerControlStats.JumpHeight, PlayerControlStats.ApexTime);
            PlayerControlStates._jumpBufferTimer = 0;
        }
    }

    public void PerformJump(float jHeight, float apTime)
    {
        float jumpHeight = jHeight;
        float apexTime = apTime;
        float jumpVelocity = (2 * jumpHeight) / apexTime;

        rb.linearVelocityY = jumpVelocity;

        PlayerControlStates.GroundingState = GroundingState.Ascending;
    }

    public void PerformBounce()
    {
        rb.linearVelocityY = PlayerControlStats.BounceVelocity;
        PlayerControlStates._isBouncing = true;
    }

    private void ApplyGravity()
    {
        if(PlayerControlStates.GroundingState == GroundingState.Grounded && rb.linearVelocityY <= 0)
        {
            rb.linearVelocityY = -1f;
            return;
        }
        // terminal velocity is -ve
        if (rb.linearVelocityY <= PlayerControlStats.TerminalVelocity)
        {
            rb.linearVelocityY = PlayerControlStats.TerminalVelocity;
            return;
        }
        rb.linearVelocityY -= GetGravity() * Time.fixedDeltaTime;
    }
    #endregion

    #region Utility Functions
    private void UpdateGroundingState()
    {
        /* 
        if (PlayerControlStates.GroundingState == GroundingState.Grounded)
            return;

        float linearVelocityY = rb.linearVelocityY;

        if (linearVelocityY > 0.1f)
            PlayerControlStates.GroundingState = GroundingState.Ascending;

        else if (linearVelocityY < -0.1f)
            PlayerControlStates.GroundingState = GroundingState.Descending;

        else
            PlayerControlStates.GroundingState = GroundingState.AtApex;
        */
        Debug.DrawRay(transform.position, Vector2.down * PlayerControlStats.GroundRaycastDist, Color.green);

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, PlayerControlStats.GroundRaycastDist, LayerMask.GetMask("Ground"));
        if (hit && rb.linearVelocityY <= 0)
        {
            PlayerControlStates.GroundingState = GroundingState.Grounded;
        } else if(rb.linearVelocityY <= 0 && rb.linearVelocityY != -1)
        {
            PlayerControlStates.GroundingState = GroundingState.Descending;
            PlayerControlStates._isBouncing = false;
        } else
        {
            PlayerControlStates.GroundingState = GroundingState.Ascending;
        }
    }
    private float GetGravity()
    {
        float jumpHeight = PlayerControlStats.JumpHeight;
        float apexTime = PlayerControlStats.ApexTime;
        float gravity = (2 * jumpHeight) / (apexTime * apexTime);

        if(PlayerControlStates.GroundingState == GroundingState.Descending) return gravity*PlayerControlStats.DecendingGravityMultiplier;
        if (PlayerControlStates.GroundingState == GroundingState.AtApex) return gravity * PlayerControlStats.ApexGravityMultiplier;
        if (PlayerControlStates._isBouncing) return gravity * PlayerControlStats.BounceGravityMultiplier;

        // Jump cut, we use velocity check for instant and state independent reaction
        if (!PlayerControlStates._jumpIsHeld && rb.linearVelocityY > 0) return gravity * PlayerControlStats.JumpCutMultiplier;

        return gravity;
    }
    private float GetHorizontalAcceleration()
    {
        float acc = 0;
        switch (PlayerControlStates.GroundingState)
        {
            case GroundingState.Grounded:
                acc = PlayerControlStats.HorizontalAccelerationGrounded;
                break;
            case GroundingState.Ascending:
                acc = PlayerControlStats.HorizontalAccelerationAscending;
                break;
            case GroundingState.Descending:
                acc = PlayerControlStats.HorizontalAccelerationDescending;
                break;
            case GroundingState.AtApex:
                acc = PlayerControlStats.HorizontalAccelerationAtApex;
                break;
        }
        return acc;
    }
    private float GetHorizontalDeceleration()
    {
        float dec = 0;
        switch (PlayerControlStates.GroundingState)
        {
            case GroundingState.Grounded:
                dec = PlayerControlStats.HorizontalDecelerationGrounded;
                break;
            case GroundingState.Ascending:
                dec = PlayerControlStats.HorizontalDecelerationAscending;
                break;
            case GroundingState.Descending:
                dec = PlayerControlStats.HorizontalDecelerationDescending;
                break;
            case GroundingState.AtApex:
                dec = PlayerControlStats.HorizontalDecelerationAtApex;
                break;
        }
        return dec;
    }
    #endregion
}
