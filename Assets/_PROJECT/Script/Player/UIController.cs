using UnityEngine.SceneManagement;
using UnityEngine;

public class UIController : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;

    private MainController _mainController;

    public void INIT(MainController main)
    {
        _mainController = main;
    }

    public void MainPanelToggle(bool state)
    {
        mainPanel.SetActive(state);
    }
    
    public void Reset()
    {
        SceneManager.LoadScene(0);
    }
}
