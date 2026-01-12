using UnityEngine;
using UnityEngine.UI;
using System;

public class MenuView : MonoBehaviour
{
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _exitButton;

    [SerializeField] private GameObject _settingsPanel;

    public event Action OnPlayClicked;
    public event Action OnSettingsClicked;
    public event Action OnExitClicked;

    void Awake()
    {
        _playButton.onClick.AddListener(() => OnPlayClicked?.Invoke());
        _settingsButton.onClick.AddListener(() => OnSettingsClicked?.Invoke());
        _exitButton.onClick.AddListener(() => OnExitClicked?.Invoke());
    }

    public void ShowSettings(bool show)
    {
        _settingsPanel.SetActive(show);
    }
}
