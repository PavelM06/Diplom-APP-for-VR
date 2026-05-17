using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoginController : MonoBehaviour
{
    [Header("Поля ввода")]
    public TMP_InputField ipInput;
    public TMP_InputField loginInput;
    public TMP_InputField passwordInput;

    [Header("UI")]
    public TextMeshProUGUI errorText;
    public TextMeshProUGUI welcomeText; // 🔥 Добавь это поле в Inspector

    [Header("Настройки")]
    public string mainSceneName = "MainScene";
    public float welcomeDuration = 1f; // Время показа приветствия

    private bool isProcessing = false; // Защита от двойного клика

    public void OnLoginButtonClicked()
    {
        // 🔒 Защита от спам-кликов
        if (isProcessing) return;

        string ip = ipInput.text.Trim();
        string login = loginInput.text.Trim();
        string password = passwordInput.text;

        // 🔥 1. Валидация всех полей
        if (string.IsNullOrEmpty(ip))
        {
            ShowError("Введите IP-адрес сервера!");
            return;
        }

        if (string.IsNullOrEmpty(login))
        {
            ShowError("Введите логин!");
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            ShowError("Введите пароль!");
            return;
        }

        // 🔥 2. Простая валидация формата IP (базовая проверка)
        if (!IsValidIP(ip))
        {
            ShowError("Неверный формат IP (пример: 192.168.1.100)");
            return;
        }

        // ✅ Все поля заполнены — блокируем кнопку и начинаем процесс
        isProcessing = true;
        errorText.text = ""; // Очищаем старые ошибки
        if (welcomeText != null) welcomeText.gameObject.SetActive(false);

        // 🔥 3. Настраиваем URL и запускаем авторизацию
        ApiManager.Instance.baseUrl = $"http://{ip}:5000/api";
        errorText.text = "Подключение к серверу...";

        StartCoroutine(ApiManager.Instance.Authenticate(login, password, OnAuthComplete));
    }

    // 🔥 Обработчик результата авторизации
    private void OnAuthComplete(bool success, string message)
    {
        if (!success)
        {
            // ❌ Ошибка авторизации — разблокируем кнопку
            isProcessing = false;
            ShowError($"❌ {message}");
            return;
        }

        // ✅ Успех — показываем приветствие и загружаем сцену с задержкой
        ShowWelcomeAndLoad();
    }

    // 🔥 Показывает "Добро пожаловать!" и загружает сцену через 1 сек
    private void ShowWelcomeAndLoad()
    {
        errorText.text = "";

        if (welcomeText != null)
        {
            welcomeText.text = "Добро пожаловать!";
            welcomeText.gameObject.SetActive(true);
            Debug.Log("[Login] Авторизация успешна, показываем приветствие...");

            // Загружаем сцену через указанное время
            StartCoroutine(LoadSceneAfterDelay(welcomeDuration));
        }
        else
        {
            // Если welcomeText не назначен — грузим сразу
            Debug.Log("[Login] Авторизация успешна, welcomeText не назначен, загружаем сразу");
            SceneManager.LoadScene(mainSceneName);
        }
    }

    // 🔥 Корутина для задержки загрузки сцены
    private IEnumerator LoadSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(mainSceneName);
    }

    // 🔥 Вспомогательный метод для показа ошибок
    private void ShowError(string message)
    {
        errorText.text = message;
        Debug.LogWarning($"[Login] {message}");

        // Автоматически очищаем ошибку через 3 секунды
        StartCoroutine(ClearErrorAfterDelay(3f));
    }

    private IEnumerator ClearErrorAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (errorText != null && string.IsNullOrEmpty(errorText.text) == false)
        {
            // Очищаем только если не появилось новое сообщение
            if (isProcessing == false)
                errorText.text = "";
        }
    }

    // 🔥 Простая проверка формата IP-адреса
    private bool IsValidIP(string ip)
    {
        string[] parts = ip.Split('.');
        if (parts.Length != 4) return false;

        foreach (string part in parts)
        {
            if (!int.TryParse(part, out int num) || num < 0 || num > 255)
                return false;
        }
        return true;
    }
}