using UnityEngine;

public class MenuBootstrap : MonoBehaviour
{
    [SerializeField] private MenuView menuView;

    private MenuController controller;

    void Start()
    {
        var model = new MenuModel();
        controller = new MenuController(model, menuView);
    }
}
