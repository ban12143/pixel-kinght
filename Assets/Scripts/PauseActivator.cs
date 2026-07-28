using UnityEngine;

public class PauseActivator : MonoBehaviour
{
    [Header("Перетащи сюда объект PausePanel")]
    [SerializeField] private GameObject pausePanel;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausePanel != null)
            {
                InGameMenuUI menuUI = pausePanel.GetComponent<InGameMenuUI>();

                if (menuUI != null)
                {
                    menuUI.TogglePause();
                }
                else
                {
                    pausePanel.SetActive(!pausePanel.activeSelf);
                    Time.timeScale = pausePanel.activeSelf ? 0f : 1f;
                }
            }
        }
    }
}