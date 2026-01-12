using UnityEngine;

public class CollectableItem : MonoBehaviour
{
    [SerializeField] private int scoreValue = 10;

    public int ScoreValue => scoreValue;

    public void Collect()
    {
        Destroy(gameObject);
    }
}
