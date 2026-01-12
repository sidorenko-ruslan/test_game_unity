using UnityEngine;

public class PlayerView : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;

    public Vector3 Position => transform.position;

    public event System.Action<bool> OnGrounded;

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision Entered");
        if (collision.gameObject.CompareTag("Ground"))
        {
            OnGrounded?.Invoke(true);
        }
    }

    public void ApplyMovement(Vector3 velocity)
    {
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
    }

    public void Jump(float force)
    {
        Debug.Log("Jump pressed");
        rb.AddForce(Vector3.up * force, ForceMode.Impulse);
    }

    public void SetPosition(Vector3 position)
    {
        transform.position = position;
    }
}