using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

public class VRAuthManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TMP_InputField inputIP;
    [SerializeField] private TMP_InputField inputLogin;
    [SerializeField] private TMP_InputField inputPassword;
    [SerializeField] private Button btnConnect;
    [SerializeField] private TMP_Text txtStatus;

    [Header("Settings")]
    [SerializeField] private string mainSceneName = "MainScene";
    [SerializeField] private float heartbeatInterval = 5f; // Интервал пинга в секундах

    // URLs
    private const string AUTH_ENDPOINT = "/api/auth";
    private const string HEARTBEAT_ENDPOINT = "/api/heartbeat";
    private const int SERVER_PORT = 5000;

    // State
    private string currentLogin = "";
    private string currentServerIP = "";
    private Coroutine heartbeatCoroutine;
    private bool isAuthenticated = false;

    private void Start()
    {
        btnConnect.onClick.AddListener(OnConnectClicked);
        txtStatus.text = "Введите данные для подключения";

        // Дефолтный префикс IP для удобства (опционально)
        if (string.IsNullOrEmpty(inputIP.text))
            inputIP.text = "192.168.1.";
    }

    private void OnDestroy()
    {
        // Останавливаем heartbeat при уничтожении объекта (смена сцены)
        StopHeartbeat();
        btnConnect.onClick.RemoveListener(OnConnectClicked);
    }

    private void OnConnectClicked()
    {
        string ip = inputIP.text.Trim();
        string login = inputLogin.text.Trim();
        string password = inputPassword.text;

        if (string.IsNullOrEmpty(ip) || string.IsNullOrEmpty(login))
        {
            txtStatus.text = "⚠️ Заполните IP и логин";
            txtStatus.color = Color.yellow;
            Debug.LogWarning("[Auth] Пустой IP или логин");
            return;
        }

        Debug.Log($"[Auth] 🔗 Попытка подключения: {ip} | login: {login}");
        StartCoroutine(Authenticate(ip, login, password));
    }

    private IEnumerator Authenticate(string ip, string login, string password)
    {
        btnConnect.interactable = false;
        txtStatus.text = "🔄 Подключение...";
        txtStatus.color = Color.white;

        string url = $"http://{ip}:{SERVER_PORT}{AUTH_ENDPOINT}";
        Debug.Log($"[Auth] 📤 POST {url}");

        WWWForm form = new WWWForm();
        form.AddField("login", login);
        form.AddField("password", password);

        using (UnityWebRequest request = UnityWebRequest.Post(url, form))
        {
            request.timeout = 10;

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[Auth] ❌ Network error: {request.result} | {request.error}");
                txtStatus.text = $"❌ Ошибка сети: {request.error}";
                txtStatus.color = Color.red;
            }
            else
            {
                string response = request.downloadHandler.text;
                Debug.Log($"[Auth] 📥 Response: {response}");

                if (response.Contains("\"success\":true"))
                {
                    Debug.Log($"[Auth] ✅ Авторизация успешна: {login}");

                    // 🔥 СОХРАНЯЕМ ДАННЫЕ И ЗАПУСКАЕМ HEARTBEAT
                    currentLogin = login;
                    currentServerIP = ip;
                    isAuthenticated = true;

                    txtStatus.text = "✅ Авторизация успешна!";
                    txtStatus.color = Color.green;

                    // 🔥 ЗАПУСКАЕМ ПИНГ СЕРВЕРА
                    StartHeartbeat();

                    // Переход в основную сцену
                    Invoke(nameof(LoadMainScene), 1.5f);
                }
                else if (response.Contains("\"success\":false"))
                {
                    string message = "Неверные данные";
                    int start = response.IndexOf("\"message\":\"") + 11;
                    if (start > 10 && start < response.Length)
                    {
                        int end = response.IndexOf('"', start);
                        if (end > start)
                            message = response.Substring(start, end - start);
                    }
                    Debug.LogWarning($"[Auth] ❌ Auth failed: {message}");
                    txtStatus.text = $"❌ {message}";
                    txtStatus.color = Color.red;
                }
            }
        }

        btnConnect.interactable = true;
    }

    /// <summary>
    /// Запускает периодическую отправку heartbeat на сервер
    /// Вызывать ТОЛЬКО после успешной авторизации
    /// </summary>
    public void StartHeartbeat()
    {
        if (string.IsNullOrEmpty(currentLogin) || string.IsNullOrEmpty(currentServerIP))
        {
            Debug.LogError("[Heartbeat] ❌ Нельзя запустить: нет login или serverIP");
            return;
        }

        // Останавливаем предыдущую корутину, если есть
        StopHeartbeat();

        Debug.Log($"[Heartbeat] 🟢 Запуск: {currentLogin} → {currentServerIP}:{SERVER_PORT}");
        heartbeatCoroutine = StartCoroutine(HeartbeatLoop());
    }

    /// <summary>
    /// Останавливает heartbeat (вызывается автоматически при смене сцены)
    /// </summary>
    public void StopHeartbeat()
    {
        if (heartbeatCoroutine != null)
        {
            StopCoroutine(heartbeatCoroutine);
            heartbeatCoroutine = null;
            Debug.Log("[Heartbeat] 🔴 Остановлен");
        }
    }

    /// <summary>
    /// Основной цикл отправки пингов
    /// </summary>
    private IEnumerator HeartbeatLoop()
    {
        // Небольшая задержка после входа, чтобы не перегружать сервер
        yield return new WaitForSeconds(2f);

        Debug.Log($"[Heartbeat] 🔄 Цикл запущен. Интервал: {heartbeatInterval}с");

        while (isAuthenticated && !string.IsNullOrEmpty(currentLogin))
        {
            string url = $"http://{currentServerIP}:{SERVER_PORT}{HEARTBEAT_ENDPOINT}";

            WWWForm form = new WWWForm();
            form.AddField("login", currentLogin);

            using (UnityWebRequest request = UnityWebRequest.Post(url, form))
            {
                request.timeout = 3;
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    // Логируем только каждую 5-ю отправку, чтобы не спамить консоль
                    if (Time.frameCount % 25 == 0)
                        Debug.Log($"[Heartbeat] ✅ Ping: {currentLogin}");
                }
                else
                {
                    // Первая ошибка — предупреждение, дальше — тишина (чтобы не спамить)
                    Debug.LogWarning($"[Heartbeat] ⚠️ Ошибка: {request.result} | {request.error}");
                }
            }

            yield return new WaitForSeconds(heartbeatInterval);
        }

        Debug.Log("[Heartbeat] 🛑 Цикл завершён");
    }

    private void LoadMainScene()
    {
        Debug.Log($"[Auth] 🚀 Загрузка сцены: {mainSceneName}");

        // Heartbeat остановится автоматически благодаря OnDestroy
        UnityEngine.SceneManagement.SceneManager.LoadScene(mainSceneName);
    }

    private IEnumerator LoadSceneAsync()
    {
        AsyncOperation asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(mainSceneName);
        while (!asyncLoad.isDone)
        {
            float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            txtStatus.text = $"Загрузка: {progress * 100:F0}%";
            yield return null;
        }
    }

    // ==================== ПУБЛИЧНЫЕ ГЕТТЕРЫ (опционально) ====================

    public bool IsAuthenticated() => isAuthenticated;
    public string GetCurrentLogin() => currentLogin;
    public string GetCurrentServerIP() => currentServerIP;
}