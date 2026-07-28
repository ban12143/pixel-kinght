using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

public static class SaveSystem
{
    private const int MAX_SLOTS = 5;
    private static string BasePath => Application.persistentDataPath;

    // Метод СОХРАНЕНИЯ (Сам находит куда записать или перезаписать самый старый сейв)
    public static void SaveNewGame(SaveData data, bool isAutoSave)
    {
        data.saveDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        data.isAutoSave = isAutoSave;

        // Находим индекс слота для перезаписи (по времени самого старого или пустой)
        int slotToSave = GetNextSlotToSave();

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(GetSlotPath(slotToSave), json);

        Debug.Log($"[SaveSystem] Игра сохранена в слот {slotToSave}. Автосейв: {isAutoSave}");
    }

    // Метод ЗАГРУЗКИ конкретного файла
    public static SaveData LoadGame(int slotIndex)
    {
        string path = GetSlotPath(slotIndex);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<SaveData>(json);
        }
        return null;
    }

    // Получить список всех существующих сохранений, отсортированных от НОВЫХ к СТАРЫМ
    public static List<SlotInfo> GetAllSavesSorted()
    {
        List<SlotInfo> sortedSlots = new List<SlotInfo>();

        for (int i = 1; i <= MAX_SLOTS; i++)
        {
            string path = GetSlotPath(i);
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                SaveData data = JsonUtility.FromJson<SaveData>(json);

                DateTime time = DateTime.TryParse(data.saveDate, out DateTime parsedTime) ? parsedTime : DateTime.MinValue;

                sortedSlots.Add(new SlotInfo { slotIndex = i, saveData = data, rawTime = time });
            }
        }

        // Сортируем: сначала самые свежие по дате
        sortedSlots.Sort((a, b) => b.rawTime.CompareTo(a.rawTime));
        return sortedSlots;
    }

    private static int GetNextSlotToSave()
    {
        // 1. Ищем сначала просто пустой слот
        for (int i = 1; i <= MAX_SLOTS; i++)
        {
            if (!File.Exists(GetSlotPath(i))) return i;
        }

        // 2. Если все заняты, находим тот, у которого дата изменения самая древняя
        int oldestSlot = 1;
        DateTime oldestTime = DateTime.MaxValue;

        for (int i = 1; i <= MAX_SLOTS; i++)
        {
            string json = File.ReadAllText(GetSlotPath(i));
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (DateTime.TryParse(data.saveDate, out DateTime parsedTime))
            {
                if (parsedTime < oldestTime)
                {
                    oldestTime = parsedTime;
                    oldestSlot = i;
                }
            }
        }
        return oldestSlot;
    }

    private static string GetSlotPath(int slotIndex) => Path.Combine(BasePath, $"save_file_{slotIndex}.json");
}

// Вспомогательные структуры
public class SlotInfo
{
    public int slotIndex;
    public SaveData saveData;
    public DateTime rawTime;
}

