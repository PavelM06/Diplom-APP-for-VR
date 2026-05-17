using UnityEngine;
using TMPro;

public class AchievementUI : MonoBehaviour
{
    [Header("Список текстов достижений (5 штук)")]
    [Tooltip("Важно: порядок в массиве должен соответствовать: Room1, Room2, Room3, Room4, Final")]
    public GameObject[] achievementTexts;

    void Start()
    {
        // Гарантируем, что все достижения скрыты при запуске
        if (achievementTexts != null)
        {
            foreach (var text in achievementTexts)
            {
                text.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Активирует нужную надпись.
    /// Индекс: 0 = Достижение 1, 1 = Достижение 2 ... 4 = Достижение 5 (Финал)
    /// </summary>
    public void UnlockAchievement(int index)
    {
        if (index >= 0 && index < achievementTexts.Length)
        {
            achievementTexts[index].SetActive(true);
            Debug.Log($"[Achievement] ✅ Разблокировано: {achievementTexts[index].name}");
        }
    }
}