using UnityEngine;
using UnityEngine.InputSystem;

public class ItemInteractionController : MonoBehaviour
{
    [SerializeField] private CollectItemInfoView collectItemInfoView;
    [SerializeField] private float interactionRadius = 2f;

    private CollectableItem current;
    private ScoreController scoreController;
    private PlayerInputActions input;

    public void Init(ScoreController scoreController)
    {
        this.scoreController = scoreController;

        input = new PlayerInputActions();
        input.Player.Enable();
    }

    void Update()
    {
        FindItem();

        if (current != null && input.Player.Interact.WasPressedThisFrame())
        {
            scoreController.AddScore(current.ScoreValue);
            current.Collect();
            collectItemInfoView.Hide();
            current = null;
        }
    }

    void FindItem()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            interactionRadius
        );

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out CollectableItem item))
            {
                current = item;
                collectItemInfoView.Show();
                return;
            }
        }

        current = null;
        collectItemInfoView.Hide();
    }
}
