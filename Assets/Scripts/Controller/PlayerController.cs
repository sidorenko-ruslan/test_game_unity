using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController
{
    private PlayerModel model;
    private PlayerView view;
    private PlayerInputActions input;

    public PlayerController(PlayerModel model, PlayerView view)
    {
        this.model = model;
        this.view = view;

        input = new PlayerInputActions();
        input.Player.Enable();

        view.OnGrounded += grounded => model.IsGrounded = grounded;
    }

    public void Tick(float deltaTime)
    {
        Vector2 moveInput = input.Player.Move.ReadValue<Vector2>();
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);

        model.Move(move, deltaTime);
        view.ApplyMovement(move * model.Speed);

        Debug.Log("grounded: " + model.IsGrounded);

        if (input.Player.Jump.WasPressedThisFrame() && model.IsGrounded)
        {
            Debug.Log("Jump pressed, grounded: " + model.IsGrounded);
            view.Jump(model.JumpForce);
            model.IsGrounded = false;
        }
    }
}