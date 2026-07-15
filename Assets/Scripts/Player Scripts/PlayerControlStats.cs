using UnityEngine;

[CreateAssetMenu(menuName = "Player Controls Stats")]
public class PlayerControlStats : ScriptableObject
{
    [Header("Horizontal Movement")]
    [Range(1f, 100f)] public float MaxHorizontalSpeed = 8f;

    [Range(0.25f, 100f)] public float HorizontalAccelerationGrounded = 80f;
    [Range(0.25f, 160f)] public float HorizontalDecelerationGrounded = 100f;

    [Range(0.25f, 100f)] public float HorizontalAccelerationAscending = 50f;
    [Range(0.25f, 100f)] public float HorizontalDecelerationAscending = 35f;

    [Range(0.25f, 100f)] public float HorizontalAccelerationDescending = 60f;
    [Range(0.25f, 100f)] public float HorizontalDecelerationDescending = 40f;

    [Range(0.25f, 100f)] public float HorizontalAccelerationAtApex = 60f;
    [Range(0.25f, 100f)] public float HorizontalDecelerationAtApex = 40f;

    [Range(1f, 100f)] public float HorizontalTurnMultiplier = 3f;

    [Header("Vertical Movement")]
    [Range(0.25f, 30f)] public float JumpHeight = 4f;
    [Range(0.01f, 1f)] public float ApexTime = 0.1f;

    [Range(0.25f, 30f)] public float DecendingGravityMultiplier = 2f;
    [Range(0.25f, 30f)] public float ApexGravityMultiplier = 0.5f;
    [Range(0.25f, 30f)] public float JumpCutMultiplier = 2.5f;

    [Range(-1f, -100f)] public float TerminalVelocity = -10f;

    [Range(0f, 1f)] public float BounceGravityMultiplier = 0.4f;
    [Range(1f, 100f)] public float BounceVelocity = 15f;

    public float JumpBufferTime = 0.19f;

    public float GroundRaycastDist = 1f;
}
