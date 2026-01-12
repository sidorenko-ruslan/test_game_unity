using UnityEngine;

public class PlayerModel
{
    public Vector3 Position { get; private set; }
    public float Speed { get; } = 5f;
    public float JumpForce { get; } = 5f;
    public bool IsGrounded { get; set; } = true;

    private Vector2 mapLimits = new Vector2(10f, 10f);

    public void Move(Vector3 direction, float deltaTime)
    {
        Vector3 horizontalMove = new Vector3(
            direction.x * Speed * deltaTime,
            0,
            direction.z * Speed * deltaTime
        );

        Position += horizontalMove;

        Position = new Vector3(
            Mathf.Clamp(Position.x, -mapLimits.x, mapLimits.x),
            Position.y,
            Mathf.Clamp(Position.z, -mapLimits.y, mapLimits.y)
        );
    }

    public void SetPosition(Vector3 position)
    {
        Position = position;
    }
}
