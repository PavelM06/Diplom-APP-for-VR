using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryVR : MonoBehaviour
{
    [Header("UI References")]
    public GameObject inventory;
    public Transform anchor;

    [Header("Settings")]
    [SerializeField] private float verticalOffset = 15f; // Наклон UI

    [Header("Input (XRIT)")]
    // ?? Используем Input Action Reference из XRIT
    [SerializeField] private InputActionReference toggleInventoryAction;

    private bool uiActive = false;

    private void Start()
    {
        if (inventory != null)
            inventory.SetActive(false);

        // Если не назначили действие вручную, попробуем найти стандартное
        if (toggleInventoryAction == null || toggleInventoryAction.action == null)
        {
            Debug.LogWarning("[XRInventory] Не назначено Input Action! Используй 'Y' или 'Menu' кнопку по умолчанию.");
            // Можно добавить резервную логику здесь
        }
    }

    private void OnEnable()
    {
        // Подписываемся на событие нажатия
        if (toggleInventoryAction != null && toggleInventoryAction.action != null)
        {
            toggleInventoryAction.action.performed += OnTogglePressed;
            toggleInventoryAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        // Отписываемся
        if (toggleInventoryAction != null && toggleInventoryAction.action != null)
        {
            toggleInventoryAction.action.performed -= OnTogglePressed;
            toggleInventoryAction.action.Disable();
        }
    }

    private void OnTogglePressed(InputAction.CallbackContext context)
    {
        ToggleInventory();
    }

    private void Update()
    {
        // ?? Резервный вариант: проверка через Input System (если не используешь события)
        // if (Keyboard.current != null && Keyboard.current.yKey.wasPressedThisFrame)
        //     ToggleInventory();

        // Следование за якорем
        if (uiActive && anchor != null && inventory != null)
        {
            inventory.transform.position = anchor.position;
            inventory.transform.eulerAngles = new Vector3(
                anchor.eulerAngles.x + verticalOffset,
                anchor.eulerAngles.y,
                0
            );
        }
    }

    public void ToggleInventory()
    {
        uiActive = !uiActive;

        if (inventory != null)
            inventory.SetActive(uiActive);

        Debug.Log($"[XRInventory] {(uiActive ? "Открыт" : "Закрыт")}");
    }

    // ?? Опционально: публичные методы для вызова из UI кнопок
    public void ShowInventory()
    {
        uiActive = true;
        if (inventory != null) inventory.SetActive(true);
    }

    public void HideInventory()
    {
        uiActive = false;
        if (inventory != null) inventory.SetActive(false);
    }
}
