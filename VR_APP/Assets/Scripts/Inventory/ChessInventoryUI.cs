using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ChestInventoryUI : MonoBehaviour
{
    [Header("3D Модели трофеев в груди (изначально ❌ неактивны)")]
    public GameObject[] chestTrophyModels; // Размер = 4

    [Header("Настройки")]
    public float captureRadius = 0.25f;

    private XRGrabInteractable hoveredItem;

    private void OnTriggerEnter(Collider other)
    {
        XRGrabInteractable grab = other.GetComponent<XRGrabInteractable>();
        if (grab == null) return;
        hoveredItem = grab;
        grab.selectExited.AddListener(OnItemReleased);
    }

    private void OnTriggerExit(Collider other)
    {
        XRGrabInteractable grab = other.GetComponent<XRGrabInteractable>();
        if (grab == hoveredItem && grab != null)
        {
            grab.selectExited.RemoveListener(OnItemReleased);
            hoveredItem = null;
        }
    }

    private void OnItemReleased(SelectExitEventArgs args)
    {
        if (hoveredItem == null || hoveredItem.isSelected) return;

        float dist = Vector3.Distance(hoveredItem.transform.position, transform.position);
        if (dist <= captureRadius)
        {
            StoreItem(hoveredItem.gameObject);
        }

        hoveredItem.selectExited.RemoveListener(OnItemReleased);
        hoveredItem = null;
    }

    private void StoreItem(GameObject item)
    {
        ItemSlotID slotData = item.GetComponent<ItemSlotID>();
        if (slotData == null || slotData.slotIndex < 0 || slotData.slotIndex >= chestTrophyModels.Length) return;

        // 🔥 ВКЛЮЧАЕМ 3D-модель в груди
        chestTrophyModels[slotData.slotIndex].SetActive(true);

        // Скрываем подобранный предмет из мира
        item.SetActive(false);

        // Сообщаем менеджеру (для логики подиума)
        TrophyManager.Instance?.CollectTrophy(slotData.slotIndex);
        Debug.Log($"[Chest] ✅ Трофей {slotData.slotIndex + 1} помещён в грудь");
    }
}