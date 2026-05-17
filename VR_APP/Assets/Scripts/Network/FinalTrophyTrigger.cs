using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class FinalTrophyTrigger : MonoBehaviour
{
    [Header("Ссылки")]
    public AchievementUI achievementUI;
    public GameObject victoryPanel; // Панель "Победа!"

    private void Start()
    {
        var grabbable = GetComponent<XRGrabInteractable>();
        if (grabbable != null)
            grabbable.selectEntered.AddListener(OnTrophyGrabbed);
    }

    private void OnTrophyGrabbed(SelectEnterEventArgs args)
    {
        Debug.Log("[Final] 🏆 Главный трофей взят!");

        // 1. Завершаем игру в БД
        if (SessionManager.Instance != null)
            SessionManager.Instance.OnGameFinished();

        // 2. Разблокируем финальное достижение
        if (achievementUI != null)
            achievementUI.UnlockAchievement(4); // Индекс 4 = финал

        // 3. Показываем экран победы
        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        // 4. Отключаем взаимодействие (чтобы не подобрать дважды)
        var grab = GetComponent<XRGrabInteractable>();
        if (grab != null) grab.enabled = false;
    }
}