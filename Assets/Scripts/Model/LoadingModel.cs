using UnityEngine;
public class LoadingModel
{
    public float Progress { get; private set; }

    public void SetProgress(float value)
    {
        Progress = value;
    }
}
