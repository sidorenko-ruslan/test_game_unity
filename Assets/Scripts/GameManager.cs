using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ScoreView scoreView;
    [SerializeField] private ItemInteractionController interactionController;

    void Start()
    {
        var scoreModel = new ScoreModel();
        var scoreController = new ScoreController(scoreModel, scoreView);

        interactionController.Init(scoreController);
    }
}
