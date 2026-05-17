using UnityEngine;

public class RoomProgressTracker : MonoBehaviour
{
    [Header("Настройки комнаты")]
    public int roomNumber; // 1, 2, 3 или 4

    [Header("Ссылки")]
    public SimpleTestController testController; // Твой скрипт теста
    public RoomTimer roomTimer; // Твой скрипт таймера
    public AchievementUI achievementUI; // UI достижений

    private float startTime;
    private bool isCompleted = false;

    void Start()
    {
        Debug.Log($"[Tracker Room {roomNumber}] 🔌 Start: testController={testController != null}");

        if (testController != null)
        {
            testController.onTestFinished.AddListener(OnTestFinished);
            Debug.Log($"[Tracker Room {roomNumber}] ✅ Подписался на событие теста");
        }
        else
        {
            Debug.LogError($"[Tracker Room {roomNumber}] ❌ testController = NULL! Проверь ссылку в Inspector");
        }
    }

    void OnTestFinished(int mistakes)
    {
        if (isCompleted) return;
        isCompleted = true;

        Debug.Log($"[Tracker Room {roomNumber}] 🎯 OnTestFinished вызван! Ошибок: {mistakes}");

        float timeTaken = roomTimer != null ? roomTimer.timeElapsed : Time.time - startTime;
        Debug.Log($"[Tracker Room {roomNumber}] 📤 Время: {timeTaken:F2}с");

        if (SessionManager.Instance != null)
        {
            Debug.Log($"[Tracker Room {roomNumber}] 📡 Вызываю SessionManager.OnRoomCompleted...");
            SessionManager.Instance.OnRoomCompleted(roomNumber, timeTaken, mistakes);
        }
        else
        {
            Debug.LogError($"[Tracker Room {roomNumber}] ❌ SessionManager.Instance = NULL!");
        }

        if (achievementUI != null)
        {
            achievementUI.UnlockAchievement(roomNumber - 1);
            Debug.Log($"[Tracker Room {roomNumber}] 🔓 Разблокировано достижение {roomNumber}");
        }
    }
}