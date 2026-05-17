using UnityEngine;
using TMPro;
using System;

public class RoomTimer : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text timerText; // Перетащи сюда текст таймера

    public float timeElapsed = 0;
    private bool isRunning = false;

    private void OnTriggerEnter(Collider other)
    {
        // Запускаем таймер, когда игрок (с тегом Player) заходит
        if (other.CompareTag("Player"))
        {
            isRunning = true;
            Debug.Log("[Timer] ⏱ Таймер запущен");
        }
    }

    private void Update()
    {
        if (isRunning)
        {
            timeElapsed += Time.deltaTime;

            // Форматируем время в формат ММ:СС (01:45)
            TimeSpan ts = TimeSpan.FromSeconds(timeElapsed);
            timerText.text = ts.ToString("mm\\:ss");
        }
    }

    // Этот метод вызовет скрипт теста, когда игрок ответит на все вопросы
    public void StopTimer()
    {
        isRunning = false;
        Debug.Log($"[Timer] ⏹ Таймер остановлен. Время: {timerText.text}");
    }
}