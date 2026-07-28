using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelLoader : MonoBehaviour
{
    [Header("UI Elements (Loading)")]
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private Slider progressBar;

    public void LoadLevelAsync(int sceneIndex)
    {
        TriggerAutoSave(sceneIndex);

        StartCoroutine(LoadAsynchronously(sceneIndex));
    }

    private void TriggerAutoSave(int nextSceneIndex)
    {
        int health = 10;
        if (Player.Instance != null)
        {
            health = 10;
        }

        SaveData autoSaveData = new SaveData
        {
            playerHealth = health,
            currentLevelIndex = nextSceneIndex
        };

        SaveSystem.SaveNewGame(autoSaveData, isAutoSave: true);
        Debug.Log($"[Система] Автосохранение успешно создано для уровня {nextSceneIndex}!");
    }

    private IEnumerator LoadAsynchronously(int sceneIndex)
    {
        if (loadingScreen != null) loadingScreen.SetActive(true);
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            if (progressBar != null) progressBar.value = progress;
            yield return null;
        }
    }
}