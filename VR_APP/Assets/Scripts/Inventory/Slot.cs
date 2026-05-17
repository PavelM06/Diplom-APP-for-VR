using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Slot : MonoBehaviour
{
    public GameObject ItemInSlot;
    public Image slotImage;
    private Color originalColor;

    private GameObject hoveredObject;

    private void Start()
    {
        if (slotImage == null)
            slotImage = GetComponentInChildren<Image>();
        if (slotImage != null)
            originalColor = slotImage.color;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (ItemInSlot != null) return;

        Item item = other.GetComponent<Item>();
        if (item == null || item.inSlot) return;

        hoveredObject = other.gameObject;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == hoveredObject)
            hoveredObject = null;
    }

    private void OnTriggerStay(Collider other)
    {
        if (ItemInSlot != null || hoveredObject == null) return;

        XRGrabInteractable grabbable = other.GetComponent<XRGrabInteractable>();
        if (grabbable != null && !grabbable.isSelected)
        {
            InsertItem(hoveredObject);
            hoveredObject = null;
        }
    }

    void InsertItem(GameObject obj)
    {
        Item itemComp = obj.GetComponent<Item>();
        if (itemComp == null) return;

        obj.transform.SetParent(transform);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localEulerAngles = itemComp.slotRotation;

        // 🔥 Вызываем PlaceInSlot → isKinematic = true
        itemComp.PlaceInSlot(this);

        ItemInSlot = obj;
        if (slotImage != null) slotImage.color = Color.gray;
    }

    // 🔥 Вызывается ИЗ Item.cs когда предмет берут
    public void OnItemTaken()
    {
        ItemInSlot = null;
        if (slotImage != null) slotImage.color = originalColor;

        // 🔥 Добавь эту строку, если её нет:
        if (ItemInSlot != null) // (если хранишь ссылку) или найди компонент
            ItemInSlot.GetComponent<Item>()?.RemoveFromSlot();
    }

    // В Slot.cs, метод OnItemTaken():
   
    
}