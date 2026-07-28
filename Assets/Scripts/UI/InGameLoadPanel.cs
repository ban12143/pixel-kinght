using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;

public class InGameLoadPanel : MonoBehaviour
{
    [Header("Список из 5 кнопок загрузки на игровой сцене")]
    [SerializeField] private List<Button> loadButtons = new List<Button>();

    private void OnEnable()
    {
        RefreshLoadSlots();
    }

    public void RefreshLoadSlots()
    {
        List<SlotInfo> activeSaves = SaveSystem.GetAllSavesSorted();

        for (int i = 0; i < loadButtons.Count; i++)
        {
            Button currentButton = loadButtons[i];

            if (currentButton == null) continue;

            TextMeshProUGUI buttonText = currentButton.GetComponentInChildren<TextMeshProUGUI>();

            if (i < activeSaves.Count)
            {
                SlotInfo info = activeSaves[i];
                string typeText = info.saveData.isAutoSave ? "[АВТО]" : "[РУЧНОЕ]";

                if (buttonText != null)
                {
                    buttonText.text = $"{typeText} Сейв от {info.saveData.saveDate} (Уровень {info.saveData.currentLevelIndex})";
                }

                currentButton.onClick.RemoveAllListeners();
                currentButton.onClick.AddListener(() => LoadSlotFromGame(info.slotIndex));
                currentButton.interactable = true;
            }
            else
            {
                if (buttonText != null) buttonText.text = "--- ПУСТО ---";
                currentButton.interactable = false;
            }
        }
    }

    private void LoadSlotFromGame(int slotIndex)
    {
        SaveData loadedData = SaveSystem.LoadGame(slotIndex);
        if (loadedData != null)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(loadedData.currentLevelIndex);
        }
    }
}