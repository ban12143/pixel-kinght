using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;

public class SaveSlotManager : MonoBehaviour
{
    [Header("Кнопки слотов")]
    [SerializeField] private Button slot1Button;
    [SerializeField] private Button slot2Button;
    [SerializeField] private Button slot3Button;

    public static int SelectedSlot { get; private set; } = 1;

    private void Start()
    {
        // Привязываем функции к кнопкам
        if (slot1Button != null) slot1Button.onClick.AddListener(() => SelectSlotAndStart(1));
        if (slot2Button != null) slot2Button.onClick.AddListener(() => SelectSlotAndStart(2));
        if (slot3Button != null) slot3Button.onClick.AddListener(() => SelectSlotAndStart(3));

        UpdateSlotVisuals();
    }

    private void SelectSlotAndStart(int slotIndex)
    {
        SelectedSlot = slotIndex;
        Debug.Log($"Выбран слот №{slotIndex}. Загрузка игры...");

        SceneManager.LoadScene(1);
    }

    private void UpdateSlotVisuals()
    {

    }
}