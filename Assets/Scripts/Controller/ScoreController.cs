using UnityEngine;

public class ScoreController
{
    private ScoreModel model;
    private ScoreView view;

    public ScoreController(ScoreModel model, ScoreView view)
    {
        this.model = model;
        this.view = view;
        view.UpdateScore(model.Score);
    }

    public void AddScore(int amount)
    {
        model.Add(amount);
        view.UpdateScore(model.Score);
    }
}
