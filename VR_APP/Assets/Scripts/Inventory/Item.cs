using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Item : MonoBehaviour
{
    public bool inSlot = false;
    public Slot currentSlot;
    public Vector3 slotRotation = Vector3.zero;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // При старте предмет не в слоте → физика включена
        SetPhysics(false);
    }

    // Вызывается из Slot.cs когда кладут в слот
    public void PlaceInSlot(Slot slot)
    {
        inSlot = true;
        currentSlot = slot;
        SetPhysics(true); // 🔥 В слоте: kinematic = true
    }

    // Вызывается из Slot.cs когда достают
    public void RemoveFromSlot()
    {
        inSlot = false;
        currentSlot = null;
        SetPhysics(false); // 🔥 Вне слота: kinematic = false
    }

    // 🔥 Жёсткое переключение физики
    void SetPhysics(bool kinematic)
    {
        if (rb == null) return;

        if (kinematic)
        {
            // 🔥 1. Сначала обнуляем скорости (пока тело ещё динамическое)
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            // 🔥 2. Потом делаем кинематическим
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        else
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }

    void Awake()
    {
        var grab = GetComponent<XRGrabInteractable>();
        if (grab != null)
            grab.selectEntered.AddListener(_ =>
            {
                if (inSlot && currentSlot != null)
                {
                    currentSlot.OnItemTaken();
                    transform.SetParent(null);
                }
            });
    }
}