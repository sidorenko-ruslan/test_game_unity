using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerView playerView;

    private PlayerController controller;

    void Start()
    {
        var model = new PlayerModel();
        controller = new PlayerController(model, playerView);
    }

    void Update()
    {
        controller.Tick(Time.deltaTime);
    }
}
