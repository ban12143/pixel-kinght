using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Панели меню (для переключения)")]
    [SerializeField] private GameObject mainScreenPanel;
    [SerializeField] private GameObject optionsScreenPanel;

    private void Start()
    {
        ShowMainScreen();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void OpenOptions()
    {
        if (mainScreenPanel != null) mainScreenPanel.SetActive(false);
        if (optionsScreenPanel != null) optionsScreenPanel.SetActive(true);
    }

    public void ShowMainScreen()
    {
        if (mainScreenPanel != null) mainScreenPanel.SetActive(true);
        if (optionsScreenPanel != null) optionsScreenPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Выход из игры...");
        Application.Quit();
    }
}