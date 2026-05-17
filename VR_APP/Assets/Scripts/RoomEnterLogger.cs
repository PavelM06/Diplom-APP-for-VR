using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class RoomEnterLogger : MonoBehaviour
{
    [Header("Настройки")]
    public int roomNumber; // Номер комнаты (1, 2, 3, 4, 5)

    private bool hasEntered = false;

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что вошёл игрок (тег "Player" или "XR Rig")
        if (hasEntered) return;
        if (!other.CompareTag("Player") && !other.CompareTag("XR Rig")) return;

        hasEntered = true;
        Debug.Log($"[Room {roomNumber}] Игрок вошёл в комнату!");

        // Отправляем лог на сервер
        if (ApiManager.Instance != null && ApiManager.Instance.isLoggedIn)
        {
            StartCoroutine(SendEnterLog());
        }
    }

    IEnumerator SendEnterLog()
    {
        var form = new WWWForm();
        form.AddField("login", ApiManager.Instance.currentUser.login);
        form.AddField("room_number", roomNumber);
        form.AddField("timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

        using (var req = UnityWebRequest.Post($"{ApiManager.Instance.baseUrl}/room_enter", form))
        {
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"[Room {roomNumber}] Лог входа отправлен");
            }
            else
            {
                Debug.LogWarning($"[Room {roomNumber}] Не удалось отправить лог: {req.error}");
            }
        }
    }
}