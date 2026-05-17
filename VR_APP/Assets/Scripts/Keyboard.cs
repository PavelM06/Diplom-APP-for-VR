using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Keyboard : MonoBehaviour
{
    public GameObject normalButtons;
    public GameObject capsButtons;
    private bool caps = false;

    /// <summary>
    /// Получает текущее активное поле ввода через EventSystem
    /// </summary>
    private TMP_InputField ActiveInputField
    {
        get
        {
            GameObject selected = EventSystem.current?.currentSelectedGameObject;
            if (selected != null)
            {
                TMP_InputField field = selected.GetComponent<TMP_InputField>();
                if (field != null && field.isActiveAndEnabled && field.IsInteractable())
                {
                    return field;
                }
            }
            return null;
        }
    }

    /// <summary> Показать клавиатуру </summary>
    public void ShowForKey(TMP_InputField field)
    {
        if (field == null)
        {
            Debug.LogWarning("[Keyboard] Поле для ввода равно null!");
            return;
        }

        // Активируем поле и ставим фокус
        field.Select();
        field.ActivateInputField();

        gameObject.SetActive(true);

        caps = false;
        UpdateCapsVisual();

        Debug.Log($"[Keyboard] Показана для поля: {field.name}");
    }

    /// <summary> Скрыть клавиатуру и убрать фокус </summary>
    public void Hide()
    {
        TMP_InputField field = ActiveInputField;
        if (field != null)
        {
            field.DeactivateInputField(); // Убираем мигающий курсор
        }

        gameObject.SetActive(false);
        EventSystem.current?.SetSelectedGameObject(null); // Сбрасываем выделение UI

        Debug.Log("[Keyboard] Скрыта");
    }

    // --- Методы ввода ---

    public void InsertChar(string c)
    {
        TMP_InputField field = ActiveInputField;
        if (field != null)
        {
            string charToAdd = caps ? c.ToUpper() : c;
            field.text += charToAdd;
            RestoreFocus(field);
        }
        else
        {
            Debug.LogWarning("[Keyboard] Нет активного поля для ввода!");
        }
    }

    public void DeleteChar()
    {
        TMP_InputField field = ActiveInputField;
        if (field != null && field.text.Length > 0)
        {
            field.text = field.text.Substring(0, field.text.Length - 1);
            RestoreFocus(field);
        }
    }

    public void InsertSpace()
    {
        TMP_InputField field = ActiveInputField;
        if (field != null)
        {
            field.text += " ";
            RestoreFocus(field);
        }
    }

    public void InsertDog()
    {
        TMP_InputField field = ActiveInputField;
        if (field != null)
        {
            field.text += "@";
            RestoreFocus(field);
        }
    }

    public void InsertDoublePoint()
    {
        TMP_InputField field = ActiveInputField;
        if (field != null)
        {
            field.text += ":";
            RestoreFocus(field);
        }
    }

    public void InsertPoint()
    {
        TMP_InputField field = ActiveInputField;
        if (field != null)
        {
            field.text += ".";
            RestoreFocus(field);
        }
    }

    public void CapsPressed()
    {
        caps = !caps;
        UpdateCapsVisual();
        RestoreFocus(ActiveInputField);
    }

    public void ClearField()
    {
        TMP_InputField field = ActiveInputField;
        if (field != null)
        {
            field.text = "";
            RestoreFocus(field);
        }
    }

    // --- Внутренние методы ---

    private void UpdateCapsVisual()
    {
        if (normalButtons != null) normalButtons.SetActive(!caps);
        if (capsButtons != null) capsButtons.SetActive(caps);
    }

    /// ⚡ Возвращает фокус на поле ввода, чтобы onDeselect не сработал от нажатия кнопок клавиатуры
    private void RestoreFocus(TMP_InputField field)
    {
        if (field != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(field.gameObject);
            field.Select();
            field.ActivateInputField();
        }
    }

    // Опционально: отладка
    
}