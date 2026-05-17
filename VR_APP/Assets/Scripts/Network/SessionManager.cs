using UnityEngine;
using UnityEngine.SceneManagement;

public class SessionManager : MonoBehaviour
{
    public static SessionManager Instance;

    [Header("Сцены")]
    public string menuScene = "MenuScene";
    public string mainScene = "MainScene";

    [Header("Настройки")]
    public int totalRooms = 4; // Комнаты с тестами
    public int finalRoom = 5;  // Финальная комната с главным трофеем

    private int currentRoom = 0; // 0 = меню, 1-4 = тесты, 5 = финал
    private bool sessionStarted = false;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Start()
    {
        if (SceneManager.GetActiveScene().name == mainScene && !sessionStarted)
        {
            StartGameSession();
        }
    }

    public void StartGameSession()
    {
        if (sessionStarted) return;

        StartCoroutine(ApiManager.Instance.StartSession((response) =>
        {
            if (response.success)
            {
                sessionStarted = true;

                if (response.resumed && response.last_completed_room > 0)
                {
                    currentRoom = response.last_completed_room;
                    LoadRoom(currentRoom + 1);
                }
                else
                {
                    LoadRoom(1);
                }
            }
        }));
    }

    public void LoadRoom(int roomNumber)
    {
        if (roomNumber < 1 || roomNumber > finalRoom) return;

        currentRoom = roomNumber;
        Debug.Log($"[Session] 🚪 Загрузка комнаты {roomNumber}");
    }

    // ✅ ИСПРАВЛЕНО: убрана проверка roomNumber != currentRoom
    public void OnRoomCompleted(int roomNumber, float timeTaken, int mistakes)
    {
        if (!sessionStarted)
        {
            Debug.LogError("[Session] ❌ Сессия ещё не начата!");
            return;
        }

        // 🔥 Убрали проверку "roomNumber != currentRoom" — она блокировала комнаты 2-4

        Debug.Log($"[Session] 💡 Сохраняю прогресс комнаты {roomNumber}...");

        StartCoroutine(ApiManager.Instance.SaveRoomProgress(roomNumber, timeTaken, mistakes, (success) =>
        {
            if (success)
            {
                Debug.Log($"[Session] 💾 Room {roomNumber} saved");
                // Обновляем currentRoom для корректной логики
                currentRoom = roomNumber;
            }
            else
            {
                Debug.LogError($"[Session] ❌ Не удалось сохранить комнату {roomNumber}");
            }
        }));
    }

    public void OnGameFinished()
    {
        StartCoroutine(ApiManager.Instance.FinishGame((success) =>
        {
            if (success)
            {
                Debug.Log("[Session] 🏆 Игра завершена! Главный трофей получен.");
            }
        }));
    }

    public void ReturnToMenu()
    {
        ApiManager.Instance.Logout();
        sessionStarted = false;
        SceneManager.LoadScene(menuScene);
    }
}