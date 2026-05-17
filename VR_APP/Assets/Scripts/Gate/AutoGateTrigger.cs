using UnityEngine;
using UnityEngine.UI;

public class AutoGateTrigger : MonoBehaviour
{
    [Header("Настройки")]
    public GameObject victoryCanvas;  // Canvas с кнопкой (изначально ✅ активен)
    public Button openGateButton;     // Кнопка открытия дверей на этом Canvas

    private bool hasEntered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasEntered) return;
        if (!IsPlayer(other)) return;

        hasEntered = true;

        // 🔥 Нажимаем кнопку автоматически
        if (openGateButton != null)
        {
            openGateButton.onClick.Invoke();
            Debug.Log("[Trigger] ✅ Кнопка нажата автоматически!");
        }

        // 🔥 Скрываем Canvas
        if (victoryCanvas != null)
        {
            victoryCanvas.SetActive(false);
            Debug.Log("[Trigger] 📦 Canvas скрыт");
        }
    }

    private bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player") ||
               other.GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.XRBaseController>() != null;
    }

    // Этот метод вызовет TrophyManager когда игрок получит трофей
    public void ShowCanvasAgain()
    {
        if (victoryCanvas != null)
        {
            victoryCanvas.SetActive(true);
            Debug.Log("[Trigger] 📤 Canvas показан снова");
        }
        hasEntered = false; // Можно снова войти
    }
}