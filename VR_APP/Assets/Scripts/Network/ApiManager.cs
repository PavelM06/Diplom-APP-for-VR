using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

[System.Serializable]
public class ApiResponse
{
    public bool success;
    public string message;
}

[System.Serializable]
public class AuthResponse : ApiResponse
{
    public UserData user;
}

[System.Serializable]
public class UserData
{
    public int id;
    public string login;
}

[System.Serializable]
public class SessionResponse : ApiResponse
{
    public int run_id;
    public int last_completed_room;
    public bool resumed;
    public string started_at;
}

public class ApiManager : MonoBehaviour
{
    public static ApiManager Instance;

    [Header("Настройки")]
    public string baseUrl = "http://0.0.0.0:5000/api";

    
    public UserData currentUser { get; private set; }
    public int currentRunId { get; private set; }
    public bool isLoggedIn { get; private set; }

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    // 🔐 Авторизация
    public IEnumerator Authenticate(string login, string password, System.Action<bool, string> callback)
    {
        var form = new WWWForm();
        form.AddField("login", login);
        form.AddField("password", password);

        using (var req = UnityWebRequest.Post($"{baseUrl}/auth", form))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                callback?.Invoke(false, $"Network error: {req.error}");
                yield break;
            }

            try
            {
                // ✅ Используем встроенный JsonUtility вместо JsonConvert
                var response = JsonUtility.FromJson<AuthResponse>(req.downloadHandler.text);
                if (response != null && response.success)
                {
                    currentUser = response.user;
                    isLoggedIn = true;
                    Debug.Log($"[API] ✅ Авторизован: {currentUser.login}");
                }
                callback?.Invoke(response.success, response.message);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[API] JSON Error: {e.Message}");
                callback?.Invoke(false, "Ошибка обработки ответа");
            }
        }
    }

    // 🎮 Старт сессии
    public IEnumerator StartSession(System.Action<SessionResponse> callback)
    {
        if (!isLoggedIn) { Debug.LogError("[API] Не авторизован!"); yield break; }

        var form = new WWWForm();
        form.AddField("login", currentUser.login);

        using (var req = UnityWebRequest.Post($"{baseUrl}/start_session", form))
        {
            yield return req.SendWebRequest();
            if (req.result != UnityWebRequest.Result.Success) yield break;

            try
            {
                // ✅ JsonUtility вместо JsonConvert
                var response = JsonUtility.FromJson<SessionResponse>(req.downloadHandler.text);
                if (response != null && response.success)
                {
                    currentRunId = response.run_id;
                    Debug.Log($"[API] 🎮 Сессия {(response.resumed ? "возобновлена" : "создана")}. Room: {response.last_completed_room}");
                }
                callback?.Invoke(response);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[API] JSON Error: {e.Message}");
            }
        }
    }

    // 💾 Сохранение комнаты 1-4
    public IEnumerator SaveRoomProgress(int roomNumber, float timeTaken, int mistakes, System.Action<bool> callback)
    {
        var form = new WWWForm();
        form.AddField("run_id", currentRunId);
        form.AddField("room_number", roomNumber);
        form.AddField("time_taken", timeTaken.ToString("F2"));
        form.AddField("mistakes", mistakes);
        form.AddField("login", currentUser.login);

        using (var req = UnityWebRequest.Post($"{baseUrl}/save_room_progress", form))
        {
            yield return req.SendWebRequest();
            var success = req.result == UnityWebRequest.Result.Success;
            callback?.Invoke(success);
        }
    }

    // 🏆 Завершение игры (комната 5)
    public IEnumerator FinishGame(System.Action<bool> callback)
    {
        var form = new WWWForm();
        form.AddField("run_id", currentRunId);
        form.AddField("login", currentUser.login);

        using (var req = UnityWebRequest.Post($"{baseUrl}/finish_game", form))
        {
            yield return req.SendWebRequest();
            var success = req.result == UnityWebRequest.Result.Success;
            callback?.Invoke(success);
        }
    }

    // 💓 Heartbeat
    public IEnumerator SendHeartbeat()
    {
        while (isLoggedIn)
        {
            var form = new WWWForm();
            form.AddField("login", currentUser.login);
            using (var req = UnityWebRequest.Post($"{baseUrl}/heartbeat", form))
            {
                yield return req.SendWebRequest();
            }
            yield return new WaitForSeconds(5f);
        }
    }
    public void Logout()
    {
        isLoggedIn = false;
        currentUser = null;
        currentRunId = 0;
        Debug.Log("[API] 🚪 Сессия сброшена, возврат в меню");
    }
}