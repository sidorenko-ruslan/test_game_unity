using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController
{
    private MenuModel model;
    private MenuView view;
    public MenuController(MenuModel model, MenuView view)
    {
        this.model = model;
        this.view = view;

        view.OnPlayClicked += PlayGame;
        view.OnSettingsClicked += ToggleSettings;
        view.OnExitClicked += ExitGame;

        view.ShowSettings(model.IsSettingsOpen);
    }

    private void PlayGame()
    {
        SceneManager.LoadSceneAsync("Game");
    }

    private void ToggleSettings()
    {
        if (model.IsSettingsOpen)
            model.CloseSettings();
        else
            model.OpenSettings();

        view.ShowSettings(model.IsSettingsOpen);

    }

    private void ExitGame()
    {
        Application.Quit();
    }
}