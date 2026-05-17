using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Контроллер видимости клавиатуры для XR.
/// Управляет только Show/Hide, не трогает логику ввода в скрипте Keyboard.
/// </summary>
[RequireComponent(typeof(Keyboard))]
public class VRKeyboardVisibilityController : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float showDelay = 0.1f;     // Задержка перед показом (защита от случайных наведений)
    [SerializeField] private float hideDelay = 0.3f;     // Задержка перед скрытием (чтобы не мерцало)
    [SerializeField] private LayerMask uiLayer = -1;     // Слой UI (опционально, для фильтрации)

    [Header("Отладка")]
    [SerializeField] private bool debugLogs = false;

    private Keyboard keyboardScript;      // Ссылка на твой оригинальный скрипт
    private bool isKeyboardVisible = false;
    private float stateTimer = 0f;
    private bool pendingShow = false;

    private TMP_InputField currentHoveredField = null;

    private void Awake()
    {
        // Получаем ссылку на твой скрипт (он уже висит на этом объекте)
        keyboardScript = GetComponent<Keyboard>();

        // Скрываем клавиатуру при старте
        SetKeyboardActive(false);
    }

    private void Update()
    {
        // 1. Проверяем, наведён ли луч на TMP_InputField
        TMP_InputField hoveredField = GetHoveredInputField();

        // 2. Логика смены состояния
        if (hoveredField != null && !isKeyboardVisible)
        {
            // Хотим показать
            if (!pendingShow)
            {
                pendingShow = true;
                stateTimer = 0f;
                if (debugLogs) Debug.Log("[VRKBD] Наведение на поле, ждём...");
            }
            else
            {
                stateTimer += Time.deltaTime;
                if (stateTimer >= showDelay)
                {
                    ShowKeyboard(hoveredField);
                    pendingShow = false;
                }
            }
        }
        else if (hoveredField == null && isKeyboardVisible)
        {
            // Хотим скрыть
            stateTimer += Time.deltaTime;
            if (stateTimer >= hideDelay)
            {
                HideKeyboard();
            }
        }
        else if (hoveredField != null && isKeyboardVisible)
        {
            // Уже показана и луч на поле — сбрасываем таймеры
            stateTimer = 0f;
            pendingShow = false;

            // Если поле сменилось — обновляем привязку
            if (hoveredField != currentHoveredField)
            {
                currentHoveredField = hoveredField;
                if (debugLogs) Debug.Log($"[VRKBD] Смена поля: {hoveredField.name}");
            }
        }
        else
        {
            // Луч не на поле, клавиатура скрыта — сбрасываем всё
            stateTimer = 0f;
            pendingShow = false;
        }
    }

    /// <summary>
    /// Проверяет все XR Ray Interactor'ы в сцене: наведён ли луч на TMP_InputField
    /// </summary>
    private TMP_InputField GetHoveredInputField()
    {
        var interactors = FindObjectsByType<XRBaseInteractor>(FindObjectsSortMode.None);

        foreach (var interactor in interactors)
        {
            if (!interactor.isActiveAndEnabled) continue;

            // Проверяем выбранные интерактаблы (UI-элементы)
            foreach (var selectable in interactor.interactablesSelected)
            {
                if (selectable is TMP_InputField inputField &&
                    inputField.isActiveAndEnabled &&
                    inputField.IsInteractable())
                {
                    // Опциональная проверка слоя
                    if (uiLayer != -1 && ((1 << inputField.gameObject.layer) & uiLayer) == 0)
                        continue;

                    return inputField;
                }
            }
        }
        return null;
    }

    /// <summary>
    /// Показывает клавиатуру и привязывает к полю через твой скрипт
    /// </summary>
    private void ShowKeyboard(TMP_InputField field)
    {
        if (field == null || keyboardScript == null) return;

        // 🔥 КЛЮЧЕВОЙ МОМЕНТ: вызываем ТВОЙ публичный метод
        keyboardScript.ShowForKey(field);

        // Дополнительно включаем объект (на случай, если ShowForKey не делает SetActive)
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        isKeyboardVisible = true;
        currentHoveredField = field;

        if (debugLogs) Debug.Log($"[VRKBD] ✅ Показана для: {field.name}");
    }

    /// <summary>
    /// Скрывает клавиатуру через твой скрипт
    /// </summary>
    private void HideKeyboard()
    {
        if (keyboardScript != null)
        {
            // 🔥 Вызываем ТВОЙ публичный метод
            keyboardScript.Hide();
        }

        // Дополнительно выключаем объект
        if (gameObject.activeSelf)
            gameObject.SetActive(false);

        isKeyboardVisible = false;
        currentHoveredField = null;
        pendingShow = false;
        stateTimer = 0f;

        if (debugLogs) Debug.Log("[VRKBD] ❌ Скрыта");
    }

    /// <summary>
    /// Включает/выключает объект клавиатуры
    /// </summary>
    private void SetKeyboardActive(bool active)
    {
        if (gameObject.activeSelf != active)
            gameObject.SetActive(active);
        isKeyboardVisible = active;
    }

    // ==================== ПУБЛИЧНЫЕ МЕТОДЫ (опционально) ====================

    /// <summary>
    /// Принудительно показать клавиатуру для конкретного поля
    /// </summary>
    public void ForceShowFor(TMP_InputField field)
    {
        if (field != null)
        {
            HideKeyboard(); // Сброс предыдущего состояния
            ShowKeyboard(field);
        }
    }

    /// <summary>
    /// Принудительно скрыть клавиатуру
    /// </summary>
    public void ForceHide() => HideKeyboard();

    /// <summary>
    /// Проверка: видима ли клавиатура сейчас
    /// </summary>
    public bool IsVisible() => isKeyboardVisible;
}