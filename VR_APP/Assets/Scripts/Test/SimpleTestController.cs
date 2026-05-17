using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.Events;

[System.Serializable]
public class QuestionData
{
    [TextArea] public string question;
    public string[] options = new string[4];
    [Tooltip("Индекс правильного ответа (0 = первый, 1 = второй и т.д.)")]
    public int correctIndex;
}

public class SimpleTestController : MonoBehaviour
{
    [Header("UI Элементы")]
    public TMP_Text questionText;
    public Button[] answerButtons;   // 4 кнопки
    public TMP_Text[] answerTexts;   // 4 текста ответов
    public TMP_Text mistakeCounter;  // Текст счётчика ошибок

    [Header("Данные теста")]
    public List<QuestionData> questions = new List<QuestionData>();

    [Header("Награда и двери")]
    public GameObject trophyReward;       // Трофей за тест (изначально ❌ неактивен)

    [Header("Таймер")]
    public RoomTimer roomTimer; // Сюда перетащишь скрипт таймера

    [Header("События")]  // ✅ Добавь это поле
    public UnityEvent<int> onTestFinished;  // Передаёт количество ошибок

    private int currentIndex = 0;
    private int mistakeCount = 0;
    private bool isFinished = false;

    void Start()
    {
        if (questions.Count == 0)
        {
            Debug.LogWarning("[Test] Список вопросов пуст!");
            return;
        }

        // Назначаем обработчики кликов
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int btnIndex = i;
            answerButtons[i].onClick.AddListener(() => OnAnswerClicked(btnIndex));
        }

        LoadQuestion();
    }

    void LoadQuestion()
    {
        if (currentIndex >= questions.Count)
        {
            FinishTest();
            return;
        }

        QuestionData q = questions[currentIndex];
        questionText.text = q.question;

        for (int i = 0; i < 4; i++)
        {
            if (i < q.options.Length)
                answerTexts[i].text = q.options[i];

            answerButtons[i].interactable = true; // Разблокируем кнопки
        }

        mistakeCounter.text = $"Ошибок: {mistakeCount}";
    }

    void OnAnswerClicked(int selectedIndex)
    {
        if (isFinished) return;

        QuestionData q = questions[currentIndex];

        if (selectedIndex == q.correctIndex)
        {
            // ✅ Правильно: переходим к следующему вопросу
            currentIndex++;
            LoadQuestion();
        }
        else
        {
            // ❌ Неправильно: +1 к ошибкам, остаёмся на том же вопросе
            mistakeCount++;
            mistakeCounter.text = $"Ошибок: {mistakeCount}";

            // Визуальная подсказка (опционально)
            Debug.Log($"[Test] Неверный ответ. Ошибок: {mistakeCount}");
        }
    }

    void FinishTest()
    {
        isFinished = true;
        questionText.text = "Тест пройден!";
        foreach (var btn in answerButtons) btn.interactable = false;
        foreach (var txt in answerTexts) txt.text = "";
        mistakeCounter.text = $"Итого ошибок: {mistakeCount}";

        // Показываем трофей
        if (trophyReward != null) trophyReward.SetActive(true);

        if (roomTimer != null) roomTimer.StopTimer();
        if (onTestFinished != null)
            onTestFinished.Invoke(mistakeCount);
        Debug.Log($"[Test] Завершено. Ошибок: {mistakeCount}");
    }
}
