using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoadingView : MonoBehaviour
{
    [SerializeField] private Slider progressBar;
    [SerializeField] private TMP_Text progressText;

    public void UpdateProgress(float value)
    {
        progressBar.value = value;
        progressText.text = $"{Mathf.RoundToInt(value * 100)}%";
    }

    public void Show() => gameObject.SetActive(true);
    public void Hide() => gameObject.SetActive(false);
}
