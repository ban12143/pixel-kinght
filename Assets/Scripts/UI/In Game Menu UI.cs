using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class InGameMenuUI : MonoBehaviour
{
    public static InGameMenuUI Instance { get; private set; }

    [Header("Главная Панель Паузы")]
    [SerializeField] private GameObject pausePanel;

    [Header("Подпанели")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject quitConfirmationPanel;
    [SerializeField] private GameObject loadSavesPanel;

    [Header("Шкалы Игрока (UI Filled Images)")]
    [SerializeField] private Image healthBarImage;
    [SerializeField] private Image staminaBarImage;

    [Header("Interaction UI (Bottom of the Screen)")]
    [SerializeField] private GameObject interactionPanel;         // Панель подсказки внизу экрана
    [SerializeField] private TMPro.TextMeshProUGUI interactionText; // Текст подсказки
    [SerializeField] private Image interactionProgressBar;          // Картинка шкалы зажатия (должна быть Image Type: Filled)

    [Header("Key Counter UI")]
    [SerializeField] private TMPro.TextMeshProUGUI keysCountText;   // Текст количества ключей (например, "x0")

    private bool _isPaused = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (quitConfirmationPanel != null) quitConfirmationPanel.SetActive(false);
        if (loadSavesPanel != null) loadSavesPanel.SetActive(false);

        // Скрываем подсказки на старте
        if (interactionPanel != null) interactionPanel.SetActive(false);
        if (interactionProgressBar != null) interactionProgressBar.fillAmount = 0f;

        // Подписываемся на изменение количества ключей у игрока
        if (Player.Instance != null)
        {
            Player.Instance.OnKeysAmountChanged += Player_OnKeysAmountChanged;
            UpdateKeysUI();
        }
    }

    private void Update()
    {
        // Обновляем заполнение полосок (fillAmount) каждый кадр
        if (Player.Instance != null)
        {
            if (healthBarImage != null)
                healthBarImage.fillAmount = Player.Instance.GetHealthNormalized();

            if (staminaBarImage != null)
                staminaBarImage.fillAmount = Player.Instance.GetStaminaNormalized();
        }

        // Кнопка Escape для Паузы
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        _isPaused = !_isPaused;
        if (_isPaused)
        {
            Time.timeScale = 0f;
            if (pausePanel != null) pausePanel.SetActive(true);
        }
        else
        {
            Time.timeScale = 1f;
            if (pausePanel != null) pausePanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (quitConfirmationPanel != null) quitConfirmationPanel.SetActive(false);
            if (loadSavesPanel != null) loadSavesPanel.SetActive(false);
        }
    }

    // --- УПРАВЛЕНИЕ ПОДСКАЗКАМИ ВЗАИМОДЕЙСТВИЯ (Решает ошибки компиляции!) ---

    public void ShowInteractionPrompt(string text)
    {
        if (interactionPanel != null) interactionPanel.SetActive(true);
        if (interactionText != null) interactionText.text = text;
    }

    public void HideInteractionPrompt()
    {
        if (interactionPanel != null) interactionPanel.SetActive(false);
        UpdateInteractionProgress(0f);
    }

    public void UpdateInteractionProgress(float fillValue)
    {
        if (interactionProgressBar != null)
        {
            interactionProgressBar.fillAmount = fillValue;
        }
    }

    private void Player_OnKeysAmountChanged(object sender, EventArgs e)
    {
        UpdateKeysUI();
    }

    private void UpdateKeysUI()
    {
        if (keysCountText != null && Player.Instance != null)
        {
            keysCountText.text = "x" + Player.Instance.GetKeysCount();
        }
    }

    // --- КНОПКИ МЕНЮ ---

    public void ActionSaveGame()
    {
        SaveData data = new SaveData
        {
            playerHealth = 10,
            currentLevelIndex = SceneManager.GetActiveScene().buildIndex
        };

        SaveSystem.SaveNewGame(data, isAutoSave: false);
        Debug.Log("Game saved manually!");
    }

    public void ActionOpenLoadMenu()
    {
        if (loadSavesPanel != null) loadSavesPanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void ActionOpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void ActionOpenQuitConfirmation()
    {
        if (quitConfirmationPanel != null) quitConfirmationPanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void QuitToDesktop()
    {
        Application.Quit();
    }

    public void BackToPauseMenu()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (quitConfirmationPanel != null) quitConfirmationPanel.SetActive(false);
        if (loadSavesPanel != null) loadSavesPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    private void OnDestroy()
    {
        if (Player.Instance != null)
        {
            Player.Instance.OnKeysAmountChanged -= Player_OnKeysAmountChanged;
        }
    }
}