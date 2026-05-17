using UnityEngine;
using System.Collections;

public class TrophyManager : MonoBehaviour
{
    public static TrophyManager Instance;

    [Header("3D Модели трофеев в груди (те же объекты, что и в ChestInventoryUI)")]
    public GameObject[] chestTrophyModels;

    [Header("3D Модели трофеев над подиумом (изначально ❌ неактивны)")]
    public GameObject[] podiumTrophies;

   

    [Header("Финальная панель (Canvas)")]
    public GameObject victoryCanvas; //  Сюда перетащишь Canvas с дверями
    private bool doorsOpened = false; // Защита от повторного срабатывания

    [Header("Анимация подиума")]
    public float lowerDuration = 1.5f;
    public float lowerDistance = 0.6f;

    private bool[] isCollected = new bool[4];
    private bool[] isPlaced = new bool[4];

    void Awake() { Instance = this; }

    public void CollectTrophy(int index)
    {
        if (index < 0 || index >= 4) return;
        isCollected[index] = true;
        Debug.Log($"[Manager]  Трофей {index + 1} получен");
    }

    public void PlaceTrophy(int index)
    {
        if (index < 0 || index >= 4) return;
        if (!isCollected[index] || isPlaced[index])
        {
            Debug.Log($"[Manager] ⚠️ Трофей {index + 1} не получен или уже установлен");
            return;
        }

        isCollected[index] = false;
        isPlaced[index] = true;

        // 🔥 СКРЫВАЕМ модель из груди
        if (chestTrophyModels != null && index < chestTrophyModels.Length)
            chestTrophyModels[index].SetActive(false);

        // 🔥 ПОКАЗЫВАЕМ и опускаем модель на подиуме
        if (podiumTrophies != null && index < podiumTrophies.Length)
        {
            podiumTrophies[index].SetActive(true);
            StartCoroutine(LowerTrophy(podiumTrophies[index].transform));
        }

        CheckWin();
    }

    IEnumerator LowerTrophy(Transform trophy)
    {
        Vector3 start = trophy.position;
        Vector3 end = start + Vector3.down * lowerDistance;
        float t = 0;
        while (t < lowerDuration)
        {
            trophy.position = Vector3.Lerp(start, end, t / lowerDuration);
            t += Time.deltaTime;
            yield return null;
        }
        trophy.position = end;
    }

    void CheckWin()
    {
        if (doorsOpened) return; // Если уже открывали — выходим

        bool allPlaced = true;
        foreach (bool p in isPlaced) if (!p) { allPlaced = false; break; }

        if (allPlaced && victoryCanvas != null)
        {
            doorsOpened = true;
            Debug.Log("[Manager] 🏆 Все трофеи на месте! Активируем панель победы...");

            // 🔥 Просто включаем Canvas. Твоя логика на нём сама откроет двери.
            victoryCanvas.SetActive(true);
        }
    }

    
}